using MediaLibrary.Models;
using MediaLibrary.Services;

namespace MediaLibrary.UI;

public class ConsoleUI
{
    private List<MediaItem> _library = new();
    private readonly PluginLoader _pluginLoader = new();
    private readonly ProcessingManager _processingManager;
    private const string DefaultFileName = "mediaLibrary.xml";
    private const string PluginsFolder = "Plugins";

    public ConsoleUI()
    {
        MediaItem.RegisterType("Book", typeof(Book));
        MediaItem.RegisterType("AudioBook", typeof(AudioBook));
        MediaItem.RegisterType("Movie", typeof(Movie));
        MediaItem.RegisterType("MusicAlbum", typeof(MusicAlbum));
        MediaItem.RegisterType("Podcast", typeof(Podcast));
        MediaItem.RegisterType("VideoGame", typeof(VideoGame));

        _pluginLoader.LoadFromFolder(PluginsFolder);

        _processingManager = new ProcessingManager(_pluginLoader);
        MediaSerializer.ProcessingManager = _processingManager;
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("   Media Library Manager v4.0       ");
            Console.WriteLine("   (Adapter + Strategy + Factory)   ");
            Console.WriteLine("====================================");
            Console.WriteLine($"  Media plugins: {_pluginLoader.MediaPlugins.Count}");
            Console.WriteLine($"  Processing plugins: {_pluginLoader.ProcessingPlugins.Count}");
            
            if (_processingManager.ActiveStrategy != null)
                Console.WriteLine($"  Strategy: {_processingManager.ActiveStrategy.Name}");
            else
                Console.WriteLine($"  Strategy: None");
            
            Console.WriteLine("====================================");
            Console.WriteLine();
            Console.WriteLine("  1. List all items");
            Console.WriteLine("  2. Add new item");
            Console.WriteLine("  3. Edit item");
            Console.WriteLine("  4. Delete item");
            Console.WriteLine("  5. Save to XML");
            Console.WriteLine("  6. Load from XML");
            Console.WriteLine("  7. Processing settings (Strategy)");
            Console.WriteLine("  0. Exit");
            Console.WriteLine();
            Console.Write("  Select: ");

            switch (Console.ReadLine())
            {
                case "1": ListItems(); break;
                case "2": AddItem(); break;
                case "3": EditItem(); break;
                case "4": DeleteItem(); break;
                case "5": SaveLibrary(); break;
                case "6": LoadLibrary(); break;
                case "7": ProcessingSettings(); break;
                case "0": exit = true; break;
                default: Pause("Invalid option."); break;
            }
        }
    }

    private void ListItems()
    {
        Console.Clear();
        Console.WriteLine("============= Library Contents =============");
        if (_library.Count == 0)
            Console.WriteLine("  The library is empty.");
        else
            for (int i = 0; i < _library.Count; i++)
                Console.WriteLine($"  [{i}] {_library[i]}");
        Pause();
    }

    private void AddItem()
    {
        Console.Clear();
        Console.WriteLine("=============== Add New Item ===============");
        Console.WriteLine();
        Console.WriteLine("  Built-in types:");
        Console.WriteLine("  1. Book");
        Console.WriteLine("  2. AudioBook");
        Console.WriteLine("  3. Movie");
        Console.WriteLine("  4. Music Album");
        Console.WriteLine("  5. Podcast");
        Console.WriteLine("  6. Video Game");

        if (_pluginLoader.MediaPlugins.Count > 0)
        {
            Console.WriteLine("\n  Plugin types:");
            for (int i = 0; i < _pluginLoader.MediaPlugins.Count; i++)
            {
                dynamic p = _pluginLoader.MediaPlugins[i];
                Console.WriteLine($"  {7 + i}. {p.DisplayName}");
            }
        }

        Console.Write("\n  Choose type: ");
        string? choice = Console.ReadLine();

        MediaItem? item = choice switch
        {
            "1" => CreateBook(),
            "2" => CreateAudioBook(),
            "3" => CreateMovie(),
            "4" => CreateMusicAlbum(),
            "5" => CreatePodcast(),
            "6" => CreateVideoGame(),
            _ => null
        };

        if (item == null && int.TryParse(choice, out int idx))
        {
            int pluginIdx = idx - 7;
            if (pluginIdx >= 0 && pluginIdx < _pluginLoader.MediaPlugins.Count)
            {
                dynamic plugin = _pluginLoader.MediaPlugins[pluginIdx];
                item = plugin.CreateItem();
            }
        }

        if (item != null) { _library.Add(item); Pause("Item added!"); }
        else Pause("Invalid choice.");
    }

    private Book CreateBook()
    {
        Console.Write("  Title: "); string t = Console.ReadLine() ?? "Untitled";
        Console.Write("  Year: "); int y = ReadInt();
        Console.Write("  Author: "); string a = Console.ReadLine() ?? "Unknown";
        Console.Write("  Pages: "); int p = ReadInt();
        return new Book(t, y, a, p);
    }

    private AudioBook CreateAudioBook()
    {
        Console.Write("  Title: "); string t = Console.ReadLine() ?? "Untitled";
        Console.Write("  Year: "); int y = ReadInt();
        Console.Write("  Author: "); string a = Console.ReadLine() ?? "Unknown";
        Console.Write("  Pages: "); int p = ReadInt();
        Console.Write("  Narrator: "); string n = Console.ReadLine() ?? "Unknown";
        Console.Write("  Duration (hours): "); double d = ReadDouble();
        return new AudioBook(t, y, a, p, n, d);
    }

    private Movie CreateMovie()
    {
        Console.Write("  Title: "); string t = Console.ReadLine() ?? "Untitled";
        Console.Write("  Year: "); int y = ReadInt();
        Console.Write("  Director: "); string d = Console.ReadLine() ?? "Unknown";
        Console.Write("  Duration (minutes): "); int dm = ReadInt();
        return new Movie(t, y, d, dm);
    }

    private MusicAlbum CreateMusicAlbum()
    {
        Console.Write("  Title: "); string t = Console.ReadLine() ?? "Untitled";
        Console.Write("  Year: "); int y = ReadInt();
        Console.Write("  Artist: "); string a = Console.ReadLine() ?? "Unknown";
        Console.Write("  Track count: "); int tc = ReadInt();
        return new MusicAlbum(t, y, a, tc);
    }

    private Podcast CreatePodcast()
    {
        Console.Write("  Title: "); string t = Console.ReadLine() ?? "Untitled";
        Console.Write("  Year: "); int y = ReadInt();
        Console.Write("  Host: "); string h = Console.ReadLine() ?? "Unknown";
        Console.Write("  Episode number: "); int en = ReadInt();
        return new Podcast(t, y, h, en);
    }

    private VideoGame CreateVideoGame()
    {
        Console.Write("  Title: "); string t = Console.ReadLine() ?? "Untitled";
        Console.Write("  Year: "); int y = ReadInt();
        Console.Write("  Platform: "); string p = Console.ReadLine() ?? "Unknown";
        Console.Write("  Publisher: "); string pub = Console.ReadLine() ?? "Unknown";
        return new VideoGame(t, y, p, pub);
    }

    private void EditItem()
    {
        Console.Clear();
        Console.WriteLine("=============== Edit Item ===============");

        if (_library.Count == 0) { Pause("Library is empty."); return; }

        for (int i = 0; i < _library.Count; i++)
            Console.WriteLine($"  [{i}] {_library[i]}");

        Console.Write("\n  Enter index: ");
        if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= _library.Count)
        { Pause("Invalid index."); return; }

        var item = _library[index];
        Console.WriteLine($"\n  Editing: {item}");
        Console.WriteLine("  (leave blank to keep current value)\n");

        Console.Write($"  Title [{item.Title}]: ");
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) item.Title = input;

        Console.Write($"  Year [{item.Year}]: ");
        input = Console.ReadLine();
        if (int.TryParse(input, out int newYear)) item.Year = newYear;

        switch (item)
        {
            case Book book:
                Console.Write($"  Author [{book.Author}]: ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) book.Author = input;
                Console.Write($"  Pages [{book.Pages}]: ");
                if (int.TryParse(Console.ReadLine(), out int p)) book.Pages = p;
                if (book is AudioBook ab)
                {
                    Console.Write($"  Narrator [{ab.Narrator}]: ");
                    input = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(input)) ab.Narrator = input;
                    Console.Write($"  Duration hours [{ab.DurationHours}]: ");
                    if (double.TryParse(Console.ReadLine(), out double d)) ab.DurationHours = d;
                }
                break;
            case Movie movie:
                Console.Write($"  Director [{movie.Director}]: ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) movie.Director = input;
                Console.Write($"  Duration minutes [{movie.DurationMinutes}]: ");
                if (int.TryParse(Console.ReadLine(), out int dm)) movie.DurationMinutes = dm;
                break;
            case MusicAlbum album:
                Console.Write($"  Artist [{album.Artist}]: ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) album.Artist = input;
                Console.Write($"  Track count [{album.TrackCount}]: ");
                if (int.TryParse(Console.ReadLine(), out int tc)) album.TrackCount = tc;
                break;
            case Podcast podcast:
                Console.Write($"  Host [{podcast.Host}]: ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) podcast.Host = input;
                Console.Write($"  Episode number [{podcast.EpisodeNumber}]: ");
                if (int.TryParse(Console.ReadLine(), out int ep)) podcast.EpisodeNumber = ep;
                break;
            case VideoGame game:
                Console.Write($"  Platform [{game.Platform}]: ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) game.Platform = input;
                Console.Write($"  Publisher [{game.Publisher}]: ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) game.Publisher = input;
                break;
        }
        Pause("Item updated!");
    }

    private void DeleteItem()
    {
        Console.Clear();
        Console.WriteLine("=============== Delete Item ===============");
        if (_library.Count == 0) { Pause("Library is empty."); return; }
        for (int i = 0; i < _library.Count; i++)
            Console.WriteLine($"  [{i}] {_library[i]}");
        Console.Write("\n  Enter index to delete: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < _library.Count)
        { _library.RemoveAt(index); Pause("Item deleted!"); }
        else Pause("Invalid index.");
    }

    private void SaveLibrary()
    {
        try
        {
            MediaSerializer.SerializeToFile(DefaultFileName, _library);
            Pause($"Saved to {DefaultFileName}.");
        }
        catch (Exception ex) { Pause($"Error: {ex.Message}"); }
    }

    private void LoadLibrary()
    {
        try
        {
            _library = MediaSerializer.DeserializeFromFile(DefaultFileName);
            Pause($"Loaded {_library.Count} items.");
        }
        catch (Exception ex) { Pause($"Error: {ex.Message}"); }
    }

    private void ProcessingSettings()
    {
        Console.Clear();
        Console.WriteLine("======= Processing Settings (Strategy) =======");
        Console.WriteLine();

        if (_pluginLoader.ProcessingPlugins.Count == 0)
        {
            Console.WriteLine("  No processing plugins loaded.");
        }
        else
        {
            Console.WriteLine("  Select processing strategy:");
            Console.WriteLine("  0. Disable processing");
            
            for (int i = 0; i < _pluginLoader.ProcessingPlugins.Count; i++)
            {
                dynamic p = _pluginLoader.ProcessingPlugins[i];
                Console.WriteLine($"  {i + 1}. {p.Name} - {p.Description}");
            }

            Console.Write("\n  Select strategy: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice == 0)
                    _processingManager.ClearStrategy();
                else if (choice > 0 && choice <= _pluginLoader.ProcessingPlugins.Count)
                    _processingManager.SetStrategy(choice - 1);
            }
        }
        Pause();
    }

    private void Pause(string? message = null)
    {
        if (message != null) Console.WriteLine($"\n  {message}");
        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();
    }

    private int ReadInt()
    {
        while (true)
            if (int.TryParse(Console.ReadLine(), out int result)) return result;
    }

    private double ReadDouble()
    {
        while (true)
            if (double.TryParse(Console.ReadLine(), out double result)) return result;
    }
}