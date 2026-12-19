using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using Core.Models;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient.Views;

public partial class AddBookWindow : Window
{
    private readonly List<Book> _books;
    public Book Book { get; } = new();

    public AddBookWindow(List<Book> books, List<Publisher> publishers)
    {
        _books = books;
        InitializeComponent();
        inputPublisher.ItemsSource = publishers;
        if (publishers.Count == 0) error.Text = Strings.T("NoPublishers");
    }

    public AddBookWindow(List<Book> books, List<Publisher> publishers, Book book, List<Author> authors)
        : this(books, publishers)
    {
        Book = book;
        Title = Strings.T("EditBook");
        inputIsbn.Text = book.Isbn;
        inputTitle.Text = book.Title;
        inputGenre.Text = book.Genre;
        inputYear.Text = book.PublicationYear.ToString();
        inputPrice.Text = book.Price.ToString(CultureInfo.InvariantCulture);
        inputPages.Text = book.PageCount.ToString();
        inputPublisher.SelectedItem = publishers.Find(p => p.Id == book.PublisherId);
        related.ItemsSource = authors.Where(a => book.AuthorIds.Contains(a.Id))
            .Select(a => $"{a.FirstName} {a.LastName}");
        editTabs.Visibility = Visibility.Visible;
        layout.Children.Remove(form);
        information.Content = form;
    }

    private void Validate(object sender, RoutedEventArgs e)
    {
        if (confirm is null) return;

        string? message = ValidationError();
        error.Text = message ?? string.Empty;
        confirm.IsEnabled = message is null;
    }

    private string? ValidationError()
    {
        if (inputPublisher.Items.Count == 0)
            return Strings.T("NoPublishers");

        var fields = new[] { inputIsbn, inputTitle, inputGenre, inputYear, inputPrice, inputPages };
        if (fields.Any(field => string.IsNullOrWhiteSpace(field.Text) || field.Text.Contains('|')))
            return Strings.T("RequiredFields");

        string isbn = inputIsbn.Text.Trim();
        if (!Regex.IsMatch(isbn, @"^[0-9]+(-[0-9]+)*[Xx]?$"))
            return Strings.T("InvalidIsbn");

        string digits = isbn.Replace("-", "");
        if (_books.Any(b => b.Id != Book.Id && b.Isbn.Replace("-", "").Equals(digits, StringComparison.OrdinalIgnoreCase)))
            return Strings.T("DuplicateIsbn");

        if (!int.TryParse(inputYear.Text, out int year) || year < 1 || year > DateTime.Today.Year)
            return string.Format(Strings.T("InvalidPublication"), DateTime.Today.Year);

        if (!decimal.TryParse(inputPrice.Text.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            return Strings.T("InvalidPrice");

        if (!int.TryParse(inputPages.Text, out int pages) || pages <= 0)
            return Strings.T("InvalidPages");

        if (inputPublisher.SelectedItem is not Publisher)
            return Strings.T("ChoosePublisher");

        return null;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Book.Isbn = inputIsbn.Text.Trim();
        Book.Title = inputTitle.Text.Trim();
        Book.Genre = inputGenre.Text.Trim();
        Book.PublicationYear = int.Parse(inputYear.Text);
        Book.PageCount = int.Parse(inputPages.Text);
        Book.Price = decimal.Parse(inputPrice.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
        Book.PublisherId = ((Publisher)inputPublisher.SelectedItem).Id;
        DialogResult = true;
    }
}
