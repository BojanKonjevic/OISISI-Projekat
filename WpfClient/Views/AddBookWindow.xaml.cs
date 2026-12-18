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

        string isbn = inputIsbn.Text.Trim();
        confirm.IsEnabled = Regex.IsMatch(isbn, @"^[0-9]+(-[0-9]+)*[Xx]?$")
            && !_books.Any(b => b.Id != Book.Id && b.Isbn.Replace("-", "").Equals(isbn.Replace("-", ""), StringComparison.OrdinalIgnoreCase))
            && !string.IsNullOrWhiteSpace(inputTitle.Text) && !inputTitle.Text.Contains('|')
            && !string.IsNullOrWhiteSpace(inputGenre.Text) && !inputGenre.Text.Contains('|')
            && int.TryParse(inputYear.Text, out int year) && year > 0 && year <= DateTime.Today.Year
            && int.TryParse(inputPages.Text, out int pages) && pages > 0
            && decimal.TryParse(inputPrice.Text.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal price) && price > 0
            && inputPublisher.SelectedItem is Publisher;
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
