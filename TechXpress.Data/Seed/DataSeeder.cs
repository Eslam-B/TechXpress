
using Microsoft.EntityFrameworkCore;
using TechXpress.Data.Entities;

namespace TechXpress.Data.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // إضافة التصنيفات إذا لم تكن موجودة
            string[] categoryNames =
            {
                "Laptops",
                "Smartphones",
                "Accessories",
                "Electronics"
            };

            foreach (var name in categoryNames)
            {
                if (!await context.Categories.AnyAsync(c => c.Name == name))
                {
                    context.Categories.Add(new Category
                    {
                        Name = name,
                        Description = name + " products"
                    });
                }
            }

            await context.SaveChangesAsync();

            // إضافة المنتجات التجريبية وربط كل منتج بتصنيفه
            var products = new List<Product>
            {
                // Laptops
                new Product
                {
                    Name = "Dell Latitude 5520",
                    Description = "Professional business laptop",
                    Price = 15000,
                    StockQuantity = 10,
                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853",
                    CategoryId = await GetCategoryId(context, "Laptops")
                },
                new Product
                {
                    Name = "HP Pavilion 15",
                    Description = "Laptop for work and entertainment",
                    Price = 18000,
                    StockQuantity = 8,
                    ImageUrl = "https://images.unsplash.com/photo-1588872657578-7efd1f1555ed",
                    CategoryId = await GetCategoryId(context, "Laptops")
                },
                new Product
                {
                    Name = "Lenovo IdeaPad 5",
                    Description = "Modern laptop for everyday use",
                    Price = 16500,
                    StockQuantity = 7,
                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853",
                    CategoryId = await GetCategoryId(context, "Laptops")
                },

                // Smartphones
                new Product
                {
                    Name = "Samsung Galaxy S25",
                    Description = "Modern Samsung smartphone",
                    Price = 35000,
                    StockQuantity = 12,
                    ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9",
                    CategoryId = await GetCategoryId(context, "Smartphones")
                },
                new Product
                {
                    Name = "iPhone 16",
                    Description = "Apple smartphone",
                    Price = 45000,
                    StockQuantity = 9,
                    ImageUrl = "https://images.unsplash.com/photo-1592899677977-9c10ca588bbd",
                    CategoryId = await GetCategoryId(context, "Smartphones")
                },
                new Product
                {
                    Name = "Xiaomi Redmi Note",
                    Description = "Affordable Android smartphone",
                    Price = 12000,
                    StockQuantity = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1598327105666-5b89351aff97",
                    CategoryId = await GetCategoryId(context, "Smartphones")
                },

                // Accessories
                new Product
                {
                    Name = "Sony Wireless Headphones",
                    Description = "Wireless headphones with clear sound",
                    Price = 4500,
                    StockQuantity = 20,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e",
                    CategoryId = await GetCategoryId(context, "Accessories")
                },
                new Product
                {
                    Name = "Logitech Wireless Mouse",
                    Description = "Comfortable wireless computer mouse",
                    Price = 900,
                    StockQuantity = 25,
                    ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db",
                    CategoryId = await GetCategoryId(context, "Accessories")
                },
                new Product
                {
                    Name = "Mechanical Keyboard",
                    Description = "Mechanical keyboard for productivity",
                    Price = 2200,
                    StockQuantity = 14,
                    ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3",
                    CategoryId = await GetCategoryId(context, "Accessories")
                },

                // Electronics
                new Product
                {
                    Name = "Samsung  monitor 27 inch",
                    Description = "High quality computer monitor",
                    Price = 8500,
                    StockQuantity = 6,
                    ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf",
                    CategoryId = await GetCategoryId(context, "Electronics")
                },
                new Product
                {
                    Name = "JBL Bluetooth Speaker",
                    Description = "Portable Bluetooth speaker",
                    Price = 2800,
                    StockQuantity = 11,
                    ImageUrl = "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1",
                    CategoryId = await GetCategoryId(context, "Electronics")
                },
                new Product
                {
                    Name = "Canon Digital Camera",
                    Description = "Digital camera for photography",
                    Price = 22000,
                    StockQuantity = 5,
                    ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32",
                    CategoryId = await GetCategoryId(context, "Electronics")
                }
            };

            foreach (var product in products)
            {
                if (!await context.Products.AnyAsync(p => p.Name == product.Name))
                {
                    context.Products.Add(product);
                }
            }

            await context.SaveChangesAsync();
        }

        // الحصول على رقم التصنيف لربط المنتج به
        private static async Task<int> GetCategoryId(
            ApplicationDbContext context, string categoryName)
        {
            var category = await context.Categories
                .FirstAsync(c => c.Name == categoryName);

            return category.Id;
        }
    }
}
