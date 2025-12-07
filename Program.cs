using Avalonia;
using Avalonia.Controls;
using HotAvaloniaTests;
using System;

namespace ConsoleApp
{
    internal class Program
    {
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            //This is entry point is only used when running outside Godot (Not Godot.exe launch profile)

            //Godot will not use this as entry point
            //Look at RootNode.cs/_Ready if you want entry point when running via godot
            AppBuilder
                .Configure<App>()
                .UseWin32()
                .UseSkia()
                .LogToTrace()
                .StartWithClassicDesktopLifetime([], ShutdownMode.OnMainWindowClose);
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder
                .Configure<App>()
                .UseSkia()
                .LogToTrace();
        }
    }
}
