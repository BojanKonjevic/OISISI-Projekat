using System.Windows;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient;

public partial class MainWindow : Window
{

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        ApplyLanguage("sr");

    }
    private void ApplyLanguage(string language)
    {
        Strings.SetLanguage(language);
    }
}
