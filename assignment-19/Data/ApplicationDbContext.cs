
using Microsoft.EntityFrameworkCore;
using assignment_19.Models;

namespace assignment_19.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }

        // optionally override OnModelCreating(...) here
    }
}
