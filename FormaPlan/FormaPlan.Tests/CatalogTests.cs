using FormaPlan.Domain;
using FormaPlan.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FormaPlan.Tests;

public class CatalogTests
{
    [Test]
    public async Task Search_FiltersByTitle_AndPaginates()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using var db = new FormaPlanDbContext(
            new DbContextOptionsBuilder<FormaPlanDbContext>()
                .UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        db.Courses.AddRange(
            new Course("SQL avancé"), new Course("Angular"),
            new Course("Optimiser SQL Server"));
        await db.SaveChangesAsync();

        var result = await CatalogQueries.SearchAsync(db, "sql", page: 2, pageSize: 1);

        Assert.That(result.Single().Title, Is.EqualTo("SQL avancé"));
    }
}