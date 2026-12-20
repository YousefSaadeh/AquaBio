using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Oracle.ManagedDataAccess.Client;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AquaBio.Api.Services;

namespace AquaBio.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VoucherController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly string _connectionString;
    private readonly NotificationService _notificationService;

    // الثوابت التجارية لنظام الولاء
    private const int PointsPerJod = 10;
    private const decimal MinAmountForStamp = 5.0m;
    private const int StampsTarget = 5;

    public VoucherController(IConfiguration configuration, NotificationService notificationService)
    {
        _config = configuration;
        _connectionString = configuration.GetConnectionString("OracleDb")!;
        _notificationService = notificationService;
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        return claim != null && int.TryParse(claim.Value, out int id) ? id : 0;
    }

    // 1. جلب بيانات الولاء الشاملة للزبون (النقاط + الأختام + السندات الفعالة)
    [Authorize]
    [HttpGet("{phoneNumber}")]
    public async Task<IActionResult> GetLoyaltyData(string phoneNumber)
    {
        string phone = User.Claims.FirstOrDefault(c => c.Type == "phone")?.Value ?? phoneNumber;

        using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync();

        using var cmdUser = new OracleCommand(
            "SELECT Stamps_Count, Loyalty_Points, Lifetime_Points FROM Users WHERE Phone_Number = :phone", connection);
        cmdUser.BindByName = true;
        cmdUser.Parameters.Add(new OracleParameter("phone", phone));

        using var userReader = await cmdUser.ExecuteReaderAsync();
        if (!await userReader.ReadAsync())
            return NotFound(new { Message = "المستخدم غير موجود." });

        int stamps = userReader.IsDBNull(0) ? 0 : userReader.GetInt32(0);
        int loyaltyPoints = userReader.IsDBNull(1) ? 0 : userReader.GetInt32(1);
        int lifetimePoints = userReader.IsDBNull(2) ? 0 : userReader.GetInt32(2);

        string vipTier = lifetimePoints >= 1500 ? "ذهبي VIP 👑" : (lifetimePoints >= 500 ? "فضي 🥈" : "برونزي 🥉");
        int pointsPerJod = lifetimePoints >= 1500 ? 15 : (lifetimePoints >= 500 ? 12 : 10);

        // جلب السندات الفعالة وغير المنتهية الصلاحية فقط
        using var cmdVouchers = new OracleCommand(
            @"SELECT Voucher_ID, Title, Expiry_Date 
              FROM LoyaltyVouchers 
              WHERE Phone_Number = :phone AND Is_Used = 0 AND (Expiry_Date IS NULL OR Expiry_Date >= TRUNC(SYSDATE))
              ORDER BY Issue_Date DESC", connection);
        cmdVouchers.BindByName = true;
        cmdVouchers.Parameters.Add(new OracleParameter("phone", phone));
        using var reader = await cmdVouchers.ExecuteReaderAsync();

        var vouchers = new List<object>();
        while (await reader.ReadAsync())
        {
            vouchers.Add(new
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                ExpiryDate = reader.GetDateTime(2).ToString("yyyy-MM-dd")
            });
        }

        return Ok(new
        {
            StampsCount = stamps,
            LoyaltyPoints = loyaltyPoints,
            Vouchers = vouchers,
            LifetimePoints = lifetimePoints,
            PointsPerJod = pointsPerJod,
            VipTier = vipTier
        });
    }

    // 2. توليد رمز QR قصير الأمد للزبون (صالح لدقيقتين)
    [Authorize]
    [HttpGet("generate-qr")]
    public IActionResult GenerateCustomerQrToken()
    {
        int userId = GetCurrentUserId();
        if (userId == 0)
            return Unauthorized(new { Message = "هوية المستخدم غير صالحة." });

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(2);
        var claims = new[]
        {
            new Claim("qr_user_id", userId.ToString()),
            new Claim("purpose", "loyalty_qr"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return Ok(new
        {
            QrToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresInSeconds = 120,
            ExpiresAtUtc = expiresAt
        });
    }

    // 3. مسح الـ QR من قِبل البائع (إضافة النقاط + معالجة الأختام المشروطة + إصدار السندات)
    [Authorize]
    [HttpPost("scan-qr")]
    public async Task<IActionResult> ScanQrAndAddPoints([FromBody] ScanQrRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.QrToken))
            return BadRequest(new { Message = "رمز الـ QR غير صالح." });

        if (request.Amount < 1.0m)
            return BadRequest(new { Message = "الحد الأدنى للفاتورة لاحتساب النقاط هو 1 دينار." });

        int pointsToAdd = (int)Math.Floor(request.Amount * PointsPerJod);
        int sellerUserId = GetCurrentUserId();

        int customerUserId;
        string tokenJti;
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParams = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidAudience = _config["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)),
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(request.QrToken, validationParams, out _);
            if (principal.FindFirst("purpose")?.Value != "loyalty_qr")
                return BadRequest(new { Message = "هذا الرمز غير مخصص لنظام نقاط الولاء." });

            customerUserId = int.Parse(principal.FindFirst("qr_user_id")!.Value);
            tokenJti = principal.FindFirst(JwtRegisteredClaimNames.Jti)!.Value;
        }
        catch (SecurityTokenExpiredException)
        {
            return BadRequest(new { Message = "انتهت صلاحية رمز الـ QR (تجاوز دقيقتين). اطلب من الزبون تحديث الرمز." });
        }
        catch
        {
            return BadRequest(new { Message = "رمز الـ QR تالف أو غير موثوق." });
        }

        using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var cmdUser = new OracleCommand(
                @"SELECT Full_Name, Phone_Number, Loyalty_Points, Stamps_Count, FCM_Token, Lifetime_Points 
                  FROM Users WHERE User_ID = :p_UserId FOR UPDATE", connection);
            cmdUser.Transaction = transaction;
            cmdUser.BindByName = true;
            cmdUser.Parameters.Add("p_UserId", OracleDbType.Int32).Value = customerUserId;

            using var reader = await cmdUser.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                await transaction.RollbackAsync();
                return NotFound(new { Message = "حساب الزبون غير موجود." });
            }

            string customerName = reader.GetString(0);
            string customerPhone = reader.GetString(1);
            int currentPoints = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
            int currentStamps = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
            string? fcmToken = reader.IsDBNull(4) ? null : reader.GetString(4);

            bool stampEarned = false;
            bool stampVoucherIssued = false;

            int lifetimePoints = reader.IsDBNull(5) ? 0 : reader.GetInt32(5);
            int dynamicPointsPerJod = lifetimePoints >= 1500 ? 15 : (lifetimePoints >= 500 ? 12 : 10);
            pointsToAdd = (int)Math.Floor(request.Amount * dynamicPointsPerJod);

            int newPointsBalance = currentPoints + pointsToAdd;
            int newLifetimePoints = lifetimePoints + pointsToAdd;

            // القاعدة التجارية: منح ختم فقط إذا كانت الفاتورة 5 دنانير فأكثر
            if (request.Amount >= MinAmountForStamp)
            {
                currentStamps++;
                stampEarned = true;

                if (currentStamps >= StampsTarget)
                {
                    currentStamps = 0;
                    stampVoucherIssued = true;

                    using var cmdInsertVoucher = new OracleCommand(
                        @"INSERT INTO LoyaltyVouchers (Phone_Number, Title, Expiry_Date, Is_Used) 
                          VALUES (:phone, :title, SYSDATE + 14, 0)", connection);
                    cmdInsertVoucher.Transaction = transaction;
                    cmdInsertVoucher.BindByName = true;
                    cmdInsertVoucher.Parameters.Add("phone", OracleDbType.Varchar2).Value = customerPhone;
                    cmdInsertVoucher.Parameters.Add("title", OracleDbType.Varchar2).Value =
                        "مكافأة الأختام: خصم 15% على الأسماك والنباتات والأعلاف (بحد أقصى 5 د.أ)";
                    await cmdInsertVoucher.ExecuteNonQueryAsync();
                }
            }

            // توثيق حركة النقاط في جدول التدقيق
            using var cmdHistory = new OracleCommand(
                @"INSERT INTO Loyalty_Points_History 
                  (User_ID, Seller_User_ID, Invoice_Amount, Points_Change, Balance_After, Transaction_Type, Token_Jti)
                  VALUES (:p_UserId, :p_SellerId, :p_Amount, :p_Points, :p_BalanceAfter, 'EARN', :p_Jti)", connection);
            cmdHistory.Transaction = transaction;
            cmdHistory.BindByName = true;
            cmdHistory.Parameters.Add("p_UserId", OracleDbType.Int32).Value = customerUserId;
            cmdHistory.Parameters.Add("p_SellerId", OracleDbType.Int32).Value = sellerUserId > 0 ? sellerUserId : DBNull.Value;
            cmdHistory.Parameters.Add("p_Amount", OracleDbType.Decimal).Value = request.Amount;
            cmdHistory.Parameters.Add("p_Points", OracleDbType.Int32).Value = pointsToAdd;
            cmdHistory.Parameters.Add("p_BalanceAfter", OracleDbType.Int32).Value = newPointsBalance;
            cmdHistory.Parameters.Add("p_Jti", OracleDbType.Varchar2).Value = tokenJti;
            await cmdHistory.ExecuteNonQueryAsync();

            // تحديث الرصيد والأختام للزبون
            using var cmdUpdate = new OracleCommand(
                @"UPDATE Users 
                  SET Loyalty_Points = :p_NewPoints, 
                      Lifetime_Points = :p_NewLifetime, 
                      Stamps_Count = :p_NewStamps 
                  WHERE User_ID = :p_UserId", connection);
            cmdUpdate.Transaction = transaction;
            cmdUpdate.BindByName = true;
            cmdUpdate.Parameters.Add("p_NewPoints", OracleDbType.Int32).Value = newPointsBalance;
            cmdUpdate.Parameters.Add("p_NewLifetime", OracleDbType.Int32).Value = newLifetimePoints;
            cmdUpdate.Parameters.Add("p_NewStamps", OracleDbType.Int32).Value = currentStamps;
            cmdUpdate.Parameters.Add("p_UserId", OracleDbType.Int32).Value = customerUserId;
            await cmdUpdate.ExecuteNonQueryAsync();

            await transaction.CommitAsync();

            // إرسال إشعار مخصص للزبون
            if (!string.IsNullOrEmpty(fcmToken))
            {
                string notifBody = stampVoucherIssued
                    ? $"ربحت {pointsToAdd} نقطة واكتملت أختامك الـ 5! تم إصدار سند خصم 15% في حسابك 🎁"
                    : stampEarned
                        ? $"تم إضافة {pointsToAdd} نقطة وختم جديد! رصيدك: {newPointsBalance} نقطة ({currentStamps}/5 أختام)."
                        : $"تم إضافة {pointsToAdd} نقطة إلى رصيدك! الإجمالي: {newPointsBalance} نقطة.";

                await _notificationService.SendNotificationAsync(fcmToken, "متجر رشدي للطيور والأسماك 🌟", notifBody);
            }

            return Ok(new
            {
                Message = stampVoucherIssued
                    ? "تم إضافة النقاط وإصدار سند مكافأة الأختام الـ 5 بنجاح! 🎉"
                    : stampEarned
                        ? "تم إضافة النقاط + ختم زيارة بنجاح."
                        : "تم إضافة النقاط بنجاح (الفاتورة أقل من 5 د.أ لذلك لم يُحتسب ختم زيارة).",
                CustomerName = customerName,
                PointsAdded = pointsToAdd,
                NewPointsBalance = newPointsBalance,
                CurrentStamps = currentStamps,
                StampVoucherIssued = stampVoucherIssued
            });
        }
        catch (OracleException ex) when (ex.Number == 1)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { Message = "تم مسح رمز الـ QR هذا مسبقاً ولا يمكن استخدامه مرتين." });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { Message = "خطأ داخلي: " + ex.Message });
        }
    }

    // 4. استبدال النقاط بسندات خصم محمية الهامش من داخل تطبيق الزبون
    [Authorize]
    [HttpPost("redeem-points")]
    public async Task<IActionResult> RedeemPoints([FromBody] RedeemTierRequest request)
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized(new { Message = "هوية المستخدم غير صالحة." });

        // تحديد الشرائح التجارية المعتمدة
        var (requiredPoints, voucherTitle) = request.TierId switch
        {
            1 => (250, "سند خصم 1.50 د.أ (لأي فاتورة بقيمة 10 د.أ فأكثر)"),
            2 => (500, "سند خصم 3.50 د.أ على الأسماك والنباتات والعلاجات (لفاتورة 15 د.أ فأكثر)"),
            3 => (1000, "سند VIP خصم 8.00 د.أ (لأي فاتورة بقيمة 25 د.أ فأكثر)"),
            _ => (0, string.Empty)
        };

        if (requiredPoints == 0)
            return BadRequest(new { Message = "فئة المكافأة المختارة غير صالحة." });

        using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var cmdUser = new OracleCommand(
                "SELECT Phone_Number, Loyalty_Points FROM Users WHERE User_ID = :p_UserId FOR UPDATE", connection);
            cmdUser.Transaction = transaction;
            cmdUser.BindByName = true;
            cmdUser.Parameters.Add("p_UserId", OracleDbType.Int32).Value = userId;

            using var reader = await cmdUser.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                await transaction.RollbackAsync();
                return NotFound(new { Message = "المستخدم غير موجود." });
            }

            string phone = reader.GetString(0);
            int currentPoints = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);

            if (currentPoints < requiredPoints)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { Message = $"رصيدك الحالي ({currentPoints} نقطة) غير كافٍ. تحتاج إلى {requiredPoints} نقطة." });
            }

            int newBalance = currentPoints - requiredPoints;

            // خصم النقاط من جدول المستخدمين
            using var cmdUpdate = new OracleCommand(
                "UPDATE Users SET Loyalty_Points = :p_NewBalance WHERE User_ID = :p_UserId", connection);
            cmdUpdate.Transaction = transaction;
            cmdUpdate.BindByName = true;
            cmdUpdate.Parameters.Add("p_NewBalance", OracleDbType.Int32).Value = newBalance;
            cmdUpdate.Parameters.Add("p_UserId", OracleDbType.Int32).Value = userId;
            await cmdUpdate.ExecuteNonQueryAsync();

            // إصدار السند بصلاحية 14 يوماً
            using var cmdVoucher = new OracleCommand(
                @"INSERT INTO LoyaltyVouchers (Phone_Number, Title, Expiry_Date, Is_Used) 
                  VALUES (:p_Phone, :p_Title, SYSDATE + 14, 0)", connection);
            cmdVoucher.Transaction = transaction;
            cmdVoucher.BindByName = true;
            cmdVoucher.Parameters.Add("p_Phone", OracleDbType.Varchar2).Value = phone;
            cmdVoucher.Parameters.Add("p_Title", OracleDbType.Varchar2).Value = voucherTitle;
            await cmdVoucher.ExecuteNonQueryAsync();

            // توثيق عملية الاستبدال في سجل التدقيق
            using var cmdHistory = new OracleCommand(
                @"INSERT INTO Loyalty_Points_History 
                  (User_ID, Seller_User_ID, Invoice_Amount, Points_Change, Balance_After, Transaction_Type, Token_Jti)
                  VALUES (:p_UserId, NULL, 0, :p_PointsChange, :p_BalanceAfter, 'REDEEM', :p_Jti)", connection);
            cmdHistory.Transaction = transaction;
            cmdHistory.BindByName = true;
            cmdHistory.Parameters.Add("p_UserId", OracleDbType.Int32).Value = userId;
            cmdHistory.Parameters.Add("p_PointsChange", OracleDbType.Int32).Value = -requiredPoints;
            cmdHistory.Parameters.Add("p_BalanceAfter", OracleDbType.Int32).Value = newBalance;
            cmdHistory.Parameters.Add("p_Jti", OracleDbType.Varchar2).Value = Guid.NewGuid().ToString();
            await cmdHistory.ExecuteNonQueryAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                Message = "تم استبدال النقاط وإصدار سند الخصم بنجاح! 🎁",
                NewPointsBalance = newBalance,
                VoucherTitle = voucherTitle
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { Message = "خطأ أثناء استبدال النقاط: " + ex.Message });
        }
    }

    // 5. تفعيل/استهلاك السند عند الكاشير لمنع استخدامه مرة أخرى
    [Authorize]
    [HttpPost("use-voucher/{voucherId}")]
    public async Task<IActionResult> UseVoucher(int voucherId)
    {
        using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync();

        using var cmd = new OracleCommand(
            "UPDATE LoyaltyVouchers SET Is_Used = 1 WHERE Voucher_ID = :p_Id AND Is_Used = 0", connection);
        cmd.BindByName = true;
        cmd.Parameters.Add("p_Id", OracleDbType.Int32).Value = voucherId;

        int rows = await cmd.ExecuteNonQueryAsync();
        if (rows == 0)
            return BadRequest(new { Message = "السند غير موجود أو تم استخدامه مسبقاً." });

        return Ok(new { Message = "تم تفعيل السند وخصمه من القائمة بنجاح." });
    }

    // 6. GET /api/Voucher/history : جلب سجل حركات النقاط (كشف الحساب الشفاف للزبون)
    [Authorize]
    [HttpGet("history")]
    public async Task<IActionResult> GetPointsHistory()
    {
        int userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized(new { Message = "هوية المستخدم غير صالحة." });

        using var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync();

        using var cmd = new OracleCommand(
            @"SELECT History_ID, Invoice_Amount, Points_Change, Balance_After, Transaction_Type, Created_At
              FROM Loyalty_Points_History
              WHERE User_ID = :p_UserId
              ORDER BY Created_At DESC
              FETCH FIRST 25 ROWS Only", connection);
        cmd.BindByName = true;
        cmd.Parameters.Add("p_UserId", OracleDbType.Int32).Value = userId;

        using var reader = await cmd.ExecuteReaderAsync();
        var history = new List<object>();

        while (await reader.ReadAsync())
        {
            history.Add(new
            {
                Id = reader.GetInt32(0),
                InvoiceAmount = reader.GetDecimal(1),
                PointsChange = reader.GetInt32(2),
                BalanceAfter = reader.GetInt32(3),
                TransactionType = reader.GetString(4),
                Date = reader.GetDateTime(5).ToString("yyyy-MM-dd HH:mm")
            });
        }

        return Ok(history);
    }
}

public class ScanQrRequest
{
    public required string QrToken { get; set; }
    public required decimal Amount { get; set; }
}

public class RedeemTierRequest
{
    public required int TierId { get; set; }
}