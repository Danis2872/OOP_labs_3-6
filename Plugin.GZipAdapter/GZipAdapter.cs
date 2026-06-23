using System.Reflection;
using System.Text;
using MediaLibrary.PluginContracts;

namespace Plugin.GZipAdapter;

public class GZipAdapter
{
    private dynamic? _gzipPlugin;
    private dynamic? _defaultSettings;

    public bool IsInitialized => _gzipPlugin != null;
    public string Name => _gzipPlugin?.Name + " (Adapted)" ?? "GZip Adapter";
    public string Description => _gzipPlugin?.Description + " [via Adapter]" ?? "Loading...";

    public GZipAdapter()
    {
        try
        {
            string pluginsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
            string comradeDll = Path.Combine(pluginsPath, "GZipArchivePlugin.dll");

            if (!File.Exists(comradeDll)) return;

            Assembly assembly = Assembly.LoadFrom(comradeDll);

            Type[] types;
            try { types = assembly.GetTypes(); }
            catch (ReflectionTypeLoadException ex)
            { types = ex.Types.Where(t => t != null).ToArray()!; }

            var processorType = types
                .FirstOrDefault(t => t.IsClass && !t.IsAbstract
                    && t.GetMethods().Any(m => m.Name == "ProcessBeforeSave"));

            if (processorType == null) return;

            _gzipPlugin = Activator.CreateInstance(processorType);

            try { _defaultSettings = _gzipPlugin!.DefaultSettings; }
            catch { _defaultSettings = null; }
        }
        catch { _gzipPlugin = null; }
    }

    public string ProcessBeforeSave(string content)
    {
        if (_gzipPlugin == null) return content;
        try
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(content);
            using var inputStream = new MemoryStream(inputBytes);

            using Stream resultStream = _defaultSettings != null
                ? _gzipPlugin.ProcessBeforeSave(inputStream, _defaultSettings)
                : _gzipPlugin.ProcessBeforeSave(inputStream);

            using var ms = new MemoryStream();
            resultStream.CopyTo(ms);
            return Convert.ToBase64String(ms.ToArray());
        }
        catch { return content; }
    }

    public string ProcessAfterLoad(string content)
    {
        if (_gzipPlugin == null) return content;
        try
        {
            if (!IsBase64(content)) return content;

            byte[] compressedBytes = Convert.FromBase64String(content);
            using var inputStream = new MemoryStream(compressedBytes);

            using Stream resultStream = _defaultSettings != null
                ? _gzipPlugin.ProcessAfterLoad(inputStream, _defaultSettings)
                : _gzipPlugin.ProcessAfterLoad(inputStream);

            using var reader = new StreamReader(resultStream, Encoding.UTF8);
            return reader.ReadToEnd();
        }
        catch { return content; }
    }

    private bool IsBase64(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        s = s.Trim();
        if (s.Length % 4 != 0) return false;
        return s.All(c => char.IsLetterOrDigit(c) || c == '+' || c == '/' || c == '=');
    }
}

public class GZipAdapterPlugin : IProcessingPlugin
{
    private static GZipAdapter? _adapter;
    private static readonly object _lock = new();

    public string Name => GetAdapter()?.Name ?? "GZip Adapter";
    public string Description => GetAdapter()?.Description ?? "GZip compression via Adapter";

    private static GZipAdapter? GetAdapter()
    {
        if (_adapter?.IsInitialized == true) return _adapter;
        lock (_lock)
        {
            if (_adapter?.IsInitialized == true) return _adapter;
            _adapter = new GZipAdapter();
            return _adapter;
        }
    }

    public string ProcessBeforeSave(string content)
    {
        return GetAdapter()?.ProcessBeforeSave(content) ?? content;
    }

    public string ProcessAfterLoad(string content)
    {
        return GetAdapter()?.ProcessAfterLoad(content) ?? content;
    }
}