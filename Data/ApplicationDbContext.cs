using System;
using Fusion_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fusion_API.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
  public ApplicationDbContext(DbContextOptions options) : base(options)
  {

  }

  public DbSet<MenuItems> MenuItems { get; set; }
  public DbSet<OrderHeader> OrderHeaders { get; set; }
  public DbSet<OrderDetail> OrderDetails { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.Entity<MenuItems>().HasData(
      new MenuItems { Id = 1, Name = "Tomato Soup", Description = "Classic tomato soup with herbs", Category = "Appetizer", SpecialTag = "Hot", Price = 5.5, Image = "images/sweet rolls.jpg" },
      new MenuItems { Id = 2, Name = "Caesar Salad", Description = "Fresh lettuce with Caesar dressing", Category = "Appetizer", SpecialTag = "", Price = 6.0, Image = "images/hakka noodles.jpg" },
      new MenuItems { Id = 3, Name = "Samosa", Description = "Crispy potato-filled pastry", Category = "Appetizer", SpecialTag = "Spicy", Price = 3.5, Image = "images/idli" },
      new MenuItems { Id = 4, Name = "Chicken Noodles", Description = "Stir-fried noodles with chicken", Category = "Main Course", SpecialTag = "Chef Special", Price = 9.5, Image = "images/malai kofta.jpg" },
      new MenuItems { Id = 5, Name = "Grilled Fish", Description = "Fresh fish grilled with spices", Category = "Main Course", SpecialTag = "", Price = 12.0, Image = "images/paneer pizza.jpg" },
      new MenuItems { Id = 6, Name = "Margherita Pizza", Description = "Classic pizza with mozzarella & tomato", Category = "Main Course", SpecialTag = "", Price = 8.5, Image = "images/paneer tikka.jpg" },
      new MenuItems { Id = 7, Name = "Chocolate Cake", Description = "Rich chocolate dessert", Category = "Dessert", SpecialTag = "Sweet", Price = 4.0, Image = "images/pani puri.jpg" },
      new MenuItems { Id = 8, Name = "Ice Cream Sundae", Description = "Vanilla ice cream with chocolate sauce", Category = "Dessert", SpecialTag = "", Price = 3.5, Image = "images/rasmalai.jpg" },
      new MenuItems { Id = 9, Name = "Fruit Salad", Description = "Mixed fresh fruits", Category = "Dessert", SpecialTag = "Healthy", Price = 3.0, Image = "images/spring roll.jpg" }
    );
  }
}
