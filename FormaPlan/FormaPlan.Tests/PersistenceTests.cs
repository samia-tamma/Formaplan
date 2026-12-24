using FormaPlan.Domain;
using FormaPlan.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FormaPlan.Tests;

public class PersistenceTests
{
    [Test]
    public async Task Enrollments_AreStillKnown_AfterReload()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<FormaPlanDbContext>()
            .UseSqlite(connection).Options;

        using (var db = new FormaPlanDbContext(options))
        {
            db.Database.EnsureCreated();
            var session = new Session(capacity: 5);
            session.Enroll("alice@example.com");
            db.Sessions.Add(session);
            await db.SaveChangesAsync();
        }

        using var newDb = new FormaPlanDbContext(options);
        var loaded = await newDb.Sessions
            .Include(s => s.Enrollments).SingleAsync();

        Assert.Throws<InvalidOperationException>(
            () => loaded.Enroll("Alice@example.com"));
    }
}
