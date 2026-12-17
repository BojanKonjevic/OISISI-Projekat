namespace WpfClient.DTOs;

public class VisitorRow
{
    public int VisitorId { get; set; }
    public string MembershipCardNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AddressText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
}
