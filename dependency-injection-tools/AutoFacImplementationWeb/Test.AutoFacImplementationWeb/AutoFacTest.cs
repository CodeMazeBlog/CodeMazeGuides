using AutoFacImplementationWeb.Controllers;
using AutoFacImplementationWeb.Interface;
using Xunit;

namespace Test.AutoFacImplementationWeb;

public class AutoFacTest
{
    private readonly PersonController _personController;
    private readonly IPersonBusiness _personBusiness;
    private readonly IStringBusiness _stringBusiness;

    public AutoFacTest()
    {
        _personBusiness = new PersonBusinessTestImplementation();
        _personController = new PersonController(_personBusiness);
        _stringBusiness = new StringBusinessTestImplementation();
    }

    [Fact]
    public void GetNameList_WhenCalled_ReturnsListOfNames()
    {
        var result = _personController.GetPersonList();

        Assert.Equal(["Code Maze", "John Doe"], result);
    }

    [Fact]
    public void GetUpperCaseOfName_WhenCalled_ReturnsValueWithUpperCase()
    {
        var stringHelperController = new StringHelperController
        {
            StringBusiness = _stringBusiness
        };

        var result = stringHelperController.GetUpperCase("code maze");

        Assert.Equal("CODE MAZE", result);
    }
}
