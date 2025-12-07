using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using JLeb.Estragonia;

namespace HotAvaloniaTests
{
    public class GodotSingleViewApplicationLifetime : ISingleViewApplicationLifetime
    {
        private readonly AvaloniaControl _avaloniaControl;

        public GodotSingleViewApplicationLifetime(AvaloniaControl avaloniaControl)
        {
            _avaloniaControl = avaloniaControl;
        }

        public Control? MainView
        {
            get;
            set
            {
                _avaloniaControl.Control = value;
                field = value;
            }
        }
    }
}
