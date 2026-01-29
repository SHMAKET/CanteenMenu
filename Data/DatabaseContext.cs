using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class DatabaseContext : DbContext
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDish> OrderDishes => Set<OrderDish>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Employees
        model.Entity<Employee>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.PersonnelNumber).IsUnique();
            e.Property(x => x.PersonnelNumber).HasMaxLength(16);
            e.Property(x => x.FullName).HasMaxLength(64);
        });
        
        //Menu
        model.Entity<Menu>(m =>
        {
            m.HasKey(x => x.Id);
            m.HasIndex(x => x.MenuDate).IsUnique();
        });
        
        // Dishes
        model.Entity<Dish>(d =>
        {
            d.HasKey(x => x.Id);
            d.Property(x => x.Name).HasMaxLength(256);
            d.Property(x => x.Price).HasPrecision(8, 2);

            d.HasOne(x => x.Menu)
                .WithMany(x => x.Dishes)
                .HasForeignKey(x => x.MenuId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Orders
        model.Entity<Order>(o =>
        {
            o.HasKey(x => x.Id);
            o.Property(x => x.PriceFixed).HasPrecision(8, 2);

            o.HasIndex(x => new { x.EmployeeId, x.MenuId }).IsUnique();

            o.HasOne(x => x.Employee)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.EmployeeId);

            o.HasOne(x => x.Menu)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.MenuId);
        });
        
        // OrderDishes (composite key)
        model.Entity<OrderDish>(od =>
        {
            od.HasKey(x => new { x.OrderId, x.DishId });

            od.HasOne(x => x.Order)
                .WithMany(x => x.OrderDishes)
                .HasForeignKey(x => x.OrderId);

            od.HasOne(x => x.Dish)
                .WithMany(x => x.OrderDishes)
                .HasForeignKey(x => x.DishId);
        });
    }
}