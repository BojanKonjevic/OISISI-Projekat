namespace WpfClient.Localization;

public static class Localization
{
    public static string Current { get; private set; } = "sr";

    private static readonly Dictionary<string, string> Sr = new()
    {
        ["AppTitle"] = "Sajam knjiga",
        ["MenuFile"] = "File",
        ["MenuNew"] = "Novo",
        ["MenuSave"] = "Sačuvaj",
        ["MenuOpen"] = "Otvori",
        ["MenuClose"] = "Zatvori",
        ["MenuEdit"] = "Edit",
        ["MenuEditItem"] = "Izmeni",
        ["MenuDeleteItem"] = "Obriši",
        ["MenuHelp"] = "Help",
        ["MenuAbout"] = "O programu",
        ["MenuLanguage"] = "Jezik",
        ["BtnAdd"] = "Dodaj",
        ["BtnEdit"] = "Izmeni",
        ["BtnDelete"] = "Obriši",
        ["BtnSearch"] = "Pretraži",
        ["TabVisitors"] = "Posetioci",
        ["TabAuthors"] = "Autori",
        ["TabBooks"] = "Knjige",
        ["StatusTab"] = "Tab: {0}",
        ["ColMemberCard"] = "Broj članske karte",
        ["ColFirstName"] = "Ime",
        ["ColLastName"] = "Prezime",
        ["ColAddress"] = "Adresa",
        ["ColStatus"] = "Status",
        ["ColIdCard"] = "Broj lične karte",
        ["ColDateOfBirth"] = "Datum rođenja",
        ["ColEmail"] = "E-mejl",
        ["ColIsbn"] = "ISBN",
        ["ColTitle"] = "Naziv",
        ["ColPrice"] = "Cena",
        ["ColYear"] = "Godina izdanja",
        ["ColGenre"] = "Žanr",
        ["StatusRegular"] = "Redovan",
        ["StatusVip"] = "VIP",
        ["EntityVisitor"] = "Posetilac",
        ["EntityAuthor"] = "Autor",
        ["EntityBook"] = "Knjiga",
        ["EntityPublishers"] = "Izdavači",
        ["StubTitle"] = "Uskoro",
        ["StubMessage"] = "{0}: još nije implementirano.",
        ["SavedMessage"] = "Stanje je sinhronizovano i sačuvano.",
        ["AboutMessage"] = "Sajam knjiga 0.1\nPregled posetilaca, autora i knjiga na sajmu.\n\nBojan Konjević, student FTN-a, radio na posetiocima, kupovinama i izdavačima.\nLuna Sabani, studentkinja FTN-a, radila na adresama, autorima i knjigama.",
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["AppTitle"] = "Book Fair",
        ["MenuFile"] = "File",
        ["MenuNew"] = "New",
        ["MenuSave"] = "Save",
        ["MenuOpen"] = "Open",
        ["MenuClose"] = "Close",
        ["MenuEdit"] = "Edit",
        ["MenuEditItem"] = "Edit",
        ["MenuDeleteItem"] = "Delete",
        ["MenuHelp"] = "Help",
        ["MenuAbout"] = "About",
        ["MenuLanguage"] = "Language",
        ["BtnAdd"] = "Add",
        ["BtnEdit"] = "Edit",
        ["BtnDelete"] = "Delete",
        ["BtnSearch"] = "Search",
        ["TabVisitors"] = "Visitors",
        ["TabAuthors"] = "Authors",
        ["TabBooks"] = "Books",
        ["StatusTab"] = "Tab: {0}",
        ["ColMemberCard"] = "Membership card no.",
        ["ColFirstName"] = "First name",
        ["ColLastName"] = "Last name",
        ["ColAddress"] = "Address",
        ["ColStatus"] = "Status",
        ["ColIdCard"] = "Identity card no.",
        ["ColDateOfBirth"] = "Date of birth",
        ["ColEmail"] = "Email",
        ["ColIsbn"] = "ISBN",
        ["ColTitle"] = "Title",
        ["ColPrice"] = "Price",
        ["ColYear"] = "Publication year",
        ["ColGenre"] = "Genre",
        ["StatusRegular"] = "Regular",
        ["StatusVip"] = "VIP",
        ["EntityVisitor"] = "Visitor",
        ["EntityAuthor"] = "Author",
        ["EntityBook"] = "Book",
        ["EntityPublishers"] = "Publishers",
        ["StubTitle"] = "Coming soon",
        ["StubMessage"] = "{0}: not implemented yet.",
        ["SavedMessage"] = "State synced and saved.",
        ["AboutMessage"] = "Book Fair 0.1\nBrowse visitors, authors and books at the fair.\n\nBojan Konjević, FTN student, worked on visitors, purchases and publishers.\nLuna Sabani, FTN student, worked on addresses, authors and books.",
    };

    public static string T(string key) => (Current == "en" ? En : Sr).GetValueOrDefault(key, key);

    public static void SetLanguage(string language)
    {
        Current = language;
        foreach (var entry in language == "en" ? En : Sr)
        {
            System.Windows.Application.Current.Resources[entry.Key] = entry.Value;
        }
    }
}
