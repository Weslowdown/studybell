using System.Runtime.InteropServices;

namespace StudyBell;

internal static class IdleDetector
{
    [StructLayout(LayoutKind.Sequential)]
    private struct LastInputInfo
    {
        public uint Size;
        public uint Time;
    }

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LastInputInfo info);

    public static double Seconds()
    {
        var info = new LastInputInfo { Size = (uint)Marshal.SizeOf<LastInputInfo>() };
        if (!GetLastInputInfo(ref info))
            return 0;
        var current = unchecked((uint)Environment.TickCount);
        var elapsed = unchecked(current - info.Time);
        return elapsed / 1000d;
    }
}

