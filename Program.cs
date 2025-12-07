using Avalonia;
using AvaloniaApplication;
using HotAvalonia;
using JLeb.Estragonia;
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
            //Godot will not use this as entry point
            //Look at RootNode.cs

            AppBuilder
                .Configure<App>()
                .UsePlatformDetect()
                .UseHotReload()
                .LogToTrace()
                .StartWithClassicDesktopLifetime(args);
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
