namespace ReadOnlyWriteOnlyProperties;

public class Student
{
    private readonly string _name;
    private string _lastName;

    public string Name
    {
        get { return _name; }
    }

    public string LastName
    {
        set { _lastName = value; }
    }

    public Student(string name, string lastName)
    {
        _name = name;
        _lastName = lastName;
    }

    public string GetFullName()
    {
        return _name + ' ' + _lastName;
    }
}
