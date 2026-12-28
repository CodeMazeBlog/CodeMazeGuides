using SaveListToFileInCSharp;

var tempPath = Path.GetTempPath();
var fileName = "CodeMazeAnimals.txt";
var path = Path.Combine(tempPath, fileName);

var animals = new List<string> { "Dog", "Cat", "Parrot" };
var newAnimals = new List<string> { "Hamster" };

using (var sw = new StreamWriter(path))
{
    foreach (var animal in animals)
    {
        sw.WriteLine(animal);
    }
}

using (var sw = new StreamWriter(path, append: true))
{
    foreach (var animal in newAnimals)
    {
        sw.WriteLine(animal);
    }
}

await using (var sw = new StreamWriter(path))
{
    foreach (var animal in animals)
    {
        await sw.WriteLineAsync(animal);
    }
}

File.WriteAllLines(path, animals);
File.AppendAllLines(path, newAnimals);

await File.WriteAllLinesAsync(path, animals);
await File.AppendAllLinesAsync(path, newAnimals);

var pets = new List<Animal> { new("Dog", 4), new("Cat", 2) };

File.WriteAllLines(path, pets.Select(pet => $"{pet.Name}: {pet.Age}"));

File.WriteAllText(path, "Dog, Cat, Parrot");
File.AppendAllText(path, Environment.NewLine + "Hamster");

var folder = Path.Combine(tempPath, "CodeMazeReports");
Directory.CreateDirectory(folder);

File.WriteAllLines(Path.Combine(folder, fileName), animals);
