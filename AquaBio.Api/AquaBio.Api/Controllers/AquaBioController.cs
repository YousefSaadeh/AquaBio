using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using AquaBio.Api.Models;

namespace AquaBio.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class AquaBioController : ControllerBase
{
    private readonly string _connString;

    public AquaBioController(IConfiguration config)
    {
        _connString = config.GetConnectionString("OracleDb")!;
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(JwtRegisteredClaimNames.Sub);
        return claim != null && int.TryParse(claim.Value, out int id) ? id : 0;
    }

    // 1. GET /api/Fish : جلب كتالوج الأسماك مع المخزون والأسعار
    [HttpGet("Fish")]
    public async Task<IActionResult> GetFishCatalog()
    {
        var fishList = new List<object>();

        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        using var cmd = new OracleCommand(
            @"SELECT fs.Species_ID, fs.Common_Name, fs.Liters_Per_Fish, fs.Aggression_Level, fs.Min_Temp, fs.Max_Temp,
                     NVL(inv.Stock_Quantity, 0) AS Stock_Qty, NVL(inv.Unit_Price, 0) AS Price
              FROM Fish_Species fs
              LEFT JOIN Inventory inv ON fs.Species_ID = inv.Species_ID AND inv.Category = 'FISH'
              ORDER BY fs.Common_Name", conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            int stockQty = reader.GetInt32(6);
            fishList.Add(new
            {
                SpeciesId = reader.GetInt32(0),
                CommonName = reader.GetString(1),
                LitersPerFish = reader.GetDecimal(2),
                AggressionLevel = reader.GetInt32(3),
                MinTemp = reader.GetDecimal(4),
                MaxTemp = reader.GetDecimal(5),
                StockQuantity = stockQty,
                UnitPrice = reader.GetDecimal(7),
                IsAvailable = stockQty > 0
            });
        }

        return Ok(fishList);
    }

