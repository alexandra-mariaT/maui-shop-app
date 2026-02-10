using Shop.Data.Entities;
using Shop.Data.Helpers;

namespace Shop.Data
{
    public static class DataSeeder
    {
        public static void Seed(ShopDbContext context)
        {
            SeedCategories(context);
            SeedProducts(context);
            SeedTestUser(context);
        }

        private static void SeedCategories(ShopDbContext context)
        {
            if (context.Categories.Any())
                return;

            var categories = new List<Category>
            {
                new Category { Name = "Electronics" },
                new Category { Name = "Clothing" },
                new Category { Name = "Food & Beverages" },
                new Category { Name = "Books" },
                new Category { Name = "Home & Garden" }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();
        }

        private static void SeedProducts(ShopDbContext context)
        {
            if (context.Products.Any())
                return;

            var electronics = context.Categories.FirstOrDefault(c => c.Name == "Electronics");
            var clothing = context.Categories.FirstOrDefault(c => c.Name == "Clothing");
            var food = context.Categories.FirstOrDefault(c => c.Name == "Food & Beverages");
            var books = context.Categories.FirstOrDefault(c => c.Name == "Books");
            var homeGarden = context.Categories.FirstOrDefault(c => c.Name == "Home & Garden");

            var products = new List<Product>
            {
                // Electronics
                new Product { Name = "Laptop", Price = 999.99m, Stock = 15, CategoryId = electronics?.Id },
                new Product { Name = "Wireless Mouse", Price = 29.99m, Stock = 50, CategoryId = electronics?.Id },
                new Product { Name = "USB-C Cable", Price = 14.99m, Stock = 100, CategoryId = electronics?.Id },
                
                // Clothing
                new Product { Name = "Summer T-Shirt", Price = 19.99m, Stock = 60, CategoryId = clothing?.Id },
                new Product { Name = "Black Jeans", Price = 49.99m, Stock = 40, CategoryId = clothing?.Id },
                new Product { Name = "Winter Jacket", Price = 129.99m, Stock = 25, CategoryId = clothing?.Id },
                
                // Food & Beverages
                new Product { Name = "Coffee Beans (1kg)", Price = 12.99m, Stock = 80, CategoryId = food?.Id },
                new Product { Name = "Dark Chocolate", Price = 5.99m, Stock = 120, CategoryId = food?.Id },
                new Product { Name = "Olive Oil (500ml)", Price = 8.99m, Stock = 70, CategoryId = food?.Id },
                
                // Books
                new Product { Name = "The Pragmatic Programmer", Price = 49.99m, Stock = 30, CategoryId = books?.Id },
                new Product { Name = "Clean Code", Price = 44.99m, Stock = 35, CategoryId = books?.Id },
                
                // Home & Garden
                new Product { Name = "Potted Plant", Price = 24.99m, Stock = 45, CategoryId = homeGarden?.Id },
                new Product { Name = "LED Desk Lamp", Price = 39.99m, Stock = 55, CategoryId = homeGarden?.Id }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }

        private static void SeedTestUser(ShopDbContext context)
        {
            if (context.Users.Any(u => u.Username == "testuser"))
                return;

            PasswordHash.CreatePasswordHash("test123!", out string hash, out string salt);
            var testUser = new User
            {
                Username = "testuser",
                FullName = "Test User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "User",
                IsActive = true
            };

            context.Users.Add(testUser);
            context.SaveChanges();
        }
    }
}
