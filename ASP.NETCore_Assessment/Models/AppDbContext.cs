
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCore_Assessment.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
        public DbSet<Doctor> Doctors { get; set; }
    }
}
