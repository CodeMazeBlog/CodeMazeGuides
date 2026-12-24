using System.Windows;

namespace RunCodeInNewThreadApplication;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private int _checkButtonClicksCount;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void RunOnMainThreadButton_Click(object sender, RoutedEventArgs e)
    {
        SingleThreadResultTextBlock.Text = "Started working...";
        var result = new PdfValidator().ValidateFile(); //takes several seconds to process
        SingleThreadResultTextBlock.Text = $"Validation result: {result.ResultCode}";
    }

    private async void RunOnSeparateThreadButton_Click(object sender, RoutedEventArgs e)
    {
        MultiThreadResultTextBlock.Text = "Started working...";
        var result = await Task.Run(() => new PdfValidator().ValidateFile());
        MultiThreadResultTextBlock.Text = $"Validation result: {result.ResultCode}";
    }

    private void CheckUIResponsiveButton_Click(object sender, RoutedEventArgs e)
    {
        _checkButtonClicksCount++;
        UiCheckResultTextBlock.Text = $"You've checked {_checkButtonClicksCount} times already";
    }
}
