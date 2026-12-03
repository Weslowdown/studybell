using StudyBell;

var failures = new List<string>();

void Check(bool condition, string message)
{
    if (!condition)
        failures.Add(message);
}

Check(
    ScheduleHelper.IsWithin(new TimeOnly(20, 30), "20:00", "21:00"),
    "normal schedule should include 20:30");
Check(
    !ScheduleHelper.IsWithin(new TimeOnly(21, 0), "20:00", "21:00"),
    "normal schedule should exclude the end boundary");
Check(
    ScheduleHelper.IsWithin(new TimeOnly(23, 30), "23:00", "00:30"),
    "midnight schedule should include 23:30");
Check(
    ScheduleHelper.IsWithin(new TimeOnly(0, 10), "23:00", "00:30"),
    "midnight schedule should include 00:10");
Check(
    !ScheduleHelper.IsWithin(new TimeOnly(12, 0), "23:00", "00:30"),
    "midnight schedule should exclude noon");

try
{
    ScheduleHelper.ParseClock("25:00");
    failures.Add("invalid clock should throw");
}
catch (ArgumentException)
{
}

var config = new AppConfig();
config.Validate();
Check(config.IdleMinutes == 15, "default idle minutes should be 15");
Check(
    AppConfig.NewNotificationTopic().StartsWith("studybell-"),
    "notification topic should have a recognizable prefix");
Check(
    AppConfig.NewNotificationTopic() != AppConfig.NewNotificationTopic(),
    "notification topics should be unique");

var temporary = Path.Combine(Path.GetTempPath(), $"studybell-tests-{Guid.NewGuid():N}");
Directory.CreateDirectory(temporary);
try
{
    var statsPath = Path.Combine(temporary, "stats.json");
    var store = new StatsStore(statsPath);
    var today = new DateTime(2026, 12, 3, 20, 0, 0);
    store.AddSession(today, today.AddMinutes(25), 2, true, "test");
    var summary = store.WeeklySummary(new DateTime(2026, 12, 3));
    Check(summary.Minutes == 25, "weekly summary minutes should be 25");
    Check(summary.Sessions == 1, "weekly summary sessions should be 1");
    Check(summary.Interruptions == 2, "weekly summary interruptions should be 2");
}
finally
{
    Directory.Delete(temporary, recursive: true);
}

if (failures.Count > 0)
{
    foreach (var failure in failures)
        Console.Error.WriteLine($"FAIL: {failure}");
    return 1;
}

Console.WriteLine("All StudyBell tests passed.");
return 0;
