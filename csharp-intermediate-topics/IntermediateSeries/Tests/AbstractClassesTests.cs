using AbstractClassExample;

namespace Tests;

public class AbstractClassesTests
{
    [Fact]
    public void WhenAbstractClassExampleRuns_ThenTheClassesShareOneMethodAndWriteTheOther()
    {
        var lines = ConsoleRunner.Run("AbstractClassExample");

        Assert.Equal(
        [
            "Writing file in the FileBase class.",
            "Writing file in the FileBase class.",
            "Formatting file in the XmlWriter class.",
            "Formatting file in the JsonWriter class."
        ], lines);
    }

    [Fact]
    public void WhenAClassIsAbstract_ThenNobodyCanCreateItsInstance()
    {
        Assert.True(typeof(FileBase).IsAbstract);
        Assert.Throws<MissingMethodException>(() => Activator.CreateInstance(typeof(FileBase)));
    }

    [Fact]
    public void WhenTheBaseClassImplementsTheInterface_ThenTheDerivedClassesImplementItToo()
    {
        Assert.IsAssignableFrom<IWriter>(new XmlWriter());
        Assert.IsAssignableFrom<IWriter>(new JsonWriter());
    }

    [Fact]
    public void WhenAnAbstractClassHasAFieldAndAConstructor_ThenTheDerivedClassUsesThem()
    {
        var document = new Invoice("invoice.xml");

        Assert.Equal("invoice.xml", document.ReadName());
    }

    private abstract class Document
    {
        private readonly string _fileName;

        protected Document(string fileName)
        {
            _fileName = fileName;
        }

        public string ReadName()
        {
            return _fileName;
        }
    }

    private class Invoice(string fileName) : Document(fileName);
}
