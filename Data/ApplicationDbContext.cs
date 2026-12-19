using Microsoft.EntityFrameworkCore;

namespace E_Ticaret.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Model sınıflarını oluşturduğumuzda DbSet satırları buraya eklenecek:
        // public DbSet<Category> Categories { get; set; }
        // public DbSet<Product> Products { get; set; }
        // public DbSet<Slider> Sliders { get; set; }
        // public DbSet<Coupon> Coupons { get; set; }
        // public DbSet<Order> Orders { get; set; }
        // public DbSet<OrderItem> OrderItems { get; set; }
    }
}