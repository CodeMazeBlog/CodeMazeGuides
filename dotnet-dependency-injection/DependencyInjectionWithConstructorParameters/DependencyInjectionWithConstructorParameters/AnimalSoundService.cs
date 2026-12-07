using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace DependencyInjectionWithConstructorParameters;

public class AnimalSoundService : IAnimalSoundService
{
    public List<string> AnimalSounds { get; }

    public AnimalSoundService(IDogSoundService dogSoundService,
        IConfiguration configuration,
        IOptions<CowOptions> options,
        string sheepSound)
    {
        AnimalSounds =
        [
            dogSoundService.GetSound(),
            configuration["CatSound"] ?? string.Empty,
            options.Value.CowSound,
            sheepSound
        ];
    }

    public void Play()
    {
        foreach (var sound in AnimalSounds)
        {
            Console.WriteLine(sound);
        }
    }
}
