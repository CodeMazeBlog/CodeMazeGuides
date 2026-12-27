namespace TimeStructure;

class Program
{
    static void Main(string[] args)
    {
        Time time = new Time(3, 30, 25);
        time.PrintTime();

        Time timeWithoutSeconds = new Time(3, 30);
        timeWithoutSeconds.PrintTime();

        Time emptyTime = new Time();
        emptyTime.PrintTime();
    }
}
