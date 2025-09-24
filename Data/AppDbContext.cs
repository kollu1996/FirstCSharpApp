
using Microsoft.EntityFrameworkCore;
using Sample.Model;
using System.Collections.Generic;

namespace Sample.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Person> Person => Set<Person>();
    }
}
