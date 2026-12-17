using System.Xml.Linq;

Console.WriteLine("Method Syntax");
MethodSyntax();
Console.WriteLine("Query Syntax");
QuerySyntax();

static void MethodSyntax()
{
    var studentsXML = XElement.Load("Students.xml");

    var students = studentsXML.Elements("Student")
        .Select(student => student.Element("FirstName").Value + " " + student.Element("LastName").Value);

    foreach (var student in students)
    {
        Console.WriteLine(student);
    }
}

static void QuerySyntax()
{
    var studentsXML = XElement.Load("Students.xml");

    var students =
        from student in studentsXML.Elements("Student")
        select student.Element("FirstName").Value + " " + student.Element("LastName").Value;

    foreach (var student in students)
    {
        Console.WriteLine(student);
    }
}
