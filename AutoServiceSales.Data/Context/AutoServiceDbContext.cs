using AutoServiceSales.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceSales.Data.Context;

public class AutoServiceDbContext:DbContext
{
    public AutoServiceDbContext(DbContextOptions<AutoServiceDbContext> options) : base(options)
    {
    }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    modelBuilder.Entity<Role>().HasData(new Role
        {
            Id = 1,
            Name = "Admin"
        });
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Name = "Admin",
            Surname = "User",
            IsActive = true,
            CreatedTime = new DateTime(2026, 3, 7, 17, 0, 0),
            Email = "admin@autoservicesales.com",
            UserName = "admin",
            Password = "admin123",
            RoleId = 1,
            PhoneNumber = "0850 850 85 08"
        });

        modelBuilder.Entity<Sale>().HasOne(s=>s.Customer)
            .WithMany()
            .HasForeignKey(s=>s.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>().HasOne(s=>s.Car)
            .WithMany()
            .HasForeignKey(s=>s.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Customer>().HasOne(c=>c.Car)
            .WithMany()
            .HasForeignKey(c=>c.CarId)
            .OnDelete(DeleteBehavior.SetNull);

         modelBuilder.Entity<Service>().HasOne(s=>s.Car)
            .WithMany()
            .HasForeignKey(s=>s.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);

    }

}
