namespace LinkedList
{
    public class LinkedListNodeExamples
    {
        public void Run()
        {
            var cities = new LinkedList<string>(["Berlin", "Madrid", "Rome"]);
            var madrid = cities.Find("Madrid");

            Console.WriteLine($"Before: {madrid?.Previous?.Value}, after: {madrid?.Next?.Value}");

            for (var current = cities.Last; current is not null; current = current.Previous)
            {
                Console.WriteLine(current.Value);
            }
        }
    }
}
