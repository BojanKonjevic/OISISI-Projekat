using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Core.DAO;
using Core.Models;
using Core.Services;
using WpfClient.DTOs;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient;

public partial class MainWindow : Window
{
    private readonly AddressDao _addressDao = new();
    private readonly AuthorDao _authorDao = new();
    private readonly BookDao _bookDao = new();
    private readonly PublisherDao _publisherDao = new();
    private readonly PurchaseDao _purchaseDao = new();
    private readonly VisitorDao _visitorDao = new();
    private readonly ReferenceSyncService _referenceSync;
    private readonly DispatcherTimer _clockTimer = new();
    private string _activeTabKey = "TabVisitors";

    public MainWindow()
    {
        InitializeComponent();

        _referenceSync = new ReferenceSyncService(_visitorDao, _purchaseDao, _publisherDao, _authorDao, _bookDao);
        _referenceSync.SyncAll();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        ApplyLanguage("sr");

        _clockTimer.Interval = TimeSpan.FromSeconds(1);
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
    }

    private void RefreshGrids()
    {
        dgVisitors.ItemsSource = _visitorDao.GetAll().Select(v => new VisitorRow
        {
            VisitorId = v.Id,
            MembershipCardNumber = v.MembershipCardNumber,
            FirstName = v.FirstName,
            LastName = v.LastName,
            AddressText = AddressText(v.AddressId),
            StatusText = v.Status == MembershipStatus.Vip
                ? Strings.T("StatusVip")
                : Strings.T("StatusRegular")
        }).ToList();

        dgAuthors.ItemsSource = _authorDao.GetAll();
        dgBooks.ItemsSource = _bookDao.GetAll();
    }

    private string AddressText(int addressId)
    {
        Address? address = _addressDao.GetAll().FirstOrDefault(a => a.Id == addressId);
        return address is null
            ? "N/A"
            : $"{address.Street} {address.Number}, {address.City}, {address.Country}";
    }

    private void ApplyLanguage(string language)
    {
        Strings.SetLanguage(language);
        visitorMemberCard.Header = Strings.T("ColMemberCard");
        visitorFirstName.Header = Strings.T("ColFirstName");
        visitorLastName.Header = Strings.T("ColLastName");
        visitorAddress.Header = Strings.T("ColAddress");
        visitorStatus.Header = Strings.T("ColStatus");
        authorFirstName.Header = Strings.T("ColFirstName");
        authorLastName.Header = Strings.T("ColLastName");
        authorIdCard.Header = Strings.T("ColIdCard");
        authorDateOfBirth.Header = Strings.T("ColDateOfBirth");
        authorEmail.Header = Strings.T("ColEmail");
        bookIsbn.Header = Strings.T("ColIsbn");
        bookTitle.Header = Strings.T("ColTitle");
        bookPrice.Header = Strings.T("ColPrice");
        bookYear.Header = Strings.T("ColYear");
        bookGenre.Header = Strings.T("ColGenre");
        RefreshGrids();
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
