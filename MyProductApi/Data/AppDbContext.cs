using Microsoft.EntityFrameworkCore;
using MyProductApi.Models;
namespace MyProductApi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):
            base(options){ }
        public DbSet<Product> Products { get; set; }
    }
}
