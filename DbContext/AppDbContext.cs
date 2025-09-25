using Microsoft.EntityFrameworkCore;

namespace Whiteweb6.Data   // <-- changed from DbContext to Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Whiteweb6.Models.EmpDetail> EmpDetails { get; set; }
    }
}
