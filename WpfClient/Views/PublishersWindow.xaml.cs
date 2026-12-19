using System.Windows;
using Core.Models;
using Strings = WpfClient.Localization.Localization;

namespace WpfClient.Views;

public partial class PublishersWindow : Window
{
    public PublishersWindow(List<Publisher> publishers, List<Author> authors)
    {
        InitializeComponent();
        code.Header = Strings.T("PublisherCode");
        name.Header = Strings.T("PublisherName");
        head.Header = Strings.T("PublisherManager");
        empty.Visibility = publishers.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        var names = authors.ToDictionary(a => a.Id, a => $"{a.FirstName} {a.LastName}");
        publishersGrid.ItemsSource = publishers.Select(p => new
        {
            p.Code,
            p.Name,
            Head = p.HeadAuthorId is int id && names.TryGetValue(id, out string? fullName)
                ? fullName : Strings.T("NoManager")
        }).ToList();
    }
}
