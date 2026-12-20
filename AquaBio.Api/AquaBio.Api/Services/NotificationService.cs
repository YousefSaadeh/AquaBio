using FirebaseAdmin.Messaging;

namespace AquaBio.Api.Services;

public class NotificationService
{
    public async Task<bool> SendNotificationAsync(string fcmToken, string title, string body)
    {
        if (string.IsNullOrWhiteSpace(fcmToken)) return false;

        var message = new Message()
        {
            Token = fcmToken,
            Notification = new Notification()
            {
                Title = title,
                Body = body
            }
        };

        try
        {
            // إرسال الإشعار الفوري لهاتف الزبون
            string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            Console.WriteLine($"[FCM Success] Sent to {fcmToken.Substring(0, 10)}... | Response: {response}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[FCM Error] {ex.Message}");
            return false;
        }
    }
}