namespace MediaLibrary.PluginContracts;

public interface IProcessingPlugin
{
    string Name { get; }
    string Description { get; }
    string ProcessBeforeSave(string content);
    string ProcessAfterLoad(string content);
}