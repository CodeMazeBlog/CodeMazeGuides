namespace Tests.Create
{
    [TestClass]
    public class CreateXmlUsingLinqTests
    {
        [TestMethod]
        public void GivenPerson_WhenCreatingXML_ThenXmlMustHaveFirstNameAsElement()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));
            var createXml = new CreateXmlUsingLinq();

            var result = createXml.CreateSimpleXml(person);

            StringAssert.Contains(result, "<person>");
            StringAssert.Contains(result, "<firstName>John</firstName>");
        }

        [TestMethod]
        public void GivenPerson_WhenCreatingXMLWithAttributes_ThenXmlMustHaveFirstNameAsAttribute()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));
            var createXml = new CreateXmlUsingLinq();

            var result = createXml.CreateSimpleXmlWithAttributes(person);

            StringAssert.Contains(result, "<person>");
            StringAssert.Contains(result, "firstName=\"John\"");
        }

        [TestMethod]
        public void GivenPerson_WhenCreatingXMLWithNamespace_ThenXmlMustHaveNamespace()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));
            var createXml = new CreateXmlUsingLinq();

            var result = createXml.CreateXmlWithNamespace(person);

            StringAssert.Contains(result, "<person xmlns:xsi=\"https://www.code-maze.com/sample-schema\"");
        }

        [TestMethod]
        public void GivenPerson_WhenCreatingXMLWithNamespaces_ThenXmlMustHaveNamespaces()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));
            var createXml = new CreateXmlUsingLinq();

            var result = createXml.CreateXmlWithThreeNamespaces(person);

            StringAssert.Contains(result, "xmlns:p=\"https://www.code-maze.com/sample-person\"");
            StringAssert.Contains(result, "xmlns:o=\"https://www.code-maze.com/sample-other\"");
            StringAssert.Contains(result, "xmlns:n=\"https://www.code-maze.com/sample-name\"");
            StringAssert.Contains(result, "<n:firstName>John</n:firstName>");
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(5)]
        [DataRow(20)]
        [DataRow(50)]
        public void GivenArrayOfPeople_WhenCreatingXML_ThenXmlMustHaveEqualNumberOfElements(int numberOfPersons)
        {
            var people = People.Get(numberOfPersons);
            var createXml = new CreateXmlUsingLinq();

            var result = createXml.CreateAnArrayOfPeople(people);

            var numberOfElements = result.Split("<person>").Length - 1;

            Assert.AreEqual(numberOfPersons, numberOfElements);
        }

        [TestMethod]
        public void GivenPerson_WhenCreatingXMLWithDeclaration_ThenXmlMustHaveDeclaration()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));

            var result = CreateXmlUsingLinq.CreateSimpleXmlWithXmlDeclaration(person);

            StringAssert.Contains(result, "<person>");
            StringAssert.Contains(result, "<?xml version=\"1.0\" encoding=\"utf-16\"?>");
        }

        [TestMethod]
        public void GivenPerson_WhenSavingXmlToFile_ThenFileHasUtf8Declaration()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));
            var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xml");

            try
            {
                CreateXmlUsingLinq.SaveSimpleXml(person, path);

                var firstLine = File.ReadLines(path).First();
                var document = XDocument.Load(path);

                Assert.AreEqual("<?xml version=\"1.0\" encoding=\"utf-8\"?>", firstLine);
                Assert.AreEqual("John", document.Root?.Element("name")?.Element("firstName")?.Value);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void GivenUtf16Declaration_WhenStringIsWrittenWithWriteAllText_ThenLoadThrowsXmlException()
        {
            var person = new Person("John", "Doe", "john.doe@code-maze.com", new DateTime(1980, 4, 13));
            var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xml");

            try
            {
                var xml = CreateXmlUsingLinq.CreateSimpleXmlWithXmlDeclaration(person);
                File.WriteAllText(path, xml);

                Assert.ThrowsExactly<XmlException>(() => XDocument.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