    // 2. POST /api/Tanks : إنشاء حوض جديد وجدولة الصيانة عبر SP_CREATE_TANK
    [HttpPost("Tanks")]
    public async Task<IActionResult> CreateTank([FromBody] CreateTankRequest req)
    {
        int currentUserId = GetCurrentUserId();
        if (currentUserId == 0) return Unauthorized(new { Success = false, Error = "هوية المستخدم غير صالحة" });

        if (req.LengthCm < 10 || req.WidthCm < 10 || req.HeightCm < 10)
            return BadRequest(new { Success = false, Error = "يجب ألا يقل أي بُعد (طول، عرض، ارتفاع) عن 10 سم." });

        try
        {
            using var conn = new OracleConnection(_connString);
            await conn.OpenAsync();

            using var cmd = new OracleCommand("SP_CREATE_TANK", conn)
            {
                CommandType = CommandType.StoredProcedure,
                BindByName = true
            };

            cmd.Parameters.Add("p_User_ID", OracleDbType.Int32).Value = currentUserId;
            cmd.Parameters.Add("p_Tank_Name", OracleDbType.Varchar2).Value = req.TankName;
            cmd.Parameters.Add("p_Length", OracleDbType.Decimal).Value = req.LengthCm;
            cmd.Parameters.Add("p_Width", OracleDbType.Decimal).Value = req.WidthCm;
            cmd.Parameters.Add("p_Height", OracleDbType.Decimal).Value = req.HeightCm;
            cmd.Parameters.Add("p_Water_Type", OracleDbType.Varchar2).Value = req.WaterType ?? "مياه عذبة";

            var outVolParam = new OracleParameter("p_Out_Volume", OracleDbType.Decimal)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outVolParam);

            await cmd.ExecuteNonQueryAsync();

            decimal calculatedVolume = Convert.ToDecimal(outVolParam.Value.ToString());

            return Ok(new
            {
                Success = true,
                Message = "تم إنشاء الحوض وجدولة الصيانة الدورية بنجاح",
                CalculatedVolumeLiters = calculatedVolume
            });
        }
        catch (OracleException ex)
        {
            return BadRequest(new { Success = false, Error = "تأكد أن جميع أبعاد الحوض لا تقل عن 10 سم.", Details = ex.Message });
        }
    }

    // 3. GET /api/Tanks/MyTanks : جلب أحواض الزبون مع الأسماك والحمل البيولوجي وتنبيه الطقس
    [HttpGet("Tanks/MyTanks")]
    public async Task<IActionResult> GetMyTanks()
    {
        int currentUserId = GetCurrentUserId();
        var tanks = new List<TankDetailDto>();

        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        using (var cmd = new OracleCommand(
            @"SELECT Tank_ID, Tank_Name, Length_CM, Width_CM, Height_CM, Volume_Liters, Water_Type, Weather_Alert 
              FROM Tanks WHERE User_ID = :p_UserId ORDER BY Created_At DESC", conn))
        {
            cmd.BindByName = true;
            cmd.Parameters.Add("p_UserId", OracleDbType.Int32).Value = currentUserId;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tanks.Add(new TankDetailDto
                {
                    TankId = reader.GetInt32(0),
                    TankName = reader.GetString(1),
                    LengthCm = reader.GetDecimal(2),
                    WidthCm = reader.GetDecimal(3),
                    HeightCm = reader.GetDecimal(4),
                    VolumeLiters = reader.GetDecimal(5),
                    WaterType = reader.IsDBNull(6) ? "مياه عذبة" : reader.GetString(6),
                    WeatherAlert = reader.IsDBNull(7) ? null : reader.GetString(7),
                    StockedFish = new List<StockedFishDto>()
                });
            }
        }

        foreach (var tank in tanks)
        {
            // جلب مهام الصيانة الدورية النشطة لهذا الحوض
            using var cmdMaint = new OracleCommand(
                @"SELECT Log_ID, Task_Type, Alert_Message, Due_Date 
                  FROM Maintenance_Logs 
                  WHERE Tank_ID = :p_TankId AND Is_Completed = 'N' 
                  ORDER BY Due_Date ASC", conn);
            cmdMaint.BindByName = true;
            cmdMaint.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tank.TankId;

            using var maintReader = await cmdMaint.ExecuteReaderAsync();
            while (await maintReader.ReadAsync())
            {
                DateTime due = maintReader.GetDateTime(3);
                tank.MaintenanceLogs.Add(new MaintenanceLogDto
                {
                    LogId = maintReader.GetInt32(0),
                    TankId = tank.TankId,
                    TaskType = maintReader.GetString(1),
                    AlertMessage = maintReader.IsDBNull(2) ? "" : maintReader.GetString(2),
                    DueDate = due.ToString("yyyy-MM-dd"),
                    IsOverdue = due.Date <= DateTime.Now.Date
                });
            }

            using var cmdStock = new OracleCommand(
                @"SELECT ts.Stock_ID, ts.Species_ID, fs.Common_Name, ts.Quantity, fs.Liters_Per_Fish, fs.Aggression_Level
                  FROM Tank_Stocking ts
                  JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID
                  WHERE ts.Tank_ID = :p_TankId", conn);
            cmdStock.BindByName = true;
            cmdStock.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tank.TankId;

            using var stockReader = await cmdStock.ExecuteReaderAsync();
            decimal load = 0;
            while (await stockReader.ReadAsync())
            {
                var qty = stockReader.GetInt32(3);
                var liters = stockReader.GetDecimal(4);
                load += (qty * liters);

                tank.StockedFish.Add(new StockedFishDto
                {
                    StockId = stockReader.GetInt32(0),
                    SpeciesId = stockReader.GetInt32(1),
                    CommonName = stockReader.GetString(2),
                    Quantity = qty,
                    LitersPerFish = liters,
                    AggressionLevel = stockReader.GetInt32(5)
                });
            }
            tank.CurrentLoadLiters = load;
        }

        return Ok(tanks);
    }

    // 4. DELETE /api/Tanks/{tankId} : حذف الحوض (يحذف الأسماك وسجل الصيانة تلقائياً عبر ON DELETE CASCADE)
    [HttpDelete("Tanks/{tankId}")]
    public async Task<IActionResult> DeleteTank(int tankId)
    {
        int currentUserId = GetCurrentUserId();
        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        using var cmd = new OracleCommand("DELETE FROM Tanks WHERE Tank_ID = :p_TankId AND User_ID = :p_UserId", conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tankId;
        cmd.Parameters.Add("p_UserId", OracleDbType.Int32).Value = currentUserId;

        int rows = await cmd.ExecuteNonQueryAsync();
        if (rows == 0) return NotFound(new { Success = false, Message = "الحوض غير موجود." });

        return Ok(new { Success = true, Message = "تم حذف الحوض بنجاح." });
    }

    // دالة مساعدة: إعادة ضبط مهمة الصيانة النشطة تلقائياً فور تغير الحمل البيولوجي للحوض
    private async Task RecalculateActiveMaintenanceAsync(OracleConnection conn, OracleTransaction? tx, int tankId)
    {
        using var cmdLoad = new OracleCommand(
            @"SELECT t.Volume_Liters, NVL(SUM(ts.Quantity * fs.Liters_Per_Fish), 0)
              FROM Tanks t
              LEFT JOIN Tank_Stocking ts ON t.Tank_ID = ts.Tank_ID
              LEFT JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID
              WHERE t.Tank_ID = :p_TankId
              GROUP BY t.Volume_Liters", conn);
        if (tx != null) cmdLoad.Transaction = tx;
        cmdLoad.BindByName = true;
        cmdLoad.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tankId;

        using var reader = await cmdLoad.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return;

        decimal volume = reader.GetDecimal(0);
        decimal currentLoad = reader.GetDecimal(1);
        decimal loadRatio = volume > 0 ? (currentLoad / volume) : 0;

        int daysInterval = loadRatio > 0.85m ? 4 : (loadRatio >= 0.50m ? 7 : 14);
        int waterPercent = loadRatio > 0.85m ? 30 : (loadRatio >= 0.50m ? 20 : 15);
        string loadDesc = loadRatio > 0.85m ? "حمل بيولوجي عالي ⚠️" : (loadRatio >= 0.50m ? "إشغال طبيعي" : "حمل بيولوجي منخفض");
        string newMsg = $"تغيير {waterPercent}% من المياه ({loadDesc})";

        // تحديث المهمة النشطة الحالية بحيث لا يتجاوز موعدها (اليوم + الفترة المناسبة للحمل الجديد)
        using var cmdUpdateMaint = new OracleCommand(
            @"UPDATE Maintenance_Logs 
              SET Alert_Message = :p_Msg,
                  Due_Date = LEAST(Due_Date, TRUNC(SYSDATE) + :p_Days)
              WHERE Tank_ID = :p_TankId AND Is_Completed = 'N' AND Task_Type = 'Water Change'", conn);
        if (tx != null) cmdUpdateMaint.Transaction = tx;
        cmdUpdateMaint.BindByName = true;
        cmdUpdateMaint.Parameters.Add("p_Msg", OracleDbType.Varchar2).Value = newMsg;
        cmdUpdateMaint.Parameters.Add("p_Days", OracleDbType.Int32).Value = daysInterval;
        cmdUpdateMaint.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tankId;

        await cmdUpdateMaint.ExecuteNonQueryAsync();
    }

    // تحديث DELETE /api/Stock/{stockId} لإعادة حساب الصيانة تلقائياً بعد حذف السمكة
    [HttpDelete("Stock/{stockId}")]
    public async Task<IActionResult> RemoveStock(int stockId)
    {
        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        try
        {
            using var cmdGetTank = new OracleCommand("SELECT Tank_ID FROM Tank_Stocking WHERE Stock_ID = :p_StockId", conn);
            cmdGetTank.Transaction = tx;
            cmdGetTank.BindByName = true;
            cmdGetTank.Parameters.Add("p_StockId", OracleDbType.Int32).Value = stockId;
            var tankIdObj = await cmdGetTank.ExecuteScalarAsync();

            if (tankIdObj == null)
            {
                await tx.RollbackAsync();
                return NotFound(new { Success = false, Message = "السمكة غير موجودة" });
            }

            int tankId = Convert.ToInt32(tankIdObj);

            using var cmdDel = new OracleCommand("DELETE FROM Tank_Stocking WHERE Stock_ID = :p_StockId", conn);
            cmdDel.Transaction = tx;
            cmdDel.BindByName = true;
            cmdDel.Parameters.Add("p_StockId", OracleDbType.Int32).Value = stockId;
            await cmdDel.ExecuteNonQueryAsync();

            await RecalculateActiveMaintenanceAsync(conn, tx, tankId);
            await tx.CommitAsync();

            return Ok(new { Success = true, Message = "تم إزالة الأسماك وتحديث جدول الصيانة تلقائياً" });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return StatusCode(500, new { Success = false, Message = ex.Message });
        }
    }

    // 6. POST /api/Evaluate : محاكاة أو إضافة فعلية للأسماك مع فحص التوافق والمخزون
    [HttpPost("Evaluate")]
    public async Task<IActionResult> EvaluateAndAddFish([FromBody] EvaluateStockRequest req)
    {
        try
        {
            using var conn = new OracleConnection(_connString);
            await conn.OpenAsync();

            int availableStock = 0;
            decimal unitPrice = 0;
            using (var cmdInv = new OracleCommand(
                "SELECT Stock_Quantity, Unit_Price FROM Inventory WHERE Species_ID = :p_SpeciesId AND Category = 'FISH'", conn))
            {
                cmdInv.BindByName = true;
                cmdInv.Parameters.Add("p_SpeciesId", OracleDbType.Int32).Value = req.SpeciesId;
                using var invReader = await cmdInv.ExecuteReaderAsync();
                if (await invReader.ReadAsync())
                {
                    availableStock = invReader.GetInt32(0);
                    unitPrice = invReader.GetDecimal(1);
                }
            }

            bool isAvailableInStore = availableStock >= req.Quantity;

            using var cmdFish = new OracleCommand(
                "SELECT Liters_Per_Fish, Aggression_Level, Common_Name, Min_Temp, Max_Temp FROM Fish_Species WHERE Species_ID = :p_SpeciesId", conn);
            cmdFish.BindByName = true;
            cmdFish.Parameters.Add("p_SpeciesId", OracleDbType.Int32).Value = req.SpeciesId;
            using var fReader = await cmdFish.ExecuteReaderAsync();
            if (!await fReader.ReadAsync())
                return BadRequest(new { IsCompatible = false, Message = "الفصيلة غير موجودة في الكتالوج" });

            decimal reqLiters = fReader.GetDecimal(0) * req.Quantity;
            int newAggro = fReader.GetInt32(1);
            string fishName = fReader.GetString(2);
            decimal newMinTemp = fReader.GetDecimal(3);
            decimal newMaxTemp = fReader.GetDecimal(4);

            using var cmdTank = new OracleCommand(
                @"SELECT t.Volume_Liters, NVL(SUM(ts.Quantity * fs.Liters_Per_Fish), 0)
                  FROM Tanks t
                  LEFT JOIN Tank_Stocking ts ON t.Tank_ID = ts.Tank_ID
                  LEFT JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID
                  WHERE t.Tank_ID = :p_TankId GROUP BY t.Volume_Liters", conn);
            cmdTank.BindByName = true;
            cmdTank.Parameters.Add("p_TankId", OracleDbType.Int32).Value = req.TankId;
            using var tReader = await cmdTank.ExecuteReaderAsync();

            if (!await tReader.ReadAsync())
                return NotFound(new { IsCompatible = false, Message = "الحوض غير موجود" });

            decimal volume = tReader.GetDecimal(0);
            decimal currentLoad = tReader.GetDecimal(1);

            if ((currentLoad + reqLiters) > volume)
            {
                return Ok(new
                {
                    IsCompatible = false,
                    IsAvailableInStore = isAvailableInStore,
                    AvailableStock = availableStock,
                    UnitPrice = unitPrice,
                    Status = "Overstocked",
                    Message = $"إضافة {req.Quantity} من {fishName} سيتجاوز سعة الحوض ({currentLoad + reqLiters} لتر / {volume} لتر)."
                });
            }

            // فحص تعارض العدوانية والحرارة (مطابق لمنطق TRG_CHECK_BIO_COMPATIBILITY)
            using var cmdCheckConflict = new OracleCommand(
                @"SELECT COUNT(*) FROM Tank_Stocking ts 
                  JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID 
                  WHERE ts.Tank_ID = :p_TankId 
                    AND (ABS(fs.Aggression_Level - :p_NewAggro) >= 2
                         OR fs.Max_Temp < :p_NewMinTemp
                         OR fs.Min_Temp > :p_NewMaxTemp)", conn);
            cmdCheckConflict.BindByName = true;
            cmdCheckConflict.Parameters.Add("p_TankId", OracleDbType.Int32).Value = req.TankId;
            cmdCheckConflict.Parameters.Add("p_NewAggro", OracleDbType.Int32).Value = newAggro;
            cmdCheckConflict.Parameters.Add("p_NewMinTemp", OracleDbType.Decimal).Value = newMinTemp;
            cmdCheckConflict.Parameters.Add("p_NewMaxTemp", OracleDbType.Decimal).Value = newMaxTemp;

            int conflicts = Convert.ToInt32(await cmdCheckConflict.ExecuteScalarAsync());

            if (conflicts > 0)
            {
                return Ok(new
                {
                    IsCompatible = false,
                    IsAvailableInStore = isAvailableInStore,
                    AvailableStock = availableStock,
                    UnitPrice = unitPrice,
                    Status = "BioConflict",
                    Message = $"لا يمكن إضافة {fishName} لوجود تعارض في السلوك العدواني أو درجات الحرارة مع أسماك الحوض الحالية."
                });
            }

            if (req.SimulateOnly)
            {
                string storeStatus = isAvailableInStore
                    ? $"متوفرة في متجر رشدي بسعر {unitPrice} د.أ للسمكة."
                    : $"متوافقة حيوياً، لكن الكمية المتاحة حالياً في المتجر: {availableStock}.";

                return Ok(new
                {
                    IsCompatible = true,
                    IsAvailableInStore = isAvailableInStore,
                    AvailableStock = availableStock,
                    UnitPrice = unitPrice,
                    Status = "Approved",
                    Message = $"نتيجة المحاكاة: متوافقة! الإشغال سيصبح {currentLoad + reqLiters} من أصل {volume} لتر. {storeStatus}"
                });
            }

            // ج. الإضافة الفعلية للحوض مع خصم المخزون وتحديث الصيانة داخل Transaction
            if (!isAvailableInStore)
            {
                return BadRequest(new
                {
                    IsCompatible = true,
                    IsAvailableInStore = false,
                    AvailableStock = availableStock,
                    Message = $"تعذر الحفظ: الكمية المطلوبة غير متوفرة حالياً في المستودع (المتاح: {availableStock})."
                });
            }

            using var tx = conn.BeginTransaction();
            try
            {
                // 1. خصم الكمية من مخزون المتجر
                using var cmdDeduct = new OracleCommand(
                    @"UPDATE Inventory 
                      SET Stock_Quantity = Stock_Quantity - :p_Qty 
                      WHERE Species_ID = :p_SpeciesId AND Category = 'FISH' AND Stock_Quantity >= :p_Qty", conn);
                cmdDeduct.Transaction = tx;
                cmdDeduct.BindByName = true;
                cmdDeduct.Parameters.Add("p_Qty", OracleDbType.Int32).Value = req.Quantity;
                cmdDeduct.Parameters.Add("p_SpeciesId", OracleDbType.Int32).Value = req.SpeciesId;

                int updatedRows = await cmdDeduct.ExecuteNonQueryAsync();
                if (updatedRows == 0)
                {
                    await tx.RollbackAsync();
                    return BadRequest(new { IsCompatible = true, Message = "نفدت الكمية من المخزون للتو." });
                }

                // 2. إضافة الأسماك إلى الحوض (أو زيادة العدد إذا كانت نفس الفصيلة موجودة مسبقاً)
                // 2. تحديث العدد إذا كانت السمكة موجودة في الحوض، أو إدراجها كسطر مفرد لتفادي ORA-04091 في الـ Trigger
                using var cmdUpdateStock = new OracleCommand(
                    @"UPDATE Tank_Stocking 
                      SET Quantity = Quantity + :p_Quantity 
                      WHERE Tank_ID = :p_TankId AND Species_ID = :p_SpeciesId", conn);
                cmdUpdateStock.Transaction = tx;
                cmdUpdateStock.BindByName = true;
                cmdUpdateStock.Parameters.Add("p_Quantity", OracleDbType.Int32).Value = req.Quantity;
                cmdUpdateStock.Parameters.Add("p_TankId", OracleDbType.Int32).Value = req.TankId;
                cmdUpdateStock.Parameters.Add("p_SpeciesId", OracleDbType.Int32).Value = req.SpeciesId;

                int stockRowsUpdated = await cmdUpdateStock.ExecuteNonQueryAsync();

                if (stockRowsUpdated == 0)
                {
                    using var cmdInsertStock = new OracleCommand(
                        @"INSERT INTO Tank_Stocking (Tank_ID, Species_ID, Quantity) 
                          VALUES (:p_TankId, :p_SpeciesId, :p_Quantity)", conn);
                    cmdInsertStock.Transaction = tx;
                    cmdInsertStock.BindByName = true;
                    cmdInsertStock.Parameters.Add("p_TankId", OracleDbType.Int32).Value = req.TankId;
                    cmdInsertStock.Parameters.Add("p_SpeciesId", OracleDbType.Int32).Value = req.SpeciesId;
                    cmdInsertStock.Parameters.Add("p_Quantity", OracleDbType.Int32).Value = req.Quantity;
                    await cmdInsertStock.ExecuteNonQueryAsync();
                }

                // 3. تحديث جدول الصيانة تلقائياً بناءً على الحمل الجديد
                await RecalculateActiveMaintenanceAsync(conn, tx, req.TankId);

                await tx.CommitAsync();

                return Ok(new
                {
                    IsCompatible = true,
                    IsAvailableInStore = true,
                    AvailableStock = availableStock - req.Quantity,
                    UnitPrice = unitPrice,
                    Status = "Approved",
                    Message = "تم فحص التوافق، خصم المخزون، وإضافة الأسماك وتحديث جدول الصيانة بنجاح!"
                });
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
        catch (OracleException ex) when (ex.Number == 20001 || ex.Number == 20002)
        {
            return BadRequest(new
            {
                IsCompatible = false,
                Message = ex.Message.Split('\n')[0]
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { IsCompatible = false, Message = ex.Message });
        }
    }

    // 7. POST /api/Maintenance/{logId}/complete : إتمام الصيانة وجدولة الموعد الديناميكي القادم
    [HttpPost("Maintenance/{logId}/complete")]
    public async Task<IActionResult> CompleteMaintenanceTask(int logId)
    {
        int currentUserId = GetCurrentUserId();
        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();
        using var transaction = conn.BeginTransaction();

        try
        {
            // 1. جلب المهمة ومعلومات الحوض الحالية
            using var cmdGet = new OracleCommand(
                @"SELECT m.Tank_ID, m.Task_Type, m.Due_Date, t.Volume_Liters 
                  FROM Maintenance_Logs m
                  JOIN Tanks t ON m.Tank_ID = t.Tank_ID
                  WHERE m.Log_ID = :p_LogId AND t.User_ID = :p_UserId AND m.Is_Completed = 'N'
                  FOR UPDATE", conn);
            cmdGet.Transaction = transaction;
            cmdGet.BindByName = true;
            cmdGet.Parameters.Add("p_LogId", OracleDbType.Int32).Value = logId;
            cmdGet.Parameters.Add("p_UserId", OracleDbType.Int32).Value = currentUserId;

            using var reader = await cmdGet.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                await transaction.RollbackAsync();
                return NotFound(new { Success = false, Message = "مهمة الصيانة غير موجودة أو تم إنجازها مسبقاً." });
            }

            int tankId = reader.GetInt32(0);
            string taskType = reader.GetString(1);
            DateTime currentDueDate = reader.GetDateTime(2);
            // 2. صمام أمان: منع الإنجاز المبكر جداً (قبل أكثر من يومين من الموعد)
            TimeSpan timeUntilDue = currentDueDate.Date - DateTime.Now.Date;
            if (timeUntilDue.TotalDays > 2)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { Success = false, Message = $"لا يمكن توثيق الصيانة الآن. الموعد مستحق بعد {timeUntilDue.TotalDays} أيام." });
            }

            decimal tankVolume = reader.GetDecimal(3);
            reader.Close();

            // 2. تعليم المهمة الحالية كمكتملة
            using var cmdComplete = new OracleCommand(
                "UPDATE Maintenance_Logs SET Is_Completed = 'Y' WHERE Log_ID = :p_LogId", conn);
            cmdComplete.Transaction = transaction;
            cmdComplete.BindByName = true;
            cmdComplete.Parameters.Add("p_LogId", OracleDbType.Int32).Value = logId;
            await cmdComplete.ExecuteNonQueryAsync();

            // 3. حساب الحمل البيولوجي الفعلي (Bio-Load) للحوض في هذه اللحظة
            decimal currentLoad = 0;
            using var cmdLoad = new OracleCommand(
                @"SELECT NVL(SUM(ts.Quantity * fs.Liters_Per_Fish), 0)
                  FROM Tank_Stocking ts
                  JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID
                  WHERE ts.Tank_ID = :p_TankId", conn);
            cmdLoad.Transaction = transaction;
            cmdLoad.BindByName = true;
            cmdLoad.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tankId;
            currentLoad = Convert.ToDecimal(await cmdLoad.ExecuteScalarAsync());

            // 4. خوارزمية التكيف الذكي (Adaptive Maintenance Logic)
            decimal loadRatio = tankVolume > 0 ? (currentLoad / tankVolume) : 0;
            int nextDays;
            int waterChangePercent;
            string loadDescription;

            if (loadRatio > 0.85m) // حمل خطر / عالي جداً
            {
                nextDays = taskType == "Filter Clean" ? 14 : 4;
                waterChangePercent = 30;
                loadDescription = "حمل بيولوجي عالي ⚠️";
            }
            else if (loadRatio >= 0.50m) // حمل متوسط (طبيعي)
            {
                nextDays = taskType == "Filter Clean" ? 30 : 7;
                waterChangePercent = 20;
                loadDescription = "إشغال طبيعي";
            }
            else // حمل منخفض
            {
                nextDays = taskType == "Filter Clean" ? 45 : 14;
                waterChangePercent = 15;
                loadDescription = "حمل بيولوجي منخفض";
            }

            // بناء الرسالة الديناميكية التي ستظهر للزبون
            string nextAlertMsg = taskType == "Filter Clean"
                ? $"تنظيف الفلتر ({loadDescription})"
                : $"تغيير {waterChangePercent}% من المياه ({loadDescription})";

            // تحديد موعد الأساس: إذا كان الزبون متأخراً، يُحسب الموعد الجديد من اليوم. إذا أنجز مبكراً، يُرحل من تاريخ الاستحقاق
            DateTime baseDate = currentDueDate.Date > DateTime.Now.Date ? currentDueDate.Date : DateTime.Now.Date;
            DateTime nextDueDate = baseDate.AddDays(nextDays);

            // 5. جدولة المهمة القادمة بالمعطيات الديناميكية
            using var cmdNext = new OracleCommand(
                @"INSERT INTO Maintenance_Logs (Tank_ID, Task_Type, Alert_Message, Due_Date, Is_Completed)
                  VALUES (:p_TankId, :p_Type, :p_Msg, :p_NextDue, 'N')", conn);
            cmdNext.Transaction = transaction;
            cmdNext.BindByName = true;
            cmdNext.Parameters.Add("p_TankId", OracleDbType.Int32).Value = tankId;
            cmdNext.Parameters.Add("p_Type", OracleDbType.Varchar2).Value = taskType;
            cmdNext.Parameters.Add("p_Msg", OracleDbType.Varchar2).Value = nextAlertMsg;
            cmdNext.Parameters.Add("p_NextDue", OracleDbType.Date).Value = nextDueDate;
            await cmdNext.ExecuteNonQueryAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                Success = true,
                Message = $"تم الإنجاز! بناءً على الحمل البيولوجي ({loadRatio:P0}) تم جدولة الصيانة القادمة بعد {nextDays} أيام."
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { Success = false, Message = ex.Message });
        }
    }

    // 8. GET /api/Inventory : جلب كافة أصناف المخزون للبائع
    [HttpGet("Inventory")]
    public async Task<IActionResult> GetAllInventory()
    {
        var items = new List<object>();
        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        using var cmd = new OracleCommand(
            @"SELECT Item_ID, Species_ID, Item_Name, Category, Stock_Quantity, Unit_Price, Last_Restocked
              FROM Inventory ORDER BY Category, Item_Name", conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new
            {
                ItemId = reader.GetInt32(0),
                SpeciesId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                ItemName = reader.GetString(2),
                Category = reader.GetString(3),
                StockQuantity = reader.GetInt32(4),
                UnitPrice = reader.GetDecimal(5),
                LastRestocked = reader.GetDateTime(6).ToString("yyyy-MM-dd")
            });
        }
        return Ok(items);
    }

    // 9. PUT /api/Inventory/{itemId} : تحديث كمية وسعر صنف في المخزون
    [HttpPut("Inventory/{itemId}")]
    public async Task<IActionResult> UpdateInventoryItem(int itemId, [FromBody] UpdateInventoryRequest req)
    {
        if (req.StockQuantity < 0 || req.UnitPrice < 0)
            return BadRequest(new { Message = "الكمية والسعر يجب أن تكون قيماً موجبة." });

        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        using var cmd = new OracleCommand(
            @"UPDATE Inventory 
              SET Stock_Quantity = :p_Qty, Unit_Price = :p_Price, Last_Restocked = CURRENT_TIMESTAMP
              WHERE Item_ID = :p_Id", conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("p_Qty", OracleDbType.Int32).Value = req.StockQuantity;
        cmd.Parameters.Add("p_Price", OracleDbType.Decimal).Value = req.UnitPrice;
        cmd.Parameters.Add("p_Id", OracleDbType.Int32).Value = itemId;

        int rows = await cmd.ExecuteNonQueryAsync();
        if (rows == 0) return NotFound(new { Message = "الصنف غير موجود." });

        return Ok(new { Message = "تم تحديث المخزون والسعر بنجاح." });
    }

    // 10. POST /api/Inventory : إضافة صنف جديد للمتجر (أدوية، أعلاف، معدات، نباتات، أسماك)
    [HttpPost("Inventory")]
    public async Task<IActionResult> AddInventoryItem([FromBody] CreateInventoryRequest req)
    {
        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        using var cmd = new OracleCommand(
            @"INSERT INTO Inventory (Species_ID, Item_Name, Category, Stock_Quantity, Unit_Price, Last_Restocked)
              VALUES (:p_SpeciesId, :p_Name, :p_Cat, :p_Qty, :p_Price, CURRENT_TIMESTAMP)", conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("p_SpeciesId", OracleDbType.Int32).Value = req.SpeciesId.HasValue ? req.SpeciesId.Value : DBNull.Value;
        cmd.Parameters.Add("p_Name", OracleDbType.Varchar2).Value = req.ItemName;
        cmd.Parameters.Add("p_Cat", OracleDbType.Varchar2).Value = req.Category;
        cmd.Parameters.Add("p_Qty", OracleDbType.Int32).Value = req.StockQuantity;
        cmd.Parameters.Add("p_Price", OracleDbType.Decimal).Value = req.UnitPrice;

        await cmd.ExecuteNonQueryAsync();
        return Ok(new { Message = "تمت إضافة الصنف إلى مخزون متجر رشدي بنجاح." });
    }
}