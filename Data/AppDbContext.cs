using Microsoft.EntityFrameworkCore;
using MyN_TierCRUD.Models;

namespace MyN_TierCRUD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Products> products { get; set; }
    }
}
