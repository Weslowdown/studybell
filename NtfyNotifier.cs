using System.Net.Http.Headers;

namespace StudyBell;

public static class NtfyNotifier
{
    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(8),
    };

    public static async Task<(bool Success, string Message)> SendAsync(
        string server,
        string topic,
        string message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topic))
            return (false, "尚未设置手机通知频道。");
        try
        {
            var url = $"{server.TrimEnd('/')}/{Uri.EscapeDataString(topic.Trim())}";
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(message, System.Text.Encoding.UTF8, "text/plain"),
            };
            request.Headers.TryAddWithoutValidation("Title", "StudyBell");
            request.Headers.TryAddWithoutValidation("Priority", "high");
            request.Headers.TryAddWithoutValidation("Tags", "alarm_clock,books");
            using var response = await Client.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode
                ? (true, "手机通知已发送。")
                : (false, $"通知服务返回 HTTP {(int)response.StatusCode}。");
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            return (false, $"手机通知发送失败：{ex.Message}");
        }
    }
}
