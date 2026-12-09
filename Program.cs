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


 internal static class Program
{
    public static void Main()
    {
        Console.WriteLine("[B] blur  [A] acrylic  [T] transparent  [D] restore  [Q] quit");

        while(true)
        {
            switch(Console.ReadKey(intercept: true).Key)
            {
                case ConsoleKey.B:
                    ApplyToAllTaskbars(AccentState.ACCENT_ENABLE_BLURBEHIND, 0x66000000);
                    Console.WriteLine("blur");
                    break;
                case ConsoleKey.A:
                    ApplyToAllTaskbars(AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND, 0xAA202020);
                    Console.WriteLine("acrylic");
                    break;
                case ConsoleKey.T:
                    ApplyToAllTaskbars(AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT, 0x00000000);
                    Console.WriteLine("transparent");
                    break;
                case ConsoleKey.D:
                    ApplyToAllTaskbars(AccentState.ACCENT_DISABLED, 0);
                    Console.WriteLine("restored");
                    break;
                case ConsoleKey.Q:
                    ApplyToAllTaskbars(AccentState.ACCENT_DISABLED, 0);
                    return;
            }
        }
    }

    private static void ApplyToAllTaskbars(AccentState state, uint color)
    {
        IntPtr main = Native.FindWindow("Shell_TrayWnd", null);
        if (main != IntPtr.Zero) Apply(main, state, color);

        Native.EnumWindows((hwnd, _) =>
        {
            var name = new StringBuilder(64);
            _ = Native.GetClassName(hwnd, name, name.Capacity);
            if (name.ToString() == "Shell_SecondaryTrayWnd") Apply(hwnd, state, color);
            return true;
        }, IntPtr.Zero);
    }


    private static void Apply(IntPtr hwnd, AccentState state, uint color)
    {
        var policy = new AccentPolicy {AccentState = state, AccentFlags = 2, GradientColor = color};
        IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<AccentPolicy>());

        try
        {
            Marshal.StructureToPtr(policy, ptr, false);
            var data =  new WindowCompositionAttributeData
            {
                Attribute =  WindowCompositionAttribute.WCA_ACCENT_POLICY,
                Data = ptr,
                SizeOfData = Marshal.SizeOf<AccentPolicy>(),
            };
            _ = Native.SetWindowCompositionAttribute(hwnd, ref data);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
    }
}