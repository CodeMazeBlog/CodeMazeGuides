using System.Text.Json.Serialization.Metadata;

namespace ExcludePropertyJsonInCSharp.Modifiers
{
    public static class JsonModifiers
    {
        public static Action<JsonTypeInfo> IgnoreProperties(params string[] propNamesToIgnore)
        {
            return typeInfo =>
            {
                foreach (var property in typeInfo.Properties)
                {
                    if (propNamesToIgnore.Contains(property.Name))
                    {
                        property.ShouldSerialize = (_, _) => false;
                    }
                }
            };
        }
    }
}
