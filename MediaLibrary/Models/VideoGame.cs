using System.Xml.Linq;

namespace MediaLibrary.Models;

public class VideoGame : MediaItem
{
    public string Platform { get; set; } = string.Empty;

    public string Publisher { get; set; } = string.Empty;

    public VideoGame() : base() { }

    public VideoGame(string title, int year, string platform, string publisher)
        : base(title, year)
    {
        Platform = platform;
        Publisher = publisher;
    }

    public override string Discriminator => "VideoGame";

    public override void SerializeSpecificData(XElement parentElement)
    {
        parentElement.Add(new XElement("Platform", Platform));
        parentElement.Add(new XElement("Publisher", Publisher));
    }

    public override void DeserializeSpecificData(XElement element)
    {
        Platform = element.Element("Platform")?.Value ?? string.Empty;
        Publisher = element.Element("Publisher")?.Value ?? string.Empty;
    }

    public override string ToString()
        => $"Game: \"{Title}\" for {Platform} ({Year}), published by {Publisher}";
}