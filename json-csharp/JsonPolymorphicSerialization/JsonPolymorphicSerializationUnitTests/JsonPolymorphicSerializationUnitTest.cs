using JsonPolymorphicSerialization;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace JsonPolymorphicSerializationUnitTests
{
    public class Tests
    {
        Member[] members = new Member[]
        {
            new Student()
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
            new Professor()
            {
                Name = "Jane Doe",
                BirthDate = new DateTime(1978, 6, 6),
                Rank = "Full Professor",
                IsTenured = true
            },
            new Student()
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

        string json = @"[
  {
	""MemberType"" : ""Student"",
    ""Name"": ""John Doe"",
    ""BirthDate"": ""2000-02-04T00:00:00"",
    ""RegistrationYear"" : 2019,
    ""Courses"": [
        ""Algorithms"",
        ""Databases""
    ]
  },
  {
    ""MemberType"" : ""Professor"",
    ""Name"": ""Jane Doe"",
    ""BirthDate"": ""1978-06-06T00:00:00"",
    ""Rank"" : ""Full Professor"",
    ""IsTenured"" : true
  },
  {
    ""MemberType"" : ""Student"",
    ""Name"": ""Jason Doe"",
    ""BirthDate"": ""2002-07-08T00:00:00"",
    ""RegistrationYear"" : 2020,
    ""Courses"": [
        ""Databases""
    ]
  }
]";

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            Converters = { new UniversityJsonConverter() },

            WriteIndented = true
        };

        [Test]
        public void WhenUsingSimpleSerialization_ThenDerivedClassPropertiesAreAbsent()
        {
            var membersJson = JsonSerializer.Serialize<Member[]>(members);
            Assert.That(membersJson, Does.Not.Contain("Courses"));
            Assert.That(membersJson, Does.Not.Contain("RegistrationYear"));
            Assert.That(membersJson, Does.Not.Contain("Rank"));
            Assert.That(membersJson, Does.Not.Contain("IsTenured"));
        }

        [Test]
        public void WhenUsingSimpleSerializationWithObject_ThenDerivedClassPropertiesArePresent()
        {
            var membersJson = JsonSerializer.Serialize<object[]>(members);
            Assert.That(membersJson, Does.Contain("Courses"));
            Assert.That(membersJson, Does.Contain("RegistrationYear"));
            Assert.That(membersJson, Does.Contain("Rank"));
            Assert.That(membersJson, Does.Contain("IsTenured"));
        }

        [Test]
        public void WhenUsingCustomConverterSerialization_ThenDerivedClassPropertiesArePresent()
        {
            var membersJson = JsonSerializer.Serialize<Member[]>(members, options);
            Assert.That(membersJson, Does.Contain("Courses"));
            Assert.That(membersJson, Does.Contain("RegistrationYear"));
            Assert.That(membersJson, Does.Contain("Rank"));
            Assert.That(membersJson, Does.Contain("IsTenured"));
        }

        [Test]
        public void WhenUsingCustomConverterDeserialization_ThenDerivedClassPropertiesArePresent()
        {
            var deserializedList = JsonSerializer.Deserialize<List<Member>>(json, options);
            var john = deserializedList?.FirstOrDefault(p => p.Name == "John Doe");
            Assert.That(john, Is.Not.Null);
            Assert.That(((Student?)john)?.RegistrationYear, Is.EqualTo(2019));
            Assert.That(((Student?)john)?.Courses.Count, Is.EqualTo(2));

            var jane = deserializedList?.FirstOrDefault(p => p.Name == "Jane Doe");
            Assert.That(jane, Is.Not.Null);
            Assert.That(((Professor?)jane)?.Rank, Is.EqualTo("Full Professor"));
            Assert.That(((Professor?)jane)?.IsTenured, Is.True);
        }

        [Test]
        public void WhenCustomConverterMeetsUnknownProperty_ThenItSkipsTheWholeValue()
        {
            var jsonWithExtras = """
                [{"MemberType":"Student","Name":"John Doe","Address":{"City":"Springfield","Lines":[1,2]},"RegistrationYear":2019}]
                """;

            var deserialized = JsonSerializer.Deserialize<Member[]>(jsonWithExtras, options);

            Assert.That(deserialized, Has.Length.EqualTo(1));
            Assert.That(deserialized![0], Is.TypeOf<Student>());
            Assert.That(((Student)deserialized[0]).RegistrationYear, Is.EqualTo(2019));
        }
    }
}