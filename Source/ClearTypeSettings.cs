using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ScreenGlass;

internal static class ClearTypeSettings
{
    private const uint GetFontSmoothing = 0x004A;
    private const uint GetSmoothingType = 0x200A;
    private const uint GetSmoothingContrast = 0x200C;
    private const uint SetSmoothingContrast = 0x200D;
    private const int ClearType = 2;
    private const uint UpdateProfile = 0x01;
    private const uint BroadcastChange = 0x02;

    internal static int? ReadContrast()
    {
        if (Read(GetFontSmoothing) == 0 || Read(GetSmoothingType) != ClearType) return null;
        return Read(GetSmoothingContrast);
    }

    internal static void ApplyContrast(int contrast)
    {
        if (contrast is < 1000 or > 2200) throw new ArgumentOutOfRangeException(nameof(contrast));
        if (!WriteParameter(SetSmoothingContrast, 0, contrast, UpdateProfile | BroadcastChange))
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    private static int Read(uint action)
    {
        if (!ReadParameter(action, 0, out int value, 0))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        return value;
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true, SetLastError = true)]
    private static extern bool ReadParameter(uint action, uint uiParam, out int value, uint flags);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true, SetLastError = true)]
    private static extern bool WriteParameter(uint action, uint uiParam, nint value, uint flags);
}
