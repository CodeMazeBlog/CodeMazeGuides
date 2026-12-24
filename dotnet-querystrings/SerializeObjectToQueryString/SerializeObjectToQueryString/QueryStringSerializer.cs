using Newtonsoft.Json.Linq;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Web;

namespace SerializeObjectToQueryString;

public static class QueryStringSerializer
{
    private static string ToQueryStringUsingReflection<T>(T obj)
    {
        var properties = from p in obj?
                             .GetType()
                             .GetProperties()
                         where p.GetValue(obj, null) != null
                         select $"{HttpUtility.UrlEncode(p.Name)}={EncodeValue(p.GetValue(obj))}";

        return string.Join("&", properties);
    }

    private static string? EncodeValue(object? value)
    {
        return HttpUtility.UrlEncode(Convert.ToString(value, CultureInfo.InvariantCulture));
    }

    private static string ToQueryStringUsingNewtonsoftJson<T>(T obj) where T : notnull
    {
        var jsonObject = JObject.FromObject(obj);

        var properties = jsonObject
            .Properties()
            .Where(p => p.Value.Type != JTokenType.Null)
            .Select(p => $"{HttpUtility.UrlEncode(p.Name)}={EncodeValue(p.Value)}");

        return string.Join("&", properties);
    }

    public static string NestedObjectToQueryString(Product product)
    {
        var propValues = GetNestedPropertyValues(product);

        return string.Join('&', propValues);
    }

    private static string ObjectWithArrayAndNestedObjectToQueryString(Person person)
    {
        var propValues = GetNestedPropertyValues(person);

        var finalQueryString = string.Join('&', propValues);

        return finalQueryString;
    }

    private static IEnumerable<string> GetNestedPropertyValues(object obj)
    {
        return obj.GetType().GetProperties()
            .SelectMany(nestedProperty => GetPropertyValues(nestedProperty, obj));
    }

    private static IEnumerable<string> GetCollectionValues(string propertyName, IEnumerable collection)
    {
        return collection
            .Cast<object?>()
            .Select((element, i) =>
            {
                var elementName = $"{propertyName}[{i}]";
                return $"{HttpUtility.UrlEncode(elementName)}={EncodeValue(element)}";
            });
    }

    private static IEnumerable<string> GetPropertyValues(PropertyInfo property, object parentObject)
    {
        var propertyName = property.Name;
        var propertyValue = property.GetValue(parentObject);

        if (propertyValue is null)
        {
            return [];
        }

        if (propertyValue is IEnumerable collection and not string)
        {
            return GetCollectionValues(propertyName, collection);
        }

        if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
        {
            return GetNestedPropertyValues(propertyValue)
                .Select(nestedValue =>
                    $"{HttpUtility.UrlEncode(propertyName)}.{nestedValue}");
        }

        return [$"{HttpUtility.UrlEncode(propertyName)}={EncodeValue(propertyValue)}"];
    }

    public static string ToQueryStringUsingSystemTextJson<T>(T obj)
    {
        var jsonNode = JsonSerializer.SerializeToNode(obj);

        return string.Join('&', GetJsonValues(jsonNode, string.Empty));
    }

    private static IEnumerable<string> GetJsonValues(JsonNode? node, string path)
    {
        return node switch
        {
            null => [],
            JsonObject jsonObject => jsonObject.SelectMany(property =>
                GetJsonValues(property.Value, path.Length == 0 ? property.Key : $"{path}.{property.Key}")),
            JsonArray jsonArray => jsonArray.SelectMany((element, i) =>
                GetJsonValues(element ?? string.Empty, $"{path}[{i}]")),
            _ => [$"{HttpUtility.UrlEncode(path)}={HttpUtility.UrlEncode(node.ToString())}"]
        };
    }

    public static string CreateURLWithBookAsQueryParamsUsingReflection(string url, Book book)
    {
        var queryParams = ToQueryStringUsingReflection(book);

        return $"{url}?{queryParams}";
    }

    public static string CreateURLWithBookAsQueryParamsUsingNewtonsoftJson(string url, Book book)
    {
        var queryParams = ToQueryStringUsingNewtonsoftJson(book);

        return $"{url}?{queryParams}";
    }

    public static string CreateURLWithProductAsQueryParams(string url, Product product)
    {
        var queryParams = NestedObjectToQueryString(product);

        return $"{url}?{queryParams}";
    }

    public static string CreateURLWithPersonAsQueryParams(string url, Person person)
    {
        var queryParams = ObjectWithArrayAndNestedObjectToQueryString(person);

        return $"{url}?{queryParams}";
    }
}
