using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using Core.Models;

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

    private void Validate(object sender, RoutedEventArgs e)
    {
        if (confirm is null) return;

        string email = inputEmail.Text.Trim();
        string card = inputIdCard.Text.Trim();
        confirm.IsEnabled = new[] { inputFirstName, inputLastName, inputStreet, inputNumber,
                inputCity, inputCountry, inputIdCard, inputEmail }
            .All(field => !string.IsNullOrWhiteSpace(field.Text) && !field.Text.Contains('|'))
            && inputDateOfBirth.SelectedDate is DateTime birth && birth <= DateTime.Today
            && int.TryParse(inputExperience.Text, out int years) && years >= 0
            && years <= DateTime.Today.Year - birth.Year
            && Regex.IsMatch(inputPhone.Text.Trim(), @"^\+?[0-9][0-9 /()-]*[0-9]$")
            && MailAddress.TryCreate(email, out var mail) && mail.Address == email && mail.Host.Contains('.')
            && !_authors.Any(a => a.IdCardNumber.Equals(card, StringComparison.OrdinalIgnoreCase));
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
