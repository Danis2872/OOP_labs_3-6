using System.Xml.Linq;

namespace MediaLibrary.Models;

public class MusicAlbum : MediaItem
{
    public string Artist { get; set; } = string.Empty;

    public int TrackCount { get; set; }
    
    public MusicAlbum() : base() { }

    public MusicAlbum(string title, int year, string artist, int trackCount)
        : base(title, year)
    {
        Artist = artist;
        TrackCount = trackCount;
    }

    public override string Discriminator => "MusicAlbum";

    public override void SerializeSpecificData(XElement parentElement)
    {
        parentElement.Add(new XElement("Artist", Artist));
        parentElement.Add(new XElement("TrackCount", TrackCount));
    }

    public override void DeserializeSpecificData(XElement element)
    {
        Artist = element.Element("Artist")?.Value ?? string.Empty;
        TrackCount = (int?)element.Element("TrackCount") ?? 0;
    }

    public override string ToString()
        => $"Album: \"{Title}\" by {Artist} ({Year}), {TrackCount} tracks";
}