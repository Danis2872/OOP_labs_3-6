using System.Xml.Linq;

namespace MediaLibrary.Models;

public abstract class MediaItem
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }

    protected MediaItem() { }
    protected MediaItem(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public abstract string Discriminator { get; }
    public abstract void SerializeSpecificData(XElement parentElement);
    public abstract void DeserializeSpecificData(XElement element);
    public abstract override string ToString();

    private static readonly Dictionary<string, Type> TypeRegistry = new();

    public static void RegisterType(string discriminator, Type type)
    {
        TypeRegistry[discriminator] = type;
    }

    public static MediaItem CreateFromDiscriminator(string discriminator)
    {
        if (TypeRegistry.TryGetValue(discriminator, out Type? type))
        {
            return (MediaItem)Activator.CreateInstance(type)!;
        }
        throw new InvalidOperationException($"Unknown type: '{discriminator}'");
    }
}