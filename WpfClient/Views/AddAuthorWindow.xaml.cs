using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using Core.Models;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient.Views;

public partial class AddAuthorWindow : Window
{
    private readonly List<Author> _authors;
    public Author Author { get; } = new();
    public Address Address { get; } = new();

    public AddAuthorWindow(List<Author> authors)
    {
        _authors = authors;
        InitializeComponent();
        inputDateOfBirth.DisplayDateEnd = DateTime.Today;
    }

    public AddAuthorWindow(List<Author> authors, Author author, Address? address, List<Book> books)
        : this(authors)
    {
        Author = author;
        Title = Strings.T("EditAuthor");
        inputFirstName.Text = author.FirstName;
        inputLastName.Text = author.LastName;
        inputDateOfBirth.SelectedDate = author.DateOfBirth.ToDateTime(TimeOnly.MinValue);
        inputStreet.Text = address?.Street ?? "";
        inputNumber.Text = address?.Number ?? "";
        inputCity.Text = address?.City ?? "";
        inputCountry.Text = address?.Country ?? "";
        inputPhone.Text = author.Phone;
        inputEmail.Text = author.Email;
        inputIdCard.Text = author.IdCardNumber;
        inputExperience.Text = author.YearsOfExperience.ToString();
        related.ItemsSource = books.Where(b => author.BookIds.Contains(b.Id)).Select(b => b.Title);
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
        var fields = new[] { inputFirstName, inputLastName, inputStreet, inputNumber,
            inputCity, inputCountry, inputPhone, inputEmail, inputIdCard, inputExperience };
        if (fields.Any(field => string.IsNullOrWhiteSpace(field.Text) || field.Text.Contains('|')))
            return Strings.T("RequiredFields");

        if (inputDateOfBirth.SelectedDate is not DateTime birth || birth > DateTime.Today)
            return Strings.T("InvalidBirth");

        if (!Regex.IsMatch(inputPhone.Text.Trim(), @"^\+?[0-9][0-9 /()-]*[0-9]$"))
            return Strings.T("InvalidPhone");

        string email = inputEmail.Text.Trim();
        if (!MailAddress.TryCreate(email, out var mail) || mail.Address != email || !mail.Host.Contains('.'))
            return Strings.T("InvalidEmail");

        string card = inputIdCard.Text.Trim();
        if (_authors.Any(a => a.Id != Author.Id && a.IdCardNumber.Equals(card, StringComparison.OrdinalIgnoreCase)))
            return Strings.T("DuplicateId");

        int maxYears = DateTime.Today.Year - birth.Year;
        if (!int.TryParse(inputExperience.Text, out int years) || years < 0 || years > maxYears)
            return string.Format(Strings.T("InvalidExperience"), maxYears);

        return null;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Address.Street = inputStreet.Text.Trim();
        Address.Number = inputNumber.Text.Trim();
        Address.City = inputCity.Text.Trim();
        Address.Country = inputCountry.Text.Trim();
        Author.FirstName = inputFirstName.Text.Trim();
        Author.LastName = inputLastName.Text.Trim();
        Author.DateOfBirth = DateOnly.FromDateTime(inputDateOfBirth.SelectedDate!.Value);
        Author.Phone = inputPhone.Text.Trim();
        Author.Email = inputEmail.Text.Trim();
        Author.IdCardNumber = inputIdCard.Text.Trim();
        Author.YearsOfExperience = int.Parse(inputExperience.Text);
        DialogResult = true;
    }
}
