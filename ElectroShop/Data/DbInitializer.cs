using ElectroShop.Models;
using Microsoft.AspNetCore.Identity;

namespace ElectroShop.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Users.Any())
            {
                var hasher = new PasswordHasher<User>();

                var admin = new User
                {
                    FullName = "Администратор",
                    Email = "admin@electroshop.ru",
                    Role = "Admin"
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

                var user = new User
                {
                    FullName = "Иван Петров",
                    Email = "user@electroshop.ru",
                    Role = "User"
                };
                user.PasswordHash = hasher.HashPassword(user, "User123!");

                context.Users.AddRange(admin, user);
                context.SaveChanges();
            }

            if (!context.Categories.Any())
            {
                var smartphones = new Category { Name = "Смартфоны" };
                var laptops = new Category { Name = "Ноутбуки" };
                var audio = new Category { Name = "Аудиотехника" };
                var accessories = new Category { Name = "Аксессуары" };

                context.Categories.AddRange(smartphones, laptops, audio, accessories);
                context.SaveChanges();

                context.Products.AddRange(
                    new Product
                    {
                        Name = "Samsung Galaxy S24",
                        Description = "Флагманский смартфон с AMOLED-экраном 6.2\" и тройной камерой.",
                        Price = 74990,
                        StockQuantity = 12,
                        CategoryId = smartphones.Id,
                        ImageUrl = "https://placehold.co/400x300/1e293b/ffffff?text=Galaxy+S24"
                    },
                    new Product
                    {
                        Name = "Apple iPhone 15",
                        Description = "Смартфон с чипом A16 Bionic и разъёмом USB-C.",
                        Price = 82990,
                        StockQuantity = 8,
                        CategoryId = smartphones.Id,
                        ImageUrl = "https://placehold.co/400x300/1e293b/ffffff?text=iPhone+15"
                    },
                    new Product
                    {
                        Name = "ASUS VivoBook 15",
                        Description = "Лёгкий ноутбук для учёбы и работы, Intel Core i5, 16 ГБ ОЗУ, SSD 512 ГБ.",
                        Price = 61500,
                        StockQuantity = 6,
                        CategoryId = laptops.Id,
                        ImageUrl = "https://placehold.co/400x300/0f172a/ffffff?text=VivoBook+15"
                    },
                    new Product
                    {
                        Name = "Sony WH-1000XM5",
                        Description = "Беспроводные наушники с активным шумоподавлением.",
                        Price = 32990,
                        StockQuantity = 15,
                        CategoryId = audio.Id,
                        ImageUrl = "https://placehold.co/400x300/334155/ffffff?text=Sony+XM5"
                    },
                    new Product
                    {
                        Name = "Logitech MX Master 3S",
                        Description = "Эргономичная беспроводная мышь с тихими кликами.",
                        Price = 9990,
                        StockQuantity = 20,
                        CategoryId = accessories.Id,
                        ImageUrl = "https://placehold.co/400x300/475569/ffffff?text=MX+Master+3S"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}