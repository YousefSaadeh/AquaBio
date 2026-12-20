using Microsoft.AspNetCore.Mvc;
using AquaBio.Api.Services;

namespace AquaBio.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationController : ControllerBase
{
    private readonly NotificationService _notificationService;

    // حقن خدمة الإشعارات (Dependency Injection)
    public NotificationController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpPost("test-send")]
    public async Task<IActionResult> TestSend([FromBody] NotificationRequest request)
    {
        // استدعاء الخدمة التي برمجناها مسبقاً
        bool isSuccess = await _notificationService.SendNotificationAsync(request.Token, request.Title, request.Body);

        if (isSuccess)
            return Ok(new { Message = "تم إرسال الإشعار بنجاح لزبائن متجر رشدي!" });

        return StatusCode(500, new { Message = "فشل الإرسال، راجع شاشة الـ Console." });
    }
}

// كلاس مساعد لاستقبال البيانات من Swagger
public class NotificationRequest
{
    public required string Token { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
}