using System.Xml.Linq;
using MediaLibrary.Models;
using MediaLibrary.PluginContracts;

namespace Plugin.Newspaper;

public class Newspaper : MediaItem
{
    public string Publisher { get; set; } = string.Empty;
    public int IssueNumber { get; set; }
    public string Language { get; set; } = string.Empty;

    public Newspaper() : base() { }

    public Newspaper(string title, int year, string publisher, int issueNumber, string language)
        : base(title, year)
    {
        Publisher = publisher;
        IssueNumber = issueNumber;
        Language = language;
    }

    public override string Discriminator => "Newspaper";

    public override void SerializeSpecificData(XElement parentElement)
    {
        parentElement.Add(new XElement("Publisher", Publisher));
        parentElement.Add(new XElement("IssueNumber", IssueNumber));
        parentElement.Add(new XElement("Language", Language));
    }

    public override void DeserializeSpecificData(XElement element)
    {
        Publisher = element.Element("Publisher")?.Value ?? string.Empty;
        IssueNumber = (int?)element.Element("IssueNumber") ?? 0;
        Language = element.Element("Language")?.Value ?? string.Empty;
    }

    public override string ToString()
        => $"Newspaper: \"{Title}\" ({Language}), Issue #{IssueNumber}, {Year}";
}

public class NewspaperPlugin : IMediaPlugin
{
    public string TypeName => "Newspaper";
    public string DisplayName => "Newspaper";

    public MediaItem CreateItem()
    {
        try
        {
            Console.Write("  Title: ");
            string t = Console.ReadLine() ?? "Untitled";

            Console.Write("  Year: ");
            int y = ReadInt();

            Console.Write("  Publisher: ");
            string p = Console.ReadLine() ?? "Unknown";

            Console.Write("  Issue number: ");
            int i = ReadInt();

            Console.Write("  Language: ");
            string l = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(l))
                l = "EN";

            return new Newspaper(t, y, p, i, l);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n  Error creating Newspaper: {ex.Message}");
            Console.WriteLine("  Returning default Newspaper.");
            return new Newspaper("Untitled", 2024, "Unknown", 1, "EN");
        }
    }

    private int ReadInt()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int result))
                return result;
            Console.Write("  Enter a valid number: ");
        }
    }
}