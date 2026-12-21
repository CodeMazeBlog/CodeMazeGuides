using System.Xml;
using System.Xml.Linq;
using WriteXML;
using WriteXML.Create;

var people = People.Get(5);

var usingLinq = new CreateXmlUsingLinq();

Show("LINQ to XML: Create XML using this person data.", Person2String(people[0]),
    usingLinq.CreateSimpleXml(people[0]));
Show("LINQ to XML: Create XML with attributes.", Person2String(people[0]),
    usingLinq.CreateSimpleXmlWithAttributes(people[0]));
Show("LINQ to XML: Create XML with a namespace.", Person2String(people[0]),
    usingLinq.CreateXmlWithNamespace(people[0]));
Show("LINQ to XML: Create XML with three namespaces.", Person2String(people[0]),
    usingLinq.CreateXmlWithThreeNamespaces(people[0]));
Show("LINQ to XML: Display XML with declaration.", Person2String(people[0]),
    CreateXmlUsingLinq.CreateSimpleXmlWithXmlDeclaration(people[0]));
Show("LINQ to XML: Create XML using array of people.", string.Join(Environment.NewLine, Persons2String(people)),
    usingLinq.CreateAnArrayOfPeople(people));

var usingXmlWriter = new CreateXmlUsingXmlWriter();

Show("XmlWriter: Create XML using this person data.", Person2String(people[0]),
    usingXmlWriter.CreateSimpleXml(people[0]));
Show("XmlWriter: Create XML with attributes.", Person2String(people[0]),
    usingXmlWriter.CreateSimpleXmlWithAttributes(people[0]));
Show("XmlWriter: Create XML with a namespace.", Person2String(people[0]),
    usingXmlWriter.CreateXmlWithNamespace(people[0]));
Show("XmlWriter: Create XML with three namespaces.", Person2String(people[0]),
    usingXmlWriter.CreateXmlWithThreeNamespaces(people[0]));
Show("XmlWriter: Create XML using array of people.", string.Join(Environment.NewLine, Persons2String(people)),
    usingXmlWriter.CreateAnArrayOfPeople(people));
Show("XmlWriter: Forget one WriteEndElement() call.", Person2String(people[0]),
    CreateXmlUsingXmlWriter.CreateWrongXml(people[0]));

var person = People.GetOne();

CreateXmlUsingLinq.SaveSimpleXml(person, "person.xml");
Show("LINQ to XML: Save the XML to person.xml.", Person2String(person),
    File.ReadAllText("person.xml"));

CreateXmlUsingXmlWriter.SaveSimpleXml(person, "person-writer.xml");
Show("XmlWriter: Write the XML to person-writer.xml.", Person2String(person),
    File.ReadAllText("person-writer.xml"));

var xml = CreateXmlUsingLinq.CreateSimpleXmlWithXmlDeclaration(person);
File.WriteAllText("person-utf16.xml", xml);

string loadResult;
try
{
    var document = XDocument.Load("person-utf16.xml");
    loadResult = "Loaded without an error.";
}
catch (XmlException ex)
{
    loadResult = $"{ex.GetType().Name}: {ex.Message}";
}
Show("Don't do this: save a UTF-16 string with File.WriteAllText().", Person2String(person),
    loadResult);

var resources = Path.Combine(AppContext.BaseDirectory, "Resources");

var csvLines = File.ReadAllLines(Path.Combine(resources, "teams.csv"));
var converter = new ConvertCsv2Xml(csvLines, false, "teams", "team");
var document1 = converter.Convert();
document1.Save("teams.xml");
Show("LINQ to XML: Convert teams.csv into teams.xml.", "teams.csv, no caption line",
    File.ReadAllText("teams.xml"));

csvLines = File.ReadAllLines(Path.Combine(resources, "names.csv"));
converter = new ConvertCsv2Xml(csvLines, true, "people", "person");
var document2 = converter.Convert();
document2.Save("people.xml");
Show("LINQ to XML: Convert names.csv into people.xml.", "names.csv, with a caption line",
    File.ReadAllText("people.xml"));

static void Show(string title, string input, string output)
{
    Console.WriteLine(title);
    Console.WriteLine();
    Console.WriteLine(input);
    Console.WriteLine("\n---\n");
    Console.WriteLine(output);
    Console.WriteLine();
}

static string Person2String(Person person)
{
    return $"Person: {person.FirstName} {person.LastName}, {person.Email}, {person.Age}";
}

static string[] Persons2String(Person[] persons)
{
    return persons.Select(Person2String).ToArray();
}
