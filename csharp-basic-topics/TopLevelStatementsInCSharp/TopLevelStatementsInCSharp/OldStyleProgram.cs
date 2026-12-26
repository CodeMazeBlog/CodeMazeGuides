using KitchenEntities;

namespace Application
{
    public class Program
    {
// Program.cs holds the entry point, so the compiler ignores this Main() method and warns about it.
#pragma warning disable CS7022
        public static void Main(string[] args)
#pragma warning restore CS7022
        {
            Fridge.ApplianceFunctionality();
        }
    }
}
