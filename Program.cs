namespace TranslucentTaskbar;

internal static class Program
{
    private static void Main()
    {
        var applier = new TaskbarApplier();
        Console.WriteLine("[B] blur  [A] acrylic  [T] transparent  [D] restore  [Q] quit");

        while (true)
        {
            switch (Console.ReadKey(intercept: true).Key)
            {
                case ConsoleKey.B:
                    applier.Current = new Mode(AccentState.ACCENT_ENABLE_BLURBEHIND, 0x66000000);
                    Console.WriteLine("blur");
                    break;
                case ConsoleKey.A:
                    applier.Current = new Mode(AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND, 0xAA202020);
                    Console.WriteLine("acrylic");
                    break;
                case ConsoleKey.T:
                    applier.Current = new Mode(AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT, 0x00000000);
                    Console.WriteLine("transparent");
                    break;
                case ConsoleKey.D:
                    applier.Current = null;
                    Console.WriteLine("restored");
                    break;
                case ConsoleKey.Q:
                    applier.Current = null;
                    return;
            }
        }
    }
}
