using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WithEfCoreTemplate.Library;

namespace Tests;

public class EfCoreTemplateTests
{
    [Fact]
    public async Task GivenEfCoreTemplate_WhenQueryingByStronglyTypedId_ThenEntityIsFound()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var userId = WithEfCoreTemplate.Library.UserId.New();

        await using (var context = new AppDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();
            context.Users.Add(new()
            {
                Id = userId,
                Name = "Ana",
                Comments = [new() { Id = WithEfCoreTemplate.Library.CommentId.New(), Text = "Hello" }]
            });
            await context.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var user = await context.Users
                .Include(user => user.Comments)
                .SingleAsync(user => user.Id == userId);

            Assert.Equal("Ana", user.Name);
            Assert.Equal(userId, Assert.Single(user.Comments!).UserId);
        }
    }
}
