using FormaPlan.Domain;
using Microsoft.EntityFrameworkCore;

namespace FormaPlan.Infrastructure
{
    public class FormaPlanDbContext(DbContextOptions<FormaPlanDbContext> options)
     : DbContext(options)
    {
        public DbSet<Session> Sessions => Set<Session>();

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<Session>().HasMany(s => s.Enrollments).WithOne();
    }
}