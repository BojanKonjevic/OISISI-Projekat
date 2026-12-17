using System.Windows;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient;

public partial class MainWindow : Window
{

    public MainWindow()
    {
        InitializeComponent();

        ApplyLanguage("sr");

    }
    private void ApplyLanguage(string language)
    {
        Strings.SetLanguage(language);
    }
}
