namespace KitchenEntities;

public static class Fridge
{
    public static void ApplianceFunctionality()
    {
        var minutes = Random.Shared.Next(5, 60);
        Console.WriteLine($"I'll freeze your food in {minutes} minutes!");
    }
}
