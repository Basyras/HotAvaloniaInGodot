using Avalonia.Controls;
using System;
using System.Windows.Input;

namespace HotAvaloniaTests;

public partial class MainContent : UserControl
{
    public MainContent()
    {
        ClickCommand = new RelayCommand(() =>
        {
            ClickButton.Content = $"Clicked at {DateTime.Now}";
        });

        this.DataContext = this;
        InitializeComponent();
    }

    public ICommand ClickCommand { get; }
}