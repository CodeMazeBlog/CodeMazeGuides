using Microsoft.EntityFrameworkCore;

namespace GetFirstRecordInEachGroup;

public class SchoolContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:");
}
