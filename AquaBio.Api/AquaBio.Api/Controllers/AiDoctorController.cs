using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Text.Json;
using System.Text;

namespace AquaBio.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AiDoctorController : ControllerBase
{
    private readonly string _connectionString;
    private readonly string _geminiApiKey;
    private readonly HttpClient _httpClient;

    public AiDoctorController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OracleDb")!;
        _geminiApiKey = configuration["GeminiApiKey"]!;
        _httpClient = new HttpClient();
    }

    [HttpPost("ask")]
    public async Task<IActionResult> AskDoctor([FromBody] AiRequest request)
    {
        try
        {
            string phone = User.Claims.FirstOrDefault(c => c.Type == "phone")?.Value ?? "";

            var contextData = await GetUserAndStoreContextSafelyAsync(phone);

            string systemPrompt = $@"أنت طبيب بيطري وخبير أسماك زينة تعمل في 'متجر رشدي للطيور والأسماك' في الأردن.
مهمتك: تقديم نصائح طبية علمية، فحص توافق الأسماك للمستخدم، وتشخيص الأمراض من الصور أو الوصف.

بيانات الزبون والمخزون الحية في متجر رشدي الآن:
- أحواض الزبون الحالية: {contextData.TanksJson}
- سندات الخصم الفعالة لدى الزبون: {contextData.VouchersJson}
- المنتجات والأدوية والأسماك المتوفرة حالياً في مخزون متجر رشدي مع أسعارها بالدينار الأردني: {contextData.InventoryJson}

قواعد صارمة:
1. تحدث بلهجة أردنية ودودة ومحترفة ومباشرة.
2. إذا سألك عن توافق سمكة، اعتمد على بيانات أحواضه (السعة باللتر، الأسماك الحالية، العدوانية) وأخبره بالسعر والتوفر من قائمة المخزون.
3. إذا شخصت مرضاً أو مشكلة في المياه، رشح له بالاسم الدواء أو المعدات المتوفرة في قائمة مخزون متجر رشدي مع ذكر سعرها بالدينار الأردني، وذكره باستخدام سندات الخصم الفعالة لديه إن وجدت.
4. إذا لم يكن السؤال متعلقاً بالأسماك أو المتجر، اعتذر بلباقة.";

            var requestBody = BuildGeminiRequest(systemPrompt, request.Message, request.Base64Image);

            var response = await _httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1/models/gemini-3.1-flash-lite:generateContent?key={_geminiApiKey}",
                new StringContent(requestBody, Encoding.UTF8, "application/json"));

            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode(500, new { Message = "خطأ في اتصال Gemini", Details = responseString });

            using var doc = JsonDocument.Parse(responseString);
            var aiText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            return Ok(new { Answer = aiText });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = ex.Message });
        }
    }

    private async Task<(string TanksJson, string VouchersJson, string InventoryJson)> GetUserAndStoreContextSafelyAsync(string phone)
    {
        string tanksJson = "[]";
        string vouchersJson = "[]";
        string inventoryJson = "[]";

        try
        {
            using var connection = new OracleConnection(_connectionString);
            await connection.OpenAsync();

            // 1. جلب أحواض الزبون العلائقية
            try
            {
                var sqlTanks = @"
                    SELECT t.Tank_ID, t.Tank_Name, t.Volume_Liters, t.Water_Type,
                           fs.Common_Name, ts.Quantity, fs.Liters_Per_Fish, fs.Aggression_Level
                    FROM Tanks t
                    JOIN Users u ON t.User_ID = u.User_ID
                    LEFT JOIN Tank_Stocking ts ON t.Tank_ID = ts.Tank_ID
                    LEFT JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID
                    WHERE u.Phone_Number = :phone";

                using var cmdTanks = new OracleCommand(sqlTanks, connection);
                cmdTanks.BindByName = true;
                cmdTanks.Parameters.Add(new OracleParameter("phone", phone));

                using var readerTanks = await cmdTanks.ExecuteReaderAsync();
                var tankDict = new Dictionary<int, dynamic>();

                while (await readerTanks.ReadAsync())
                {
                    int tankId = readerTanks.GetInt32(0);
                    if (!tankDict.ContainsKey(tankId))
                    {
                        tankDict[tankId] = new
                        {
                            Name = readerTanks.GetString(1),
                            VolumeLiters = readerTanks.GetDecimal(2),
                            WaterType = readerTanks.IsDBNull(3) ? "مياه عذبة" : readerTanks.GetString(3),
                            Fishes = new List<object>()
                        };
                    }

                    if (!readerTanks.IsDBNull(4))
                    {
                        ((List<object>)tankDict[tankId].Fishes).Add(new
                        {
                            Species = readerTanks.GetString(4),
                            Qty = readerTanks.GetInt32(5),
                            LitersPerFish = readerTanks.GetDecimal(6),
                            Aggression = readerTanks.GetInt32(7)
                        });
                    }
                }
                tanksJson = JsonSerializer.Serialize(tankDict.Values);
            }
            catch { }

            // 2. جلب السندات الفعالة للزبون
            try
            {
                using var cmdVouchers = new OracleCommand(
                    @"SELECT Title, Expiry_Date FROM LoyaltyVouchers 
                      WHERE Phone_Number = :phone AND Is_Used = 0 AND (Expiry_Date IS NULL OR Expiry_Date >= TRUNC(SYSDATE))", connection);
                cmdVouchers.BindByName = true;
                cmdVouchers.Parameters.Add(new OracleParameter("phone", phone));

                using var readerVouchers = await cmdVouchers.ExecuteReaderAsync();
                var vouchers = new List<object>();
                while (await readerVouchers.ReadAsync())
                {
                    vouchers.Add(new
                    {
                        Title = readerVouchers.GetString(0),
                        Expires = readerVouchers.GetDateTime(1).ToString("yyyy-MM-dd")
                    });
                }
                vouchersJson = JsonSerializer.Serialize(vouchers);
            }
            catch { }

            // 3. جلب المخزون المتوفر في المتجر (الأدوية، المعدات، الأعلاف، النباتات، الأسماك)
            try
            {
                using var cmdInv = new OracleCommand(
                    @"SELECT Item_Name, Category, Unit_Price, Stock_Quantity 
                      FROM Inventory 
                      WHERE Stock_Quantity > 0 
                      ORDER BY Category, Item_Name", connection);

                using var readerInv = await cmdInv.ExecuteReaderAsync();
                var items = new List<object>();
                while (await readerInv.ReadAsync())
                {
                    items.Add(new
                    {
                        Item = readerInv.GetString(0),
                        Category = readerInv.GetString(1),
                        PriceJOD = readerInv.GetDecimal(2),
                        AvailableQty = readerInv.GetInt32(3)
                    });
                }
                inventoryJson = JsonSerializer.Serialize(items);
            }
            catch { }
        }
        catch { }

        return (tanksJson, vouchersJson, inventoryJson);
    }

    private string BuildGeminiRequest(string systemPrompt, string userMessage, string? base64Image)
    {
        var parts = new List<object> { new { text = userMessage } };

        if (!string.IsNullOrEmpty(base64Image))
        {
            parts.Add(new
            {
                inline_data = new
                {
                    mime_type = "image/jpeg",
                    data = base64Image
                }
            });
        }

        var body = new
        {
            system_instruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = new[] { new { parts = parts } }
        };

        return JsonSerializer.Serialize(body);
    }
}

public class AiRequest
{
    public required string Message { get; set; }
    public string? Base64Image { get; set; }
}