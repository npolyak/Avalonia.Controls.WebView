using System.IO;
using Avalonia.Controls;

namespace TestNavigateToString;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        GeneratePlotFromFileStringButton.Click += GeneratePlotFromFileStringButton_Click;
    }

    private void GeneratePlotFromFileStringButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using StreamReader reader = new StreamReader("Plot.html");
        string htmlContent = reader.ReadToEnd();
        TheWebView.NavigateToString(htmlContent);
    }
}
