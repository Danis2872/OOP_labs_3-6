using System.Xml.Linq;

namespace MediaLibrary.Models;

public class Podcast : MediaItem
{
    public string Host { get; set; } = string.Empty;

    public int EpisodeNumber { get; set; }

    public Podcast() : base() { }
    
    public Podcast(string title, int year, string host, int episodeNumber)
        : base(title, year)
    {
        Host = host;
        EpisodeNumber = episodeNumber;
    }

    /// <inheritdoc/>
    public override string Discriminator => "Podcast";

    public override void SerializeSpecificData(XElement parentElement)
    {
        parentElement.Add(new XElement("Host", Host));
        parentElement.Add(new XElement("EpisodeNumber", EpisodeNumber));
    }

    public override void DeserializeSpecificData(XElement element)
    {
        Host = element.Element("Host")?.Value ?? string.Empty;
        EpisodeNumber = (int?)element.Element("EpisodeNumber") ?? 0;
    }

    public override string ToString()
        => $"Podcast: \"{Title}\" with {Host}, Ep. #{EpisodeNumber} ({Year})";
}