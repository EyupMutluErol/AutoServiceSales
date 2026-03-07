using AutoServiceSales.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceSales.Data.Context;

public class AutoServiceDbContext:DbContext
{
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Customer> Customer { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<User> Users { get; set; }

   


}
