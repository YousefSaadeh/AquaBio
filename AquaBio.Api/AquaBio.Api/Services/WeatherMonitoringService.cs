using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System.Text.Json;

namespace AquaBio.Api.Services;

public class WeatherMonitoringService : BackgroundService
{
    private readonly ILogger<WeatherMonitoringService> _logger;
    private readonly string _connString;
    private readonly HttpClient _httpClient;
    private readonly NotificationService _notificationService;

    private const string WeatherApiUrl = "https://api.open-meteo.com/v1/forecast?latitude=32.05&longitude=35.84&daily=temperature_2m_max,temperature_2m_min&timezone=auto&forecast_days=1";

    public WeatherMonitoringService(ILogger<WeatherMonitoringService> logger, IConfiguration config, NotificationService notificationService)
    {
        _logger = logger;
        _connString = config.GetConnectionString("OracleDb")!;
        _notificationService = notificationService;
        _httpClient = new HttpClient();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("بدء خدمة مراقبة الطقس والصيانة...");

        // 1. تشغيل الفحص فوراً عند إقلاع السيرفر دون انتظار 24 ساعة
        try
        {
            await ProcessWeatherAlertsAsync();
            await ProcessMaintenanceRemindersAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "خطأ أثناء الفحص الأولي للطقس والصيانة.");
        }

        // 2. تكرار الفحص دورياً كل 24 ساعة
        using var timer = new PeriodicTimer(TimeSpan.FromHours(24));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await ProcessWeatherAlertsAsync();
                await ProcessMaintenanceRemindersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في خدمة الطقس الدورية.");
            }
        }
    }

    private async Task ProcessMaintenanceRemindersAsync()
    {
        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        var query = @"
            SELECT t.Tank_Name, m.Alert_Message, u.FCM_Token
            FROM Maintenance_Logs m
            JOIN Tanks t ON m.Tank_ID = t.Tank_ID
            JOIN Users u ON t.User_ID = u.User_ID
            WHERE m.Is_Completed = 'N' 
              AND TRUNC(m.Due_Date) <= TRUNC(SYSDATE)
              AND u.FCM_Token IS NOT NULL";

        using var cmd = new OracleCommand(query, conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            string tankName = reader.GetString(0);
            string alertMsg = reader.IsDBNull(1) ? "تغيير دوري 20% من مياه الحوض" : reader.GetString(1);
            string fcmToken = reader.GetString(2);

            await _notificationService.SendNotificationAsync(
                fcmToken,
                $"تذكير صيانة: {tankName} 💧",
                $"حان موعد ({alertMsg}). الحفاظ على موعد الصيانة يحمي أسماكك من الأمونيا!");
        }
    }

    private async Task UpdateTankAlertAsync(OracleConnection conn, int tankId, string? alertMessage)
    {
        using var cmd = new OracleCommand("UPDATE Tanks SET Weather_Alert = :msg WHERE Tank_ID = :id", conn);
        cmd.BindByName = true;
        cmd.Parameters.Add(new OracleParameter("msg", alertMessage ?? (object)DBNull.Value));
        cmd.Parameters.Add(new OracleParameter("id", tankId));
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task ProcessWeatherAlertsAsync()
    {
        var response = await _httpClient.GetAsync(WeatherApiUrl);
        response.EnsureSuccessStatusCode();

        var jsonResponse = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonResponse);
        var daily = doc.RootElement.GetProperty("daily");
        decimal maxTemp = daily.GetProperty("temperature_2m_max")[0].GetDecimal();
        decimal minTemp = daily.GetProperty("temperature_2m_min")[0].GetDecimal();

        using var conn = new OracleConnection(_connString);
        await conn.OpenAsync();

        // جلب الأحواض التي تحتوي على أسماك مع أقصى درجة صغرى وأدنى درجة عظمى مسموحة فيها
        var query = @"
            SELECT t.Tank_ID, t.Tank_Name, u.FCM_Token,
                   fs.Common_Name, fs.Min_Temp, fs.Max_Temp
            FROM Tanks t
            JOIN Users u ON t.User_ID = u.User_ID
            JOIN Tank_Stocking ts ON t.Tank_ID = ts.Tank_ID
            JOIN Fish_Species fs ON ts.Species_ID = fs.Species_ID";

        using var cmd = new OracleCommand(query, conn);
        using var reader = await cmd.ExecuteReaderAsync();

        var tankAlerts = new Dictionary<int, (string TankName, string? FcmToken, string? AlertMsg, string? AlertTitle)>();

        while (await reader.ReadAsync())
        {
            int tankId = reader.GetInt32(0);
            string tankName = reader.GetString(1);
            string? fcmToken = reader.IsDBNull(2) ? null : reader.GetString(2);
            string fishName = reader.GetString(3);
            decimal fishMinTemp = reader.GetDecimal(4);
            decimal fishMaxTemp = reader.GetDecimal(5);

            if (!tankAlerts.ContainsKey(tankId))
                tankAlerts[tankId] = (tankName, fcmToken, null, null);

            if (tankAlerts[tankId].AlertMsg != null) continue;

            if (minTemp < fishMinTemp)
            {
                tankAlerts[tankId] = (
                    tankName,
                    fcmToken,
                    $"الحرارة الصغرى غداً ({minTemp}°C) أقل من الحد الآمن لسمك '{fishName}' ({fishMinTemp}°C). يرجى ضبط السخان!",
                    "تنبيه طقس: انخفاض حرارة ❄️"
                );
            }
            else if (maxTemp > fishMaxTemp)
            {
                tankAlerts[tankId] = (
                    tankName,
                    fcmToken,
                    $"الحرارة العظمى غداً ({maxTemp}°C) أعلى من الحد الآمن لسمك '{fishName}' ({fishMaxTemp}°C). يرجى تبريد وتهوية الحوض!",
                    "تنبيه طقس: ارتفاع حرارة ☀️"
                );
            }
        }

        foreach (var kvp in tankAlerts)
        {
            await UpdateTankAlertAsync(conn, kvp.Key, kvp.Value.AlertMsg);
            if (kvp.Value.AlertMsg != null && !string.IsNullOrEmpty(kvp.Value.FcmToken))
            {
                await _notificationService.SendNotificationAsync(kvp.Value.FcmToken, kvp.Value.AlertTitle!, kvp.Value.AlertMsg);
            }
        }
    }
}