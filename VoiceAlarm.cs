using System.Diagnostics;
using System.Text;

namespace StudyBell;

public sealed class VoiceAlarm : IDisposable
{
    private Process? _process;

    public void Speak(string text, string voiceName)
    {
        Stop();
        const string script = """
            Add-Type -AssemblyName System.Speech
            $speaker = New-Object System.Speech.Synthesis.SpeechSynthesizer
            try {
              if ($env:STUDYBELL_VOICE) { $speaker.SelectVoice($env:STUDYBELL_VOICE) }
            } catch {}
            $speaker.Rate = 0
            $speaker.Volume = 100
            $speaker.Speak($env:STUDYBELL_TEXT)
            """;
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add("-NoLogo");
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-NonInteractive");
        startInfo.ArgumentList.Add("-WindowStyle");
        startInfo.ArgumentList.Add("Hidden");
        startInfo.ArgumentList.Add("-EncodedCommand");
        startInfo.ArgumentList.Add(encoded);
        startInfo.Environment["STUDYBELL_TEXT"] = text;
        startInfo.Environment["STUDYBELL_VOICE"] = voiceName;
        _process = Process.Start(startInfo);
    }

    public void Stop()
    {
        try
        {
            if (_process is { HasExited: false })
                _process.Kill();
        }
        catch
        {
            // The speech process may have finished between the check and Kill().
        }
        _process?.Dispose();
        _process = null;
    }

    public void Dispose() => Stop();
}

