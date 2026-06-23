using System.Xml.Linq;

namespace MediaLibrary.Models;

public class AudioBook : Book
{
    public string Narrator { get; set; } = string.Empty;

    public double DurationHours { get; set; }

    public AudioBook() : base() { }

    public AudioBook(string title, int year, string author, int pages, string narrator, double durationHours)
        : base(title, year, author, pages)
    {
        Narrator = narrator;
        DurationHours = durationHours;
    }

    public override string Discriminator => "AudioBook";

    public override void SerializeSpecificData(XElement parentElement)
    {
        base.SerializeSpecificData(parentElement);
        parentElement.Add(new XElement("Narrator", Narrator));
        parentElement.Add(new XElement("DurationHours", DurationHours));
    }

    public override void DeserializeSpecificData(XElement element)
    {
        base.DeserializeSpecificData(element);
        Narrator = element.Element("Narrator")?.Value ?? string.Empty;
        DurationHours = (double?)element.Element("DurationHours") ?? 0.0;
    }

    public override string ToString()
        => $"AudioBook: \"{Title}\" by {Author}, narrated by {Narrator} ({DurationHours} hrs)";
}