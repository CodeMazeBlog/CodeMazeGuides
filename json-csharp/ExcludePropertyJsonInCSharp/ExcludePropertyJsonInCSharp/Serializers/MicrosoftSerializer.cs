using ExcludePropertyJsonInCSharp.Models;
using ExcludePropertyJsonInCSharp.Modifiers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace ExcludePropertyJsonInCSharp.Serializers
{
    public static class MicrosoftSerializer
    {
        public static string ExcludePropertyJsonIgnore(Person person)
        {
            var json = JsonSerializer.Serialize(person,
                new JsonSerializerOptions { WriteIndented = true }
            );

            return json;
        }

        public static string ExcludeAllNullProperties(Book book)
        {
            var json = JsonSerializer.Serialize(book,
                new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });


            return json;
        }

        public static string ExcludeAllDefaultProperties(Book book)
        {
            var json = JsonSerializer.Serialize(book,
                new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
                    WriteIndented = true
                });

            return json;
        }

        public static string ExcludeUsingModifier(Movie movie)
        {
            var json = JsonSerializer.Serialize(movie,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                    TypeInfoResolver = new DefaultJsonTypeInfoResolver
                    {
                        Modifiers = { JsonModifiers.IgnoreProperties("Id", "Classification") }
                    }
                });

            return json;
        }

        public static string ConditionalIgnore(Product product)
        {
            var json = JsonSerializer.Serialize(product,
                new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

            return json;
        }
    }
}
