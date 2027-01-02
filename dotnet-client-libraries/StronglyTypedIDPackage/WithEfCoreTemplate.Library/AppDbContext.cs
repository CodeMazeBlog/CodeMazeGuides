using Microsoft.EntityFrameworkCore;

namespace WithEfCoreTemplate.Library;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<UserId>().HaveConversion<UserId.EfCoreValueConverter>();
        configurationBuilder.Properties<CommentId>().HaveConversion<CommentId.EfCoreValueConverter>();
    }
}
