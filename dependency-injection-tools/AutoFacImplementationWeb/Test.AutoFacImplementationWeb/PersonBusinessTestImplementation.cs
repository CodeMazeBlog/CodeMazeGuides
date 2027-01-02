using AutoFacImplementationWeb.Interface;

namespace Test.AutoFacImplementationWeb;

public class PersonBusinessTestImplementation : IPersonBusiness
{
    public List<string> GetPersonList()
    {
        return ["Code Maze", "John Doe"];
    }
}
