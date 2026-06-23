namespace MediaLibrary.Services;

public class ProcessingManager
{
    private readonly PluginLoader _pluginLoader;
    private dynamic? _activeStrategy;

    public dynamic? ActiveStrategy => _activeStrategy;

    public ProcessingManager(PluginLoader pluginLoader)
    {
        _pluginLoader = pluginLoader;
    }

    public void SetStrategy(int index)
    {
        if (index >= 0 && index < _pluginLoader.ProcessingPlugins.Count)
            _activeStrategy = _pluginLoader.ProcessingPlugins[index];
    }

    public void ClearStrategy()
    {
        _activeStrategy = null;
    }

    public string ExecuteBeforeSave(string content)
    {
        if (_activeStrategy != null)
            return _activeStrategy.ProcessBeforeSave(content);
        return content;
    }

    public string ExecuteAfterLoad(string content)
    {
        if (_activeStrategy != null)
            return _activeStrategy.ProcessAfterLoad(content);
        return content;
    }
}