using NUnit.Framework;
using System.Xml.Linq;

namespace LINQtoXMLUnitTests
{
    public class PitfallsUnitTests
    {
        XElement studentsXML;

        [SetUp]
        public void Setup()
        {
            studentsXML = XElement.Load("Students.xml");
        }

        [Test]
        public void WhenElementIsMissing_ThenCastReturnsNullAndValueThrows()
        {
            var firstStudent = studentsXML.Elements("Student").First();

            var email = (string)firstStudent.Element("Email");
            var age = (int?)firstStudent.Element("Age");

            Assert.That(email, Is.Null);
            Assert.That(age, Is.Null);
            Assert.Throws<NullReferenceException>(() => _ = firstStudent.Element("Email").Value);
        }

        [Test]
        public void WhenCastingNonNumericValueToInt_ThenFormatExceptionIsThrown()
        {
            var firstStudent = studentsXML.Elements("Student").First();

            Assert.Throws<FormatException>(() => _ = (int)firstStudent.Element("Major"));
        }

        [Test]
        public void WhenQueryingNamespacedTreeWithoutNamespace_ThenNothingIsFound()
        {
            XNamespace st = "http://www.testuni.edu/def";
            var namespacedStudents = new XElement(st + "Students",
                new XElement(st + "Student", new XAttribute("ID", "111")));

            Assert.That(namespacedStudents.Elements("Student").Count(), Is.EqualTo(0));
            Assert.That(namespacedStudents.Elements(st + "Student").Count(), Is.EqualTo(1));
            Assert.That((string)namespacedStudents.Elements(st + "Student").First().Attribute("ID"), Is.EqualTo("111"));
        }

        [Test]
        public void WhenRemovingInsideForeach_ThenOnlyTheFirstElementGoes()
        {
            foreach (var student in studentsXML.Elements("Student"))
            {
                student.Remove();
            }

            Assert.That(studentsXML.Elements("Student").Count(), Is.EqualTo(2));
        }

        [Test]
        public void WhenRemovingWithRemoveExtension_ThenAllMatchingElementsGo()
        {
            Assert.That(studentsXML.Elements("Student").Count(), Is.EqualTo(3));

            studentsXML.Elements("Student").Remove();

            Assert.That(studentsXML.Elements("Student").Count(), Is.EqualTo(0));
        }
    }
}
