using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using Core.Models;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient.Views;

public partial class AddVisitorWindow : Window
{
    private readonly List<Visitor> _visitors;
    public Visitor Visitor { get; } = new();
    public Address Address { get; } = new();

    public AddVisitorWindow(List<Visitor> visitors)
    {
        _visitors = visitors;
        InitializeComponent();
        inputDateOfBirth.DisplayDateEnd = DateTime.Today;
    }

    public AddVisitorWindow(List<Visitor> visitors, Visitor visitor, Address? address, List<Book> books)
        : this(visitors)
    {
        Visitor = visitor;
        Title = Strings.T("EditVisitor");
        inputFirstName.Text = visitor.FirstName;
        inputLastName.Text = visitor.LastName;
        inputDateOfBirth.SelectedDate = visitor.DateOfBirth.ToDateTime(TimeOnly.MinValue);
        inputStreet.Text = address?.Street ?? "";
        inputNumber.Text = address?.Number ?? "";
        inputCity.Text = address?.City ?? "";
        inputCountry.Text = address?.Country ?? "";
        inputPhone.Text = visitor.Phone;
        inputEmail.Text = visitor.Email;
        inputMemberCard.Text = visitor.MembershipCardNumber;
        inputMembershipYear.Text = visitor.MembershipYear.ToString();
        inputStatus.SelectedIndex = visitor.Status == MembershipStatus.Vip ? 1 : 0;

        purchased.ItemsSource = books.Where(b => b.BuyerVisitorIds.Contains(visitor.Id));
        wishlist.ItemsSource = books.Where(b => visitor.WishlistBookIds.Contains(b.Id));
        layout.Children.Remove(form);
        information.Content = form;
        editTabs.Visibility = Visibility.Visible;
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
            inputCity, inputCountry, inputMemberCard, inputPhone, inputEmail, inputMembershipYear };
        if (fields.Any(field => string.IsNullOrWhiteSpace(field.Text) || field.Text.Contains('|')))
            return Strings.T("RequiredFields");

        if (inputDateOfBirth.SelectedDate is not DateTime birth || birth > DateTime.Today)
            return Strings.T("InvalidBirth");

        if (!Regex.IsMatch(inputPhone.Text.Trim(), @"^\+?[0-9][0-9 /()-]*[0-9]$"))
            return Strings.T("InvalidPhone");

        string email = inputEmail.Text.Trim();
        if (!MailAddress.TryCreate(email, out var mail) || mail.Address != email || !mail.Host.Contains('.'))
            return Strings.T("InvalidEmail");

        string card = inputMemberCard.Text.Trim();
        if (_visitors.Any(v => v.Id != Visitor.Id && v.MembershipCardNumber.Equals(card, StringComparison.OrdinalIgnoreCase)))
            return Strings.T("DuplicateCard");

        if (!int.TryParse(inputMembershipYear.Text, out int year) || year < birth.Year || year > DateTime.Today.Year)
            return string.Format(Strings.T("InvalidYear"), birth.Year, DateTime.Today.Year);

        return null;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Address.Street = inputStreet.Text.Trim();
        Address.Number = inputNumber.Text.Trim();
        Address.City = inputCity.Text.Trim();
        Address.Country = inputCountry.Text.Trim();
        Visitor.FirstName = inputFirstName.Text.Trim();
        Visitor.LastName = inputLastName.Text.Trim();
        Visitor.DateOfBirth = DateOnly.FromDateTime(inputDateOfBirth.SelectedDate!.Value);
        Visitor.Phone = inputPhone.Text.Trim();
        Visitor.Email = inputEmail.Text.Trim();
        Visitor.MembershipCardNumber = inputMemberCard.Text.Trim();
        Visitor.MembershipYear = int.Parse(inputMembershipYear.Text);
        Visitor.Status = inputStatus.SelectedIndex == 1 ? MembershipStatus.Vip : MembershipStatus.Regular;
        DialogResult = true;
    }
}
