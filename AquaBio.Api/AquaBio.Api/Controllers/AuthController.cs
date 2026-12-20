using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Oracle.ManagedDataAccess.Client;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Data;

namespace AquaBio.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly string _connString;

        public AuthController(IConfiguration config)
        {
            _config = config;
            _connString = _config.GetConnectionString("OracleDb")!;
        }

        // 1. مسار إنشاء حساب جديد (Registration)
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            using var conn = new OracleConnection(_connString);
            conn.Open();

            // التحقق من عدم تكرار رقم الهاتف
            using var cmdCheck = new OracleCommand("SELECT COUNT(*) FROM Users WHERE Phone_Number = :p_Phone", conn);
            cmdCheck.Parameters.Add("p_Phone", OracleDbType.Varchar2).Value = request.PhoneNumber;
            
            if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                return BadRequest(new { Message = "رقم الهاتف مسجل مسبقاً." });

            // تشفير كلمة المرور (Hashing)
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // الإدراج في قاعدة البيانات
            using var cmdInsert = new OracleCommand(
                "INSERT INTO Users (Full_Name, Phone_Number, Password_Hash, Loyalty_Points) VALUES (:p_Name, :p_Phone, :p_Hash, 0)", conn);
            
            cmdInsert.Parameters.Add("p_Name", OracleDbType.Varchar2).Value = request.FullName;
            cmdInsert.Parameters.Add("p_Phone", OracleDbType.Varchar2).Value = request.PhoneNumber;
            cmdInsert.Parameters.Add("p_Hash", OracleDbType.Varchar2).Value = hashedPassword;
            
            cmdInsert.ExecuteNonQuery();

            return Ok(new { Message = "تم إنشاء الحساب بنجاح، يمكنك تسجيل الدخول الآن." });
        }

        // 2. مسار تسجيل الدخول الفعلي (Login)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            using var conn = new OracleConnection(_connString);
            await conn.OpenAsync(); // فتح الاتصال بشكل غير متزامن

            using var cmd = new OracleCommand("SELECT User_ID, Password_Hash, Loyalty_Points FROM Users WHERE Phone_Number = :p_Phone", conn);
            cmd.Parameters.Add("p_Phone", OracleDbType.Varchar2).Value = request.PhoneNumber;

            using var reader = await cmd.ExecuteReaderAsync(); // جلب البيانات بشكل غير متزامن

            if (!await reader.ReadAsync())
                return Unauthorized(new { Message = "رقم الهاتف أو كلمة المرور غير صحيحة." });

            int userId = reader.GetInt32(0);
            string dbHash = reader.GetString(1);
            int loyaltyPoints = reader.GetInt32(2);

            if (dbHash == "PENDING_MIGRATION")
                return Unauthorized(new { Message = "حساب قديم: يرجى التسجيل كزبون جديد." });

            // تشغيل الـ BCrypt في مسار معالجة خلفي (Background Task) لمنع تجميد الخادم
            bool isPasswordValid = await Task.Run(() => BCrypt.Net.BCrypt.Verify(request.Password, dbHash));

            if (!isPasswordValid)
                return Unauthorized(new { Message = "رقم الهاتف أو كلمة المرور غير صحيحة." });

            if (!string.IsNullOrWhiteSpace(request.FcmToken))
            {
                using var cmdUpdate = new OracleCommand(
                    "UPDATE Users SET FCM_Token = :p_token WHERE User_ID = :p_id", conn);
                cmdUpdate.Parameters.Add("p_token", OracleDbType.Varchar2).Value = request.FcmToken;
                cmdUpdate.Parameters.Add("p_id", OracleDbType.Int32).Value = userId;
                await cmdUpdate.ExecuteNonQueryAsync();
            }

            var token = GenerateJwtToken(userId, request.PhoneNumber, loyaltyPoints);
            return Ok(new { Token = token, Message = "تم تسجيل الدخول بنجاح" });
        }

        private string GenerateJwtToken(int userId, string phoneNumber, int loyaltyPoints)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim("phone", phoneNumber),
                new Claim("loyalty_points", loyaltyPoints.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(Convert.ToDouble(_config["Jwt:ExpireDays"])),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginRequest 
    { 
        public required string PhoneNumber { get; set; } 
        public required string Password { get; set; }
        public string? FcmToken { get; set; }
    }

    public class RegisterRequest 
    { 
        public required string FullName { get; set; }
        public required string PhoneNumber { get; set; } 
        public required string Password { get; set; } 
    }
}