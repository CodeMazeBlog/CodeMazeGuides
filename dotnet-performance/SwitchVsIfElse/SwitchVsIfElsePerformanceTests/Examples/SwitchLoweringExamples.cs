namespace SwitchVsIfElsePerformanceTests.Examples;

public static class SwitchLoweringExamples
{
    public static string AnimalSounds(string animal)
    {
        switch (animal)
        {
            case "dog":
                return "Woof";
            case "cat":
                return "Meow";
            default:
                return "<silence>";
        }
    }

    public static string AnimalSoundsWithMoreCases(string animal)
    {
        switch (animal)
        {
            case "dog":
                return "Woof";
            case "cat":
                return "Meow";
            case "horse":
                return "Neigh";
            case "bird":
                return "Chirp";
            case "fish":
                return "<Bubbles sound>";
            case "mouse":
                return "Peep";
            case "oyster":
                return "...";
            default:
                return "<silence>";
        }
    }
}
