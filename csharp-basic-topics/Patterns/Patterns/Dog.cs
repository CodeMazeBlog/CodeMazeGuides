namespace Patterns;

public class Dog : Animal
{
    public Dog()
    {
        Name = "Dog";
        Description = "furry animal with tail and paws";
    }

    public override Animal CreateClone()
    {
        Cloned = true;

        return new Dog { Clone = true };
    }
}
