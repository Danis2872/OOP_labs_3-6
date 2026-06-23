using System.Xml.Linq;

namespace MediaLibrary.Models;

public class Movie : MediaItem
{
    public string Director { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public Movie() : base() { }

    public Movie(string title, int year, string director, int durationMinutes)
        : base(title, year)
    {
        Director = director;
        DurationMinutes = durationMinutes;
    }

    public override string Discriminator => "Movie";

    public override void SerializeSpecificData(XElement parentElement)
    {
        parentElement.Add(new XElement("Director", Director));
        parentElement.Add(new XElement("DurationMinutes", DurationMinutes));
    }

    public override void DeserializeSpecificData(XElement element)
    {
        Director = element.Element("Director")?.Value ?? string.Empty;
        DurationMinutes = (int?)element.Element("DurationMinutes") ?? 0;
    }

    public override string ToString()
        => $"Movie: \"{Title}\" directed by {Director} ({Year}), {DurationMinutes} min";
}