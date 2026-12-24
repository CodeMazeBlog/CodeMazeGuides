using AutoFacImplementationWeb.Interface;

namespace AutoFacImplementationWeb.Implementation;

public class PersonBusiness : IPersonBusiness
{
    public List<string> GetPersonList()
    {
        return ["Code Maze", "John Doe"];
    }
}
