using FormaPlan.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FormaPlan.Infrastructure
{
    public static class CatalogQueries
    {
        public static Task<List<Course>> SearchAsync(
            FormaPlanDbContext db, string term, int page, int pageSize) =>
             db.Courses
                .Where(c => EF.Functions.Like(c.Title, $"%{term}%"))
                .OrderBy(c => c.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
    }
}
