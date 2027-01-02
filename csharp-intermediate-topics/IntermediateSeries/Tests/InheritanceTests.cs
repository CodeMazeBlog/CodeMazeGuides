using InheritanceExample;

namespace Tests;

public class InheritanceTests
{
    [Fact]
    public void WhenInheritanceExampleRuns_ThenDerivedClassesUseTheirOwnMembersAndTheBaseOnes()
    {
        var lines = ConsoleRunner.Run("InheritanceExample");

        Assert.Equal(
            [
                "Formatting XML file",
                "Writing to a file",
                "xmlFileName",
                "Formatting JSON file",
                "Writing to a file",
                "jsonFileName",
                "Writing to a file",
                "Formatting XML file"
            ],
            lines);
    }

    [Fact]
    public void WhenHidingAndOverridingRuns_ThenTheVariableDecidesForNewAndTheObjectForOverride()
    {
        var lines = ConsoleRunner.Run("HidingAndOverriding");

        Assert.Equal(
            [
                "Setting name in the XMLWriter class",
                "Setting name in the base Writer class",
                "Calculating file size in the XMLWriter class",
                "Calculating file size in the XMLWriter class",
                "Calculating file size in a Writer class",
                "Calculating file size in the JSONWriter class"
            ],
            lines);
    }

    [Fact]
    public void WhenTheObjectIsNotAnXmlWriter_ThenAsGivesNull()
    {
        Writer jsonWriter = new JSONWriter("file.json");
        Writer writer = new Writer("any name");

        Assert.Null(jsonWriter as XMLWriter);
        Assert.Null(writer as XMLWriter);
    }

    [Fact]
    public void WhenTheObjectIsAnXmlWriter_ThenAsGivesTheSameObject()
    {
        var xml = new XMLWriter("file.xml");
        Writer writer = xml;

        Assert.Same(xml, writer as XMLWriter);
    }

    [Fact]
    public void WhenTheObjectIsNotAnXmlWriter_ThenACastThrows()
    {
        Writer writer = new Writer("any name");

        Assert.Throws<InvalidCastException>(() => (XMLWriter)writer);
    }

    [Fact]
    public void WhenAClassInheritsFromADerivedClass_ThenItHasTheMembersOfBoth()
    {
        var subClass = new DerivedSubClass();

        Assert.Equal("base", subClass.FromBase());
        Assert.Equal("derived", subClass.FromDerived());
    }

    [Fact]
    public void WhenAMethodIsHidden_ThenAClassFurtherDownGetsTheHidingOne()
    {
        var subClass = new DerivedSubClass();
        BaseClass sameObject = subClass;

        Assert.Equal("derived SetName", subClass.SetName());
        Assert.Equal("derived SetName", subClass.CallBaseSetName());
        Assert.Equal("base SetName", sameObject.SetName());
    }

    [Fact]
    public void WhenAMethodIsOverridden_ThenAClassFurtherDownCanOverrideItAgain()
    {
        BaseClass sameObject = new DerivedSubClass();

        Assert.Equal("sub", sameObject.Calculate());
    }

    [Fact]
    public void WhenTheBaseClassHasAPrivateField_ThenTheDerivedObjectStillHoldsIt()
    {
        var subClass = new DerivedSubClass();

        Assert.Equal(5, subClass.ReadPrivateField());
    }

    private class BaseClass
    {
        private int _number = 5;

        public string FromBase() => "base";

        public string SetName() => "base SetName";

        public virtual string Calculate() => "base";

        public int ReadPrivateField() => _number;
    }

    private class DerivedClass : BaseClass
    {
        public string FromDerived() => "derived";

        public new string SetName() => "derived SetName";

        public override string Calculate() => "derived";
    }

    private class DerivedSubClass : DerivedClass
    {
        public string CallBaseSetName() => base.SetName();

        public override string Calculate() => "sub";
    }
}
