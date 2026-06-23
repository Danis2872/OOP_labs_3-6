using System.Xml.Linq;
using MediaLibrary.Models;

namespace MediaLibrary.Services;

public static class MediaSerializer
{
    public static ProcessingManager? ProcessingManager { get; set; }

    public static string SerializeToString(List<MediaItem> items)
    {
        var rootElement = new XElement("MediaLibrary");

        foreach (var item in items)
        {
            var itemElement = new XElement("MediaItem");
            itemElement.SetAttributeValue("Type", item.Discriminator);
            itemElement.Add(new XElement("Title", item.Title));
            itemElement.Add(new XElement("Year", item.Year));
            item.SerializeSpecificData(itemElement);
            rootElement.Add(itemElement);
        }

        var document = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), rootElement);
        return document.ToString();
    }

    public static void SerializeToFile(string filePath, List<MediaItem> items)
    {
        string content = SerializeToString(items);

        if (ProcessingManager != null)
            content = ProcessingManager.ExecuteBeforeSave(content);

        File.WriteAllText(filePath, content);
    }

    public static List<MediaItem> DeserializeFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<MediaItem>();

        string content = File.ReadAllText(filePath);

        if (ProcessingManager != null)
            content = ProcessingManager.ExecuteAfterLoad(content);

        var items = new List<MediaItem>();

        try
        {
            XDocument document = XDocument.Parse(content);
            XElement? root = document.Root;
            if (root == null) return items;

            foreach (XElement itemElement in root.Elements("MediaItem"))
            {
                string? discriminator = itemElement.Attribute("Type")?.Value;
                if (string.IsNullOrEmpty(discriminator)) continue;

                try
                {
                    MediaItem item = MediaItem.CreateFromDiscriminator(discriminator);
                    item.Title = itemElement.Element("Title")?.Value ?? string.Empty;
                    item.Year = (int?)itemElement.Element("Year") ?? 0;
                    item.DeserializeSpecificData(itemElement);
                    items.Add(item);
                }
                catch { }
            }
        }
        catch { }

        return items;
    }
}