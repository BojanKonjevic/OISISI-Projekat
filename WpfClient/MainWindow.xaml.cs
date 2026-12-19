using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Core.DAO;
using Core.Models;
using Core.Services;
using WpfClient.DTOs;
using WpfClient.Views;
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
        txtSearch.Clear();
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

        dgAuthors.ItemsSource = _authorDao.GetAll().ToList();
        dgBooks.ItemsSource = _bookDao.GetAll().ToList();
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
        if (e.Source != tabControl) return;
        txtSearch.Clear();
        foreach (TabItem previous in e.RemovedItems)
        {
            if (previous.Content is DataGrid grid && grid.ItemsSource != null)
                grid.Items.Filter = null;
        }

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

    private void BtnAdd_Click(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAuthors)
        {
            var dialog = new AddAuthorWindow(_authorDao.GetAll()) { Owner = this };
            if (dialog.ShowDialog() != true) return;

            dialog.Author.AddressId = _addressDao.Add(dialog.Address).Id;
            _authorDao.Add(dialog.Author);
            RefreshGrids();
            dgAuthors.SelectedItem = dialog.Author;
            dgAuthors.ScrollIntoView(dialog.Author);
        }
        else if (tabControl.SelectedItem == tabBooks)
        {
            var dialog = new AddBookWindow(_bookDao.GetAll(), _publisherDao.GetAll()) { Owner = this };
            if (dialog.ShowDialog() != true) return;

            _bookDao.Add(dialog.Book);
            _referenceSync.SyncAll();
            RefreshGrids();
            dgBooks.SelectedItem = dialog.Book;
            dgBooks.ScrollIntoView(dialog.Book);
        }
        else
        {
            var dialog = new AddVisitorWindow(_visitorDao.GetAll()) { Owner = this };
            if (dialog.ShowDialog() != true) return;

            dialog.Visitor.AddressId = _addressDao.Add(dialog.Address).Id;
            _visitorDao.Add(dialog.Visitor);
            RefreshGrids();
        }
    }

    private void BtnEdit_Click(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAuthors && dgAuthors.SelectedItem is Author author)
        {
            Address? address = _addressDao.GetAll().Find(a => a.Id == author.AddressId);
            var dialog = new AddAuthorWindow(_authorDao.GetAll(), author, address, _bookDao.GetAll()) { Owner = this };
            if (dialog.ShowDialog() != true) return;

            author.AddressId = SaveAddress(address, dialog.Address);
            _authorDao.Update(author);
        }
        else if (tabControl.SelectedItem == tabBooks && dgBooks.SelectedItem is Book book)
        {
            var dialog = new AddBookWindow(_bookDao.GetAll(), _publisherDao.GetAll(), book, _authorDao.GetAll()) { Owner = this };
            if (dialog.ShowDialog() != true) return;

            _bookDao.Update(book);
            _referenceSync.SyncAll();
        }
        else if (tabControl.SelectedItem == tabVisitors && dgVisitors.SelectedItem is VisitorRow row)
        {
            var visitors = _visitorDao.GetAll();
            Visitor visitor = visitors.First(v => v.Id == row.VisitorId);
            Address? address = _addressDao.GetAll().Find(a => a.Id == visitor.AddressId);
            var dialog = new AddVisitorWindow(visitors, visitor, address, _bookDao.GetAll()) { Owner = this };
            if (dialog.ShowDialog() != true) return;

            visitor.AddressId = SaveAddress(address, dialog.Address);
            _visitorDao.Update(visitor);
            RefreshGrids();
            dgVisitors.SelectedItem = dgVisitors.Items.Cast<VisitorRow>().First(v => v.VisitorId == visitor.Id);
            return;
        }
        else
        {
            MessageBox.Show(this, Strings.T("SelectRow"), Strings.T("MenuEditItem"));
            return;
        }

        dgAuthors.Items.Refresh();
        dgBooks.Items.Refresh();
    }

    private int SaveAddress(Address? original, Address edited)
    {
        if (original == null)
            return _addressDao.Add(edited).Id;

        if (original.Street == edited.Street && original.Number == edited.Number
            && original.City == edited.City && original.Country == edited.Country)
            return original.Id;

        int users = _visitorDao.GetAll().Count(v => v.AddressId == original.Id)
            + _authorDao.GetAll().Count(a => a.AddressId == original.Id);
        if (users > 1)
            return _addressDao.Add(edited).Id;

        edited.Id = original.Id;
        _addressDao.Update(edited);
        return edited.Id;
    }

    private void BtnDelete_Click(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        string title = Strings.T("MenuDeleteItem");
        if (tabControl.SelectedItem == tabAuthors && dgAuthors.SelectedItem is Author author)
        {
            Book? bookByAuthor = _bookDao.GetAll().Find(b => b.AuthorIds.Contains(author.Id)
                && b.AuthorIds.Distinct().Count() == 1);
            if (bookByAuthor != null)
            {
                MessageBox.Show(this, string.Format(Strings.T("OnlyAuthor"), bookByAuthor.Title), title);
                return;
            }

            Publisher? publisher = _publisherDao.GetAll().Find(p => p.HeadAuthorId == author.Id);
            if (publisher != null)
            {
                MessageBox.Show(this, string.Format(Strings.T("PublisherHead"), publisher.Name), title);
                return;
            }

            if (!ConfirmDelete("DeleteAuthor", $"{author.FirstName} {author.LastName}")) return;
            _authorDao.Remove(author.Id);
        }
        else if (tabControl.SelectedItem == tabBooks && dgBooks.SelectedItem is Book book)
        {
            if (_purchaseDao.GetAll().Any(p => p.BookId == book.Id))
            {
                MessageBox.Show(this, Strings.T("PurchasedBook"), title);
                return;
            }

            if (!ConfirmDelete("DeleteBook", book.Title)) return;
            _bookDao.Remove(book.Id);
        }
        else if (tabControl.SelectedItem == tabVisitors && dgVisitors.SelectedItem is VisitorRow visitor)
        {
            if (_purchaseDao.GetAll().Any(p => p.VisitorId == visitor.VisitorId))
            {
                MessageBox.Show(this, Strings.T("VisitorWithPurchases"), title);
                return;
            }

            if (!ConfirmDelete("DeleteVisitor", $"{visitor.FirstName} {visitor.LastName}")) return;
            _visitorDao.Remove(visitor.VisitorId);
        }
        else
        {
            MessageBox.Show(this, Strings.T("SelectRow"), title);
            return;
        }

        _referenceSync.SyncAll();
        RefreshGrids();
    }

    private bool ConfirmDelete(string key, string name)
    {
        return MessageBox.Show(this, string.Format(Strings.T(key), name), Strings.T("MenuDeleteItem"),
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
    }

    private void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        if (tabControl.SelectedContent is not DataGrid grid) return;

        string query = txtSearch.Text.Trim();
        grid.Items.Filter = query.Length == 0 ? null : item =>
        {
            string text = item switch
            {
                VisitorRow v => $"{v.MembershipCardNumber} {v.FirstName} {v.LastName} {v.AddressText} {v.StatusText}",
                Author a => $"{a.FirstName} {a.LastName} {a.IdCardNumber} {a.DateOfBirth:dd.MM.yyyy} {a.Email}",
                Book b => $"{b.Isbn} {b.Title} {b.Price} {b.Price:N2} {b.PublicationYear} {b.Genre}",
                _ => string.Empty
            };
            return text.Contains(query, StringComparison.CurrentCultureIgnoreCase);
        };
    }

    private void MenuSave_Click(object sender, RoutedEventArgs e)
    {
        _referenceSync.SyncAll();
        RefreshGrids();
        MessageBox.Show(this, Strings.T("SavedMessage"), Strings.T("AppTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void MenuOpenVisitors_Click(object sender, RoutedEventArgs e) => tabControl.SelectedItem = tabVisitors;

    private void MenuOpenAuthors_Click(object sender, RoutedEventArgs e) => tabControl.SelectedItem = tabAuthors;

    private void MenuOpenBooks_Click(object sender, RoutedEventArgs e) => tabControl.SelectedItem = tabBooks;

    private void MenuOpenPublishers_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new PublishersWindow(_publisherDao.GetAll(), _authorDao.GetAll()) { Owner = this };
        dialog.ShowDialog();
    }

    private void MenuClose_Click(object sender, RoutedEventArgs e) => Close();

    private void MenuAbout_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, Strings.T("AboutMessage"), Strings.T("AppTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void MenuLangSr_Click(object sender, RoutedEventArgs e) => ApplyLanguage("sr");

    private void MenuLangEn_Click(object sender, RoutedEventArgs e) => ApplyLanguage("en");
}
