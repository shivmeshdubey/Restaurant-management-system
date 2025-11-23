using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TequilasRestaurant.Models;

namespace TequilasRestaurant.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<ProductIngredient> ProductIngredients { get; set; }
        public DbSet<OrderItem>OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite key for ProductIngredient
            modelBuilder.Entity<ProductIngredient>()
                .HasKey(pi => new { pi.ProductId, pi.IngredientId });
            // Configure relationships

            modelBuilder.Entity<ProductIngredient>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductIngredients)
                .HasForeignKey(pi => pi.ProductId);
            modelBuilder.Entity<ProductIngredient>()
                .HasOne(pi => pi.Ingredient)
                .WithMany(i => i.ProductIngredients)
                .HasForeignKey(pi => pi.IngredientId);

            //Seed data...
            modelBuilder.Entity<Category>().HasData(
                    new Category { CategoryId = 1, Name = "Appetizers" },
                    new Category { CategoryId = 2, Name = "Main Courses" },
                    new Category { CategoryId = 3, Name = "Desserts" },
                    new Category { CategoryId = 4, Name = "Beverages" },
                    new Category { CategoryId = 5, Name = "Sid Dish" }
                );

            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { IngredientId = 1, Name = "Chicken" },
                new Ingredient { IngredientId = 2, Name = "Samosa" },
                new Ingredient { IngredientId = 3, Name = "Fish" },
                new Ingredient { IngredientId = 4, Name = "Vegetables" },
                new Ingredient { IngredientId = 5, Name = "Cheese" },
                new Ingredient { IngredientId = 6, Name = "Rice" },
                new Ingredient { IngredientId = 7, Name = "Beans" },
                new Ingredient { IngredientId = 8, Name = "Tortillas" },
                new Ingredient { IngredientId = 9, Name = "Salsa" },
                new Ingredient { IngredientId = 10, Name = "Guacamole" },
                new Ingredient { IngredientId = 11, Name = "Sour Cream" },
                new Ingredient { IngredientId = 12, Name = "Spices" },
                new Ingredient { IngredientId = 13, Name = "Tomato" }
                );

            modelBuilder.Entity<Product>().HasData(
                new Product 
                { 
                    productId = 1,
                    Name = "Chicken Tacos",
                    Description = "Delicious chicken tacos with fresh ingredients.", 
                    Price = 9.99m,
                    Stock = 50, 
                    CategoryId = 2 
                },
                new Product 
                { 
                    productId = 2, 
                    Name = "Vegetable Samosa", 
                    Description = "Crispy vegetable samosas served with chutney.", 
                    Price = 5.99m, 
                    Stock = 30, 
                    CategoryId = 1 
                },
                new Product 
                { 
                    productId = 3, 
                    Name = "Fish Tacos", 
                    Description = "Tasty fish tacos with a zesty sauce.", 
                    Price = 10.99m, 
                    Stock = 40, 
                    CategoryId = 2 
                },
                new Product 
                { 
                    productId = 4, 
                    Name = "Cheese Quesadilla", 
                    Description = "Melted cheese quesadilla with a side of salsa.", 
                    Price = 7.99m, 
                    Stock = 25, 
                    CategoryId = 2 
                },
                new Product 
                { 
                    productId = 5, 
                    Name = "Guacamole Dip", 
                    Description = "Fresh guacamole served with tortilla chips.", 
                    Price = 6.99m, 
                    Stock = 20, 
                    CategoryId = 4 
                },
                new Product 
                { 
                    productId = 6,
                    Name = "Chicken Enchiladas", 
                    Description = "Savory chicken enchiladas topped with cheese.", 
                    Price = 11.99m, 
                    Stock = 35, 
                    CategoryId = 2 
                },
                new Product 
                { 
                    productId = 7, 
                    Name = "Vegetable Burrito", 
                    Description = "Hearty vegetable burrito with rice and beans.", 
                    Price = 8.99m, 
                    Stock = 45, 
                    CategoryId = 2 
                },
                new Product 
                { 
                    productId = 8, 
                    Name = "Salsa Verde", 
                    Description = "Spicy salsa verde made with fresh tomatillos.", 
                    Price = 4.99m, 
                    Stock = 15, 
                    CategoryId = 4 
                },
                new Product 
                { 
                    productId = 9, 
                    Name = "Chicken Quesadilla", 
                    Description = "Grilled chicken quesadilla with melted cheese.", 
                    Price = 8.99m, 
                    Stock = 30, 
                    CategoryId = 2 
                },
                new Product 
                { 
                    productId = 10,
                    Name = "Vegetable Fajitas",
                    Description = "Sizzling vegetable fajitas served with tortillas.",
                    Price = 9.99m, 
                    Stock = 20, 
                    CategoryId = 2 
                },
                new Product 
                {
                    productId = 11, 
                    Name = "Churros", 
                    Description = "Delicious churros dusted with cinnamon sugar.", 
                    Price = 4.99m, 
                    Stock = 25,
                    CategoryId = 3
                },
                new Product 
                { 
                    productId = 12,
                    Name = "Flan", 
                    Description = "Creamy caramel flan for dessert.",
                    Price = 3.99m,
                    Stock = 30,
                    CategoryId = 3
                },
                new Product
                { 
                    productId = 13, 
                    Name = "Horchata", 
                    Description = "Refreshing horchata drink made with rice and cinnamon.",
                    Price = 2.99m,
                    Stock = 50,
                    CategoryId = 4 
                }
                );
            modelBuilder.Entity<ProductIngredient>().HasData(
                new ProductIngredient { ProductId = 1, IngredientId = 1 }, // Chicken Tacos - Chicken
                new ProductIngredient { ProductId = 1, IngredientId = 8 }, // Chicken Tacos - Tortillas
                new ProductIngredient { ProductId = 2, IngredientId = 4 }, // Vegetable Samosa - Vegetables
                new ProductIngredient { ProductId = 2, IngredientId = 2 }, // Vegetable Samosa - Samosa
                new ProductIngredient { ProductId = 3, IngredientId = 3 }, // Fish Tacos - Fish
                new ProductIngredient { ProductId = 3, IngredientId = 8 }, // Fish Tacos - Tortillas
                new ProductIngredient { ProductId = 4, IngredientId = 5 }, // Cheese Quesadilla - Cheese
                new ProductIngredient { ProductId = 4, IngredientId = 8 }, // Cheese Quesadilla - Tortillas
                new ProductIngredient { ProductId = 5, IngredientId = 10 }, // Guacamole Dip - Guacamole
                new ProductIngredient { ProductId = 5, IngredientId = 8 }, // Guacamole Dip - Tortillas
                new ProductIngredient { ProductId = 6, IngredientId = 1 }, // Chicken Enchiladas - Chicken
                new ProductIngredient { ProductId = 6, IngredientId = 8 }, // Chicken Enchiladas - Tortillas
                new ProductIngredient { ProductId = 7, IngredientId = 4 }, // Vegetable Burrito - Vegetables
                new ProductIngredient { ProductId = 7, IngredientId = 6 }, // Vegetable Burrito - Rice
                new ProductIngredient { ProductId = 7, IngredientId = 7 }, // Vegetable Burrito - Beans
                new ProductIngredient { ProductId = 8, IngredientId = 9 }, // Salsa Verde - Salsa
                new ProductIngredient { ProductId = 9, IngredientId = 1 }, // Chicken Quesadilla - Chicken
                new ProductIngredient { ProductId = 9, IngredientId = 5 }, // Chicken Quesadilla - Cheese
                new ProductIngredient { ProductId = 9, IngredientId = 8 }, // Chicken Quesadilla - Tortillas
                new ProductIngredient { ProductId = 10, IngredientId = 4 }, // Vegetable Fajitas - Vegetables
                new ProductIngredient { ProductId = 10, IngredientId = 8 }, // Vegetable Fajitas - Tortillas
                new ProductIngredient { ProductId = 11, IngredientId = 2 }, // Churros - Samosa
                new ProductIngredient { ProductId = 11, IngredientId = 12 }, // Churros - Spices
                new ProductIngredient { ProductId = 12, IngredientId = 13 }, // Flan - Tomato
                new ProductIngredient { ProductId = 12, IngredientId = 5 }, // Flan - Cheese
                new ProductIngredient { ProductId = 13, IngredientId = 6 } ,// Horchata - Rice
                new ProductIngredient { ProductId = 13, IngredientId = 12 } // Horchata - Spices
                );


        }
    }
}
