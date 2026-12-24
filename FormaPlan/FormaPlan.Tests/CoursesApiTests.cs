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
using NUnit.Framework;


namespace FormaPlan.Tests;

public class CoursesApiTests
{
    [Test]
    public async Task Get_ReturnsMatchingCourses()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using var root = new WebApplicationFactory<Program>();
        var factory = root.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
        {
            s.RemoveAll<DbContextOptions<FormaPlanDbContext>>();
            s.RemoveAll<IDbContextOptionsConfiguration<FormaPlanDbContext>>();
            s.AddDbContext<FormaPlanDbContext>(o => o.UseSqlite(connection));
        }));

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FormaPlanDbContext>();
            db.Database.EnsureCreated();
            db.Courses.AddRange(new Course("SQL avancé"), new Course("Angular"));
            db.SaveChanges();
        }

        var courses = await factory.CreateClient()
            .GetFromJsonAsync<List<CourseResult>>("/api/courses?term=sql");

        Assert.That(courses!.Single().Title, Is.EqualTo("SQL avancé"));
    }

    private record CourseResult(int Id, string Title);
}
