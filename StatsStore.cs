using System.Text.Json;

namespace StudyBell;

public sealed record StudySession(
    DateTime StartedAt,
    DateTime EndedAt,
    int ElapsedSeconds,
    int Interruptions,
    bool Completed,
    string Source);

public sealed class StatsFile
{
    public List<StudySession> Sessions { get; set; } = [];
}

public sealed class StatsStore
{
    private readonly string _path;

    public StatsStore(string? path = null)
    {
        _path = path ?? Path.Combine(AppConfig.DataDirectory, "stats.json");
    }

    public StatsFile Load()
    {
        try
        {
            return JsonSerializer.Deserialize<StatsFile>(File.ReadAllText(_path))
                ?? new StatsFile();
        }
        catch (Exception ex) when (
            ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new StatsFile();
        }
    }

    public void AddSession(
        DateTime startedAt,
        DateTime endedAt,
        int interruptions,
        bool completed,
        string source)
    {
        var elapsed = Math.Max(0, (int)(endedAt - startedAt).TotalSeconds);
        if (elapsed < 1)
            return;

        var stats = Load();
        stats.Sessions.Add(new StudySession(
            startedAt,
            endedAt,
            elapsed,
            Math.Max(0, interruptions),
            completed,
            source));
        stats.Sessions = stats.Sessions.TakeLast(500).ToList();

        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var temporary = _path + ".tmp";
        File.WriteAllText(
            temporary,
            JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, _path, true);
    }

    public (int Minutes, int Sessions, int Interruptions) WeeklySummary(
        DateTime? current = null)
    {
        var today = (current ?? DateTime.Now).Date;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var sessions = Load().Sessions.Where(
            item => item.StartedAt.Date >= monday && item.StartedAt.Date <= today);
        var seconds = sessions.Sum(item => item.ElapsedSeconds);
        return (
            (int)Math.Round(seconds / 60d),
            sessions.Count(),
            sessions.Sum(item => item.Interruptions));
    }
}

