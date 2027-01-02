using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Attr = JsonPolymorphicSerialization.Attributes;
using Closed = JsonPolymorphicSerialization.ClosedHierarchy;
using Plain = JsonPolymorphicSerialization;

namespace JsonPolymorphicSerializationUnitTests
{
    public class PolymorphicAttributesTests
    {
        Attr.Member[] members = new Attr.Member[]
        {
            new Attr.Student()
            {
                Name = "John Doe",
                BirthDate = new DateTime(2000, 2, 4),
                RegistrationYear = 2019,
                Courses = new List<string>()
                {
                    "Algorithms",
                    "Databases",
                }
            },
            new Attr.Professor()
            {
                Name = "Jane Doe",
                BirthDate = new DateTime(1978, 6, 6),
                Rank = "Full Professor",
                IsTenured = true
            },
            new Attr.Student()
            {
                Name = "Jason Doe",
                BirthDate = new DateTime(2002, 7, 8),
                RegistrationYear = 2020,
                Courses = new List<string>()
                {
                    "Databases"
                }
            }
        };

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        [Test]
        public void WhenUsingPolymorphicAttributes_ThenDiscriminatorIsWrittenFirst()
        {
            var membersJson = JsonSerializer.Serialize<Attr.Member[]>(members, options);

            using var document = JsonDocument.Parse(membersJson);
            var firstProperties = document.RootElement.EnumerateArray()
                .Select(e => e.EnumerateObject().First())
                .Select(p => $"{p.Name}={p.Value.GetString()}")
                .ToArray();

            Assert.That(firstProperties, Is.EqualTo(new[]
            {
                "MemberType=Student", "MemberType=Professor", "MemberType=Student"
            }));
            Assert.That(membersJson, Does.Contain("Courses"));
            Assert.That(membersJson, Does.Contain("IsTenured"));
        }

        [Test]
        public void WhenUsingPolymorphicAttributes_ThenDerivedTypesRoundTrip()
        {
            var membersJson = JsonSerializer.Serialize<Attr.Member[]>(members, options);
            var deserializedMembers = JsonSerializer.Deserialize<Attr.Member[]>(membersJson, options);

            Assert.That(deserializedMembers!.Select(m => m.GetType().Name),
                Is.EqualTo(new[] { "Student", "Professor", "Student" }));
            Assert.That(((Attr.Student)deserializedMembers![0]).Courses, Has.Count.EqualTo(2));
            Assert.That(((Attr.Professor)deserializedMembers[1]).IsTenured, Is.True);
        }

        [Test]
        public void WhenReadingConverterJsonWithAttributes_ThenDerivedTypesAreRestored()
        {
            var converterOptions = new JsonSerializerOptions
            {
                Converters = { new Plain.UniversityJsonConverter() }
            };
            Plain.Member[] plainMembers =
            {
                new Plain.Student { Name = "John Doe", RegistrationYear = 2019, Courses = { "Databases" } },
                new Plain.Professor { Name = "Jane Doe", Rank = "Full Professor", IsTenured = true }
            };
            var converterJson = JsonSerializer.Serialize<Plain.Member[]>(plainMembers, converterOptions);

            var deserializedMembers = JsonSerializer.Deserialize<Attr.Member[]>(converterJson);

            Assert.That(deserializedMembers![0], Is.TypeOf<Attr.Student>());
            Assert.That(((Attr.Student)deserializedMembers[0]).Courses, Is.EqualTo(new[] { "Databases" }));
            Assert.That(((Attr.Professor)deserializedMembers[1]).Rank, Is.EqualTo("Full Professor"));
        }

        [Test]
        public void WhenReadingAttributeJsonWithConverter_ThenDerivedTypesAreRestored()
        {
            var attributeJson = JsonSerializer.Serialize<Attr.Member[]>(members);
            var converterOptions = new JsonSerializerOptions
            {
                Converters = { new Plain.UniversityJsonConverter() }
            };

            var deserializedMembers = JsonSerializer.Deserialize<Plain.Member[]>(attributeJson, converterOptions);

            Assert.That(deserializedMembers!.Select(m => m.GetType().Name),
                Is.EqualTo(new[] { "Student", "Professor", "Student" }));
            Assert.That(((Plain.Student)deserializedMembers![2]).RegistrationYear, Is.EqualTo(2020));
        }

        [Test]
        public void WhenDiscriminatorIsMissing_ThenNotSupportedException()
        {
            var json = """{"Name":"John Doe","RegistrationYear":2019,"Courses":["Databases"]}""";

            var exception = Assert.Throws<NotSupportedException>(
                () => JsonSerializer.Deserialize<Attr.Member>(json));

            Assert.That(exception!.Message, Does.Contain("must specify a type discriminator"));
        }

        [Test]
        public void WhenDiscriminatorIsUnknown_ThenJsonException()
        {
            var json = """{"MemberType":"Janitor","Name":"Joe Doe"}""";

            var exception = Assert.Throws<JsonException>(
                () => JsonSerializer.Deserialize<Attr.Member>(json));

            Assert.That(exception!.Message, Does.Contain("Read unrecognized type discriminator id 'Janitor'"));
        }

        [Test]
        public void WhenDiscriminatorIsNotFirst_ThenAllowOutOfOrderMetadataPropertiesReadsIt()
        {
            var json = """{"Name":"Jane Doe","MemberType":"Professor","Rank":"Full Professor"}""";

            Assert.Throws<NotSupportedException>(() => JsonSerializer.Deserialize<Attr.Member>(json));

            var outOfOrderOptions = new JsonSerializerOptions { AllowOutOfOrderMetadataProperties = true };
            var member = JsonSerializer.Deserialize<Attr.Member>(json, outOfOrderOptions);

            Assert.That(member, Is.TypeOf<Attr.Professor>());
            Assert.That(((Attr.Professor)member!).Rank, Is.EqualTo("Full Professor"));
        }

        [Test]
        public void WhenHierarchyIsClosed_ThenInferredDiscriminatorsMatchTheAttributes()
        {
            Closed.Member[] closedMembers = new Closed.Member[]
            {
                new Closed.Student
                {
                    Name = "John Doe",
                    BirthDate = new DateTime(2000, 2, 4),
                    RegistrationYear = 2019,
                    Courses = new List<string>() { "Algorithms", "Databases" }
                },
                new Closed.Professor
                {
                    Name = "Jane Doe",
                    BirthDate = new DateTime(1978, 6, 6),
                    Rank = "Full Professor",
                    IsTenured = true
                },
                new Closed.Student
                {
                    Name = "Jason Doe",
                    BirthDate = new DateTime(2002, 7, 8),
                    RegistrationYear = 2020,
                    Courses = new List<string>() { "Databases" }
                }
            };

            var closedJson = JsonSerializer.Serialize<Closed.Member[]>(closedMembers, options);
            var attributeJson = JsonSerializer.Serialize<Attr.Member[]>(members, options);
            var deserializedMembers = JsonSerializer.Deserialize<Closed.Member[]>(closedJson, options);

            Assert.That(closedJson, Is.EqualTo(attributeJson));
            Assert.That(deserializedMembers!.Select(m => m.GetType().Name),
                Is.EqualTo(new[] { "Student", "Professor", "Student" }));
        }
    }
}
