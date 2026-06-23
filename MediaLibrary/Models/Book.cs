using System.Xml.Linq;

namespace MediaLibrary.Models;

public class Book : MediaItem
{
    public string Author { get; set; } = string.Empty;

    public int Pages { get; set; }

    public Book() : base() { }

    public Book(string title, int year, string author, int pages)
        : base(title, year)
    {
        Author = author;
        Pages = pages;
    }

    public override string Discriminator => "Book";

    public override void SerializeSpecificData(XElement parentElement)
    {
        parentElement.Add(new XElement("Author", Author));
        parentElement.Add(new XElement("Pages", Pages));
    }
    
    public override void DeserializeSpecificData(XElement element)
    {
        Author = element.Element("Author")?.Value ?? string.Empty;
        Pages = (int?)element.Element("Pages") ?? 0;
    }

    public override string ToString()
        => $"Book: \"{Title}\" by {Author} ({Year}), {Pages} pages";
}