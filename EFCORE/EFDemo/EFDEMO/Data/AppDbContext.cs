using Microsoft.EntityFrameworkCore;
using EFDEMO.Models;

namespace EFDEMO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<Employee> Employees { get;  set; }
    }

}
