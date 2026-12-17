using System;
using System.IO;
using Avalonia.Controls;

namespace TestNavigateToString;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        GeneratePlotFromFileStringButton.Click += GeneratePlotFromFileStringButton_Click;

        GeneratePlotFromFileLocationButton.Click += GeneratePlotFromFileLocationButton_Click;
    }

    private void GeneratePlotFromFileStringButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using StreamReader reader = new StreamReader("Plot.html");
        string htmlContent = reader.ReadToEnd();
        TheWebView.NavigateToString(htmlContent);
    }


    private void GeneratePlotFromFileLocationButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Plot.html");

        TheWebView.Navigate(new Uri(filePath));
    }

}
