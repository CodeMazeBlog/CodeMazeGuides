namespace HidingAndOverriding;

public class JSONWriter : Writer
{
    public override void CalculateFileSize()
    {
        base.CalculateFileSize();
        Console.WriteLine("Calculating file size in the JSONWriter class");
    }
}
