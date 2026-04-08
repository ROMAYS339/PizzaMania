using Microsoft.EntityFrameworkCore;
using PizzaMania.Models;

namespace PizzaMania.Data
{
    public class PizzaDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Pizza> Pizzas { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<PizzaIngredient> PizzaIngredients { get; set; }
        public DbSet<Extra> Extras { get; set; }
        public DbSet<CustomPizza> CustomPizzas { get; set; }
        public DbSet<CustomPizzaIngredient> CustomPizzaIngredients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderIngredient> OrderIngredients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=PizzaMania;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PizzaIngredient>().HasKey(pi => new { pi.PizzaId, pi.IngredientId });
            modelBuilder.Entity<CustomPizzaIngredient>().HasKey(cpi => new { cpi.CustomPizzaId, cpi.IngredientId });

            modelBuilder.Entity<User>().HasCheckConstraint("CK_User_Role", "Role IN ('Admin', 'Client')");
            modelBuilder.Entity<Order>().HasCheckConstraint("CK_Order_Status", "Status IN ('New', 'Completed', 'Cancelled')");

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public void EnsurePopulated()
        {
            if (!Users.Any(u => u.Role == "Admin"))
            {
                Users.Add(new User
                {
                    Name = "admin",
                    Phone = "0000000000",
                    PasswordHash = "admin",  // ВРЕМЕННО: открытый пароль
                    Role = "Admin",
                    RegistrationDate = DateTime.Now
                });
                SaveChanges();
            }

            if (!Ingredients.Any())
            {
                Ingredients.AddRange(
                    new Ingredient { Name = "Тесто", Stock = 10000, Unit = "г" },
                    new Ingredient { Name = "Томатный соус", Stock = 5000, Unit = "мл" },
                    new Ingredient { Name = "Сыр моцарелла", Stock = 8000, Unit = "г" },
                    new Ingredient { Name = "Пепперони", Stock = 3000, Unit = "г" },
                    new Ingredient { Name = "Ветчина", Stock = 2500, Unit = "г" },
                    new Ingredient { Name = "Шампиньоны", Stock = 2000, Unit = "г" }
                );
                SaveChanges();
            }

            if (!Pizzas.Any())
            {
                Pizzas.AddRange(
                    new Pizza { Name = "Маргарита", Price = 450 },
                    new Pizza { Name = "Пепперони", Price = 550 },
                    new Pizza { Name = "Гавайская", Price = 600 },
                    new Pizza { Name = "Четыре сыра", Price = 650 },
                    new Pizza { Name = "Мясная", Price = 700 }
                );
                SaveChanges();

                var margherita = Pizzas.First(p => p.Name == "Маргарита");
                var pepperoni = Pizzas.First(p => p.Name == "Пепперони");
                var ingredients = Ingredients.ToList();

                PizzaIngredients.AddRange(
                    new PizzaIngredient { PizzaId = margherita.Id, IngredientId = ingredients.First(i => i.Name == "Тесто").Id, Quantity = 200 },
                    new PizzaIngredient { PizzaId = margherita.Id, IngredientId = ingredients.First(i => i.Name == "Томатный соус").Id, Quantity = 50 },
                    new PizzaIngredient { PizzaId = margherita.Id, IngredientId = ingredients.First(i => i.Name == "Сыр моцарелла").Id, Quantity = 100 },
                    new PizzaIngredient { PizzaId = pepperoni.Id, IngredientId = ingredients.First(i => i.Name == "Тесто").Id, Quantity = 200 },
                    new PizzaIngredient { PizzaId = pepperoni.Id, IngredientId = ingredients.First(i => i.Name == "Томатный соус").Id, Quantity = 50 },
                    new PizzaIngredient { PizzaId = pepperoni.Id, IngredientId = ingredients.First(i => i.Name == "Сыр моцарелла").Id, Quantity = 100 },
                    new PizzaIngredient { PizzaId = pepperoni.Id, IngredientId = ingredients.First(i => i.Name == "Пепперони").Id, Quantity = 80 }
                );
                SaveChanges();
            }

            if (!Extras.Any())
            {
                Extras.AddRange(
                    new Extra { Name = "Кола 0.5л", Price = 100 },
                    new Extra { Name = "Сырный соус", Price = 50 },
                    new Extra { Name = "Картофель фри", Price = 150 },
                    new Extra { Name = "Чесночные палочки", Price = 120 }
                );
                SaveChanges();
            }
        }
    }
}