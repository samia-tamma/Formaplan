using System.Net;
using System.Net.Http.Json;
using FormaPlan.Domain;
using FormaPlan.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FormaPlan.Tests;

public class ApiTests
{
    [Test]
    public async Task Enroll_Twice_ReturnsConflict()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using var root = new WebApplicationFactory<Program>();
        using var factory = root.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
        {
            s.RemoveAll<DbContextOptions<FormaPlanDbContext>>();
            s.RemoveAll<IDbContextOptionsConfiguration<FormaPlanDbContext>>();
            s.AddDbContext<FormaPlanDbContext>(o => o.UseSqlite(connection));
        }));

        var session = new Session(capacity: 5);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FormaPlanDbContext>();
            db.Database.EnsureCreated();
            db.Sessions.Add(session);
            db.SaveChanges();
        }

        var client = factory.CreateClient();
        var url = $"/api/sessions/{session.Id}/enrollments";
        var body = new { email = "alice@example.com" };

        var first = await client.PostAsJsonAsync(url, body);
        var second = await client.PostAsJsonAsync(url, body);

        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }
}
