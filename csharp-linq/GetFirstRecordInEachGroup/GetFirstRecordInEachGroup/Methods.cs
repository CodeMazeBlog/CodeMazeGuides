using Bogus;

namespace GetFirstRecordInEachGroup;

public static class Methods
{
    public static List<Student> GetSampleStudents() =>
    [
        new() { Id = 1, FirstName = "Emma", LastName = "Stone", Class = 2, DateOfBirth = new(2010, 3, 14) },
        new() { Id = 2, FirstName = "Liam", LastName = "Brown", Class = 1, DateOfBirth = new(2011, 7, 2) },
        new() { Id = 3, FirstName = "Olivia", LastName = "Green", Class = 2, DateOfBirth = new(2010, 11, 30) },
        new() { Id = 4, FirstName = "Noah", LastName = "White", Class = 1, DateOfBirth = new(2011, 9, 21) },
        new() { Id = 5, FirstName = "Mia", LastName = "Black", Class = 1, DateOfBirth = new(2011, 9, 21) }
    ];

    public static List<Student> GenerateStudents(int count = 100_000) =>
        new Faker<Student>()
        .UseSeed(42)
        .UseDateTimeReference(new DateTime(2024, 1, 1))
        .RuleFor(m => m.Id, faker => faker.IndexFaker + 1)
        .RuleFor(m => m.FirstName, faker => faker.Person.FirstName)
        .RuleFor(m => m.LastName, faker => faker.Person.LastName)
        .RuleFor(m => m.DateOfBirth, faker => DateOnly.FromDateTime(faker.Person.DateOfBirth))
        .RuleFor(m => m.Class, faker => faker.PickRandom(Enumerable.Range(1, 10)))
        .Generate(count);

    public static List<Student> GetYoungestStudentInClassLinqGroupBy1(this List<Student> students)
        => students.GroupBy(m => m.Class, (key, g) => g.OrderByDescending(e => e.DateOfBirth).First())
        .ToList();

    public static List<Student> GetYoungestStudentInClassLinqGroupBy2(this List<Student> students)
        => students.GroupBy(m => m.Class).Select(g => g.OrderByDescending(e => e.DateOfBirth).First())
        .ToList();

    public static List<Student> GetYoungestStudentInClassLinqMaxBy(this List<Student> students)
        => students.GroupBy(m => m.Class).Select(g => g.MaxBy(e => e.DateOfBirth)!)
        .ToList();

    public static List<Student> GetFirstStudentInClassLinqDistinctBy(this List<Student> students)
        => students.DistinctBy(m => m.Class)
        .ToList();

    public static List<Student> GetYoungestStudentInClassLinqDistinctBy(this List<Student> students)
        => students.OrderByDescending(m => m.DateOfBirth)
        .DistinctBy(m => m.Class)
        .ToList();

    public static List<Student> GetYoungestStudentInClassLinqLookup(this List<Student> students)
        => students.ToLookup(m => m.Class).Select(g => g.OrderByDescending(e => e.DateOfBirth).First())
        .ToList();

    public static List<Student> GetYoungestStudentInClassLinqDictionary(this List<Student> students)
        => students.Select(m => m.Class).Distinct()
        .ToDictionary(m => m,
          m => students
          .Where(s => s.Class.Equals(m))
          .OrderByDescending(s => s.DateOfBirth).First())
        .Values
        .ToList();

    public static List<Student> GetYoungestStudentInClassIterativeDictionary(this List<Student> students)
    {
        var groupedStudents = new Dictionary<int, Student>();
        foreach (var student in students)
        {
            if (!groupedStudents.TryGetValue(student.Class, out var existingStudent) ||
                student.DateOfBirth > existingStudent.DateOfBirth)
            {
                groupedStudents[student.Class] = student;
            }
        }

        return groupedStudents.Values.ToList();
    }

    public static List<Student> GetYoungestStudentInClassLinqAggregateBy(this List<Student> students)
        => students.AggregateBy(
            m => m.Class,
            (Student?)null,
            (youngest, m) => youngest is null || m.DateOfBirth > youngest.DateOfBirth ? m : youngest)
        .Select(pair => pair.Value!)
        .ToList();

    public static List<Student> GetYoungestStudentInClassWithTieBreaker(this List<Student> students)
        => students.GroupBy(m => m.Class)
        .Select(g => g.OrderByDescending(e => e.DateOfBirth)
            .ThenBy(e => e.LastName)
            .ThenBy(e => e.Id)
            .First())
        .ToList();

    public static Dictionary<int, Student> GetYoungestStudentByClass(this List<Student> students)
        => students.GroupBy(m => m.Class)
        .ToDictionary(g => g.Key, g => g.MaxBy(e => e.DateOfBirth)!);
}
