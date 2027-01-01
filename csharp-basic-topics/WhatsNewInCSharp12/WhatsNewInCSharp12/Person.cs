public class Person(string firstName, string lastName, string address = "")
{
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public string Address { get; } = address;

    public string Name => string.Join(" ", FirstName, LastName);

    public Person() : this(string.Empty, string.Empty, string.Empty)
    {
    }

    public void Reset()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
    }
}
