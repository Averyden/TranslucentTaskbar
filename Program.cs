using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;

//! i dont like downloading third party apps for this bs when i can just make my own. :(

namespace TranslucentTaskbar;

internal enum AccentState
{
    ACCENT_DISABLED = 0,
    ACCENT_ENABLE_GRADIENT = 1,             // solid color, opague
    ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,  // fully see-through with tint
    ACCENT_ENABLE_BLURBEHIND = 3,           // blur + tint (smooth on w10)
    ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,    // acryllic + tint (might lag on w10)
}


[StructLayout(LayoutKind.Sequential)]
internal struct AccentPolicy
{
    public AccentState AccentState;
    public uint AccentFlags;
    public uint GradientColor;
    public int AnimationId;
}


internal enum WindowCompositionAttribute
{
    WCA_ACCENT_POLICY = 19,
}

[StructLayout(LayoutKind.Sequential)]
internal struct WindowCompositionAttributeData
{
    public WindowCompositionAttribute Attribute;
    public IntPtr Data;
    public int SizeOfData;
}

internal static class Native
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

    [DllImport("user32.dll")]
    internal static extern int SetWindowCompositionAttribute(IntPtr hWnd, ref WindowCompositionAttributeData data);

    internal delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    internal static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    internal static extern int GetClassName(IntPtr hWnd, StringBuilder name, int maxCount);
}

