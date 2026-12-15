using Lab7.Models;

namespace Lab7;

internal class Program
{
    static void Main(string[] args)
    {
        using AppDbContext db = new AppDbContext();
        db.Database.EnsureCreated();

        // Create
        Category electronics = new Category { Name = "Электроника" };
        Category mobile = new Category { Name = "Мобильные устройства" };

        db.Categories.AddRange(electronics, mobile);
        db.SaveChanges();

        Product phone = new Product
        {
            Name = "Телефон",
            Price = 30000,
            CategoryId = electronics.Id
        };

        Product laptop = new Product
        {
            Name = "Ноутбук",
            Price = 70000,
            CategoryId = electronics.Id
        };

        Product tablet = new Product
        {
            Name = "Планшет",
            Price = 15000,
            CategoryId = mobile.Id
        };

        db.Products.AddRange(phone, laptop, tablet);
        db.SaveChanges();
        Console.WriteLine("Категории и продукты созданы");

        // Read
        Console.WriteLine("\nПродукты категории Электроника:");
        List<Product> products = db.Products
            .Where(p => p.CategoryId == electronics.Id)
            .OrderBy(p => p.Id)
            .ToList();

        foreach (Product product in products)
        {
            Console.WriteLine($"{product.Name}: {product.Price}");
        }

        // Update
        phone.CategoryId = mobile.Id;
        db.SaveChanges();
        Console.WriteLine("\nКатегория телефона изменена на Мобильные устройства");

        // Delete
        db.ChangeTracker.Clear();
        Category category = db.Categories.Find(electronics.Id)!;
        db.Categories.Remove(category);
        db.SaveChanges();
        Console.WriteLine("\nКатегория Электроника удалена");

        Console.WriteLine("Продуктов в удалённой категории: " +
            db.Products.Count(p => p.CategoryId == electronics.Id));

        Console.WriteLine("Ноутбук существует: " +
            db.Products.Any(p => p.Id == laptop.Id));
        Console.WriteLine("Телефон существует: " +
            db.Products.Any(p => p.Id == phone.Id));

        Console.WriteLine("\nПродукты категории Мобильные устройства:");
        foreach (Product product in db.Products
            .Where(p => p.CategoryId == mobile.Id).OrderBy(p => p.Id))
        {
            Console.WriteLine(product.Name);
        }
    }
}
