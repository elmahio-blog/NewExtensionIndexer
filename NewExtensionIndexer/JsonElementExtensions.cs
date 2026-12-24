using System.Text.Json;

namespace NewExtensionIndexer;

public static class JsonElementExtensions
{
    extension(JsonElement element)
    {
        public JsonElement this[string propertyName] => element.GetProperty(propertyName);
    }
}