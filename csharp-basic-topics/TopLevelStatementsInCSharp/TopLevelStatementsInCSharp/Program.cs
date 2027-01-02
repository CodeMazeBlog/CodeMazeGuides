using KitchenEntities;

Console.WriteLine($"Arguments: {args.Length}");
Fridge.ApplianceFunctionality();

await Task.Delay(100);
PrintGoodbye();

return 0;

static void PrintGoodbye()
{
    Console.WriteLine("The kitchen is closed!");
}
