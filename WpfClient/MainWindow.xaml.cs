using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _clockTimer = new();
    private string _activeTabKey = "TabVisitors";

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        ApplyLanguage("sr");

        _clockTimer.Interval = TimeSpan.FromSeconds(1);
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
    }
    private void ApplyLanguage(string language)
    {
        Strings.SetLanguage(language);
        UpdateStatusTabText();
        UpdateClock();
    }

    private void UpdateStatusTabText()
    {
        txtStatusTab.Text = string.Format(Strings.T("StatusTab"), Strings.T(_activeTabKey));
    }

    private void UpdateClock()
    {
        DateTime now = DateTime.Now;
        if (Strings.Current == "en")
        {
            txtStatusDate.Text = now.ToString("yyyy-MM-dd");
        }
        else
        {
            txtStatusDate.Text = now.ToString("dd.MM.yyyy");
        }

        txtStatusTime.Text = now.ToString("HH:mm:ss");
    }

    private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (tabControl.SelectedItem == tabVisitors)
        {
            _activeTabKey = "TabVisitors";
        }
        else if (tabControl.SelectedItem == tabAuthors)
        {
            _activeTabKey = "TabAuthors";
        }
        else if (tabControl.SelectedItem == tabBooks)
        {
            _activeTabKey = "TabBooks";
        }

        UpdateStatusTabText();
    }
}
