using System.Text.Json;
using System.Text.RegularExpressions;

namespace StudyBell;

public sealed class AppConfig
{
    public int DurationMinutes { get; set; } = 25;
    public int IdleMinutes { get; set; } = 15;
    public string AlarmPhrase { get; set; } = "你该学习了，请回到电脑前继续学习。";
    public string VoiceName { get; set; } = "Microsoft Huihui";
    public bool PhoneEnabled { get; set; }
    public string NtfyServer { get; set; } = "https://ntfy.sh";
    public string NtfyTopic { get; set; } = "";
    public bool ScheduleEnabled { get; set; }
    public string ScheduleStart { get; set; } = "20:00";
    public string ScheduleEnd { get; set; } = "21:00";

    public static string DataDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudyBell");

    public static string ConfigPath => Path.Combine(DataDirectory, "config.json");

    public static AppConfig Load()
    {
        try
        {
            var json = File.ReadAllText(ConfigPath);
            var config = JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
            config.Validate();
            return config;
        }
        catch (Exception ex) when (
            ex is IOException or JsonException or UnauthorizedAccessException or
            ArgumentException)
        {
            return new AppConfig();
        }
    }

    public void Save()
    {
        Validate();
        Directory.CreateDirectory(DataDirectory);
        var temporary = ConfigPath + ".tmp";
        File.WriteAllText(
            temporary,
            JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, ConfigPath, true);
    }

    public void Validate()
    {
        if (DurationMinutes is < 1 or > 480)
            throw new ArgumentException("学习时长必须在 1 到 480 分钟之间。");
        if (IdleMinutes is < 1 or > 120)
            throw new ArgumentException("空闲提醒时间必须在 1 到 120 分钟之间。");
        if (string.IsNullOrWhiteSpace(AlarmPhrase))
            throw new ArgumentException("铃声文字不能为空。");
        ScheduleHelper.ParseClock(ScheduleStart);
        ScheduleHelper.ParseClock(ScheduleEnd);
        if (ScheduleStart == ScheduleEnd)
            throw new ArgumentException("开始时间和结束时间不能相同。");
        if (!Uri.TryCreate(NtfyServer, UriKind.Absolute, out var server) ||
            server.Scheme is not ("http" or "https"))
            throw new ArgumentException("通知服务器必须以 http:// 或 https:// 开头。");
    }

    public static string NewNotificationTopic()
        => $"studybell-{Guid.NewGuid():N}";
}

public static partial class ScheduleHelper
{
    [GeneratedRegex(@"^(?<hour>\d{1,2}):(?<minute>\d{2})$")]
    private static partial Regex ClockPattern();

    public static TimeOnly ParseClock(string text)
    {
        var match = ClockPattern().Match(text.Trim());
        if (!match.Success ||
            !int.TryParse(match.Groups["hour"].Value, out var hour) ||
            !int.TryParse(match.Groups["minute"].Value, out var minute) ||
            hour is < 0 or > 23 ||
            minute is < 0 or > 59)
            throw new ArgumentException("时间格式应为 HH:MM，例如 20:00。");
        return new TimeOnly(hour, minute);
    }

    public static bool IsWithin(TimeOnly now, string start, string end)
    {
        var from = ParseClock(start);
        var until = ParseClock(end);
        if (from == until)
            throw new ArgumentException("开始时间和结束时间不能相同。");
        return from < until
            ? now >= from && now < until
            : now >= from || now < until;
    }
}

