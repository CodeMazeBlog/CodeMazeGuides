namespace Patterns;

public class Cat : Animal
{
    public Cat()
    {
        Name = "Cat";
        Description = "furry animal with long tail and claws";
    }

    public override Animal CreateClone()
    {
        Cloned = true;

        return new Cat { Clone = true };
    }
}
