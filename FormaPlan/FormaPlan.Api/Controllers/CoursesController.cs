using FormaPlan.Domain;
using FormaPlan.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace FormaPlan.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(FormaPlanDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<Course>> Search(string term = "", int page = 1, int pageSize = 10) =>
        CatalogQueries.SearchAsync(db, term, Math.Max(page, 1), Math.Clamp(pageSize, 1, 50));
}