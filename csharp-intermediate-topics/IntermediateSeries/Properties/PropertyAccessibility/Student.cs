namespace PropertyAccessibility;

public class Student
{
    private string _name;
    private string _lastName;

    public string Name
    {
        get { return _name; }
        private set { _name = value; }
    }

    public Student(string name, string lastName)
    {
        _name = name;
        _lastName = lastName;
    }

    public void ChangeName(string name)
    {
        Name = name; //call to a private set block, inside the Student class
    }

    public string GetFullName()
    {
        return _name + ' ' + _lastName;
    }
}
