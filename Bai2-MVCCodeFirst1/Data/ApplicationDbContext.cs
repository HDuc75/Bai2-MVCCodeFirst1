


using Bai2_MVCCodeFirst1.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai2_MVCCodeFirst1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<Product>().ToTable("Products");

            // base.OnModelCreating(modelBuilder);
            // Tùy chỉnh bảng, ràng buộc nếu cần
        }
    }
}
