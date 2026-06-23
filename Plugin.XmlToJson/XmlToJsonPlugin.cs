using System.Text.Json;
using System.Xml.Linq;
using MediaLibrary.PluginContracts;

namespace Plugin.XmlToJson;

public class XmlToJsonPlugin : IProcessingPlugin
{
    public string Name => "XML ↔ JSON";
    public string Description => "Converts XML to JSON on save, back on load";

    public string ProcessBeforeSave(string content)
    {
        try
        {
            XDocument xmlDoc = XDocument.Parse(content);
            XElement? root = xmlDoc.Root;
            if (root == null) return content;

            var items = new List<Dictionary<string, object>>();
            foreach (XElement el in root.Elements("MediaItem"))
            {
                var dict = new Dictionary<string, object>();
                dict["Type"] = el.Attribute("Type")?.Value ?? "";
                foreach (XElement child in el.Elements())
                {
                    if (int.TryParse(child.Value, out int iv)) dict[child.Name.LocalName] = iv;
                    else if (double.TryParse(child.Value, out double dv)) dict[child.Name.LocalName] = dv;
                    else dict[child.Name.LocalName] = child.Value;
                }
                items.Add(dict);
            }

            var result = new Dictionary<string, object> { ["MediaLibrary"] = items };
            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }
        catch
        {
            return content;
        }
    }

    public string ProcessAfterLoad(string content)
    {
        try
        {
            content = content.TrimStart();
            if (!content.StartsWith("{")) return content;

            using JsonDocument doc = JsonDocument.Parse(content);
            var xmlRoot = new XElement("MediaLibrary");

            if (doc.RootElement.TryGetProperty("MediaLibrary", out JsonElement arr))
            {
                foreach (JsonElement item in arr.EnumerateArray())
                {
                    var el = new XElement("MediaItem");
                    if (item.TryGetProperty("Type", out JsonElement type))
                        el.SetAttributeValue("Type", type.GetString());

                    foreach (JsonProperty prop in item.EnumerateObject())
                    {
                        if (prop.Name != "Type")
                            el.Add(new XElement(prop.Name, prop.Value.ToString()));
                    }
                    xmlRoot.Add(el);
                }
            }

            return new XDocument(new XDeclaration("1.0", "utf-8", "yes"), xmlRoot).ToString();
        }
        catch
        {
            return content;
        }
    }
}