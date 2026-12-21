namespace ShopMaster;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Stock { get; set; }
}

public class Program
{
    // Task 01: Func<Product, bool> is used because the filter takes a Product and returns true/false,
    // so one method can accept any search condition without being modified.
    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new();
        foreach (Product product in products)
        {
            if (filter(product))
            {
                result.Add(product);
            }
        }
        return result;
    }

    // Task 3.1: Action<Product> is used because the caller only performs an action (printing) on each product and returns nothing.
    static void PrintReport(List<Product> products, Action<Product> printAction)
    {
        foreach (Product product in products)
        {
            printAction(product);
        }
    }

    // Task 3.2: Func<Product, TResult> is used because each product is transformed into a new value that must be returned.
    static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
    {
        List<TResult> result = new();
        foreach (Product product in products)
        {
            result.Add(transformer(product));
        }
        return result;
    }

    // Task 3.3: Predicate<Product> is used because it is a built-in delegate that represents a condition (Product => bool).
    static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new();
        foreach (Product product in products)
        {
            if (condition(product))
            {
                result.Add(product);
            }
        }
        return result;
    }

    static void PrintProducts(List<Product> products)
    {
        foreach (Product p in products)
        {
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }
    }

    public static void Main()
    {
        List<Product> catalog = new()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
        };

        Console.WriteLine("--- Electronics ---");
        PrintProducts(SearchProducts(catalog, p => p.Category == "Electronics"));

        Console.WriteLine();
        Console.WriteLine("--- Under $50 ---");
        PrintProducts(SearchProducts(catalog, p => p.Price < 50));

        Console.WriteLine();
        Console.WriteLine("--- In Stock ---");
        PrintProducts(SearchProducts(catalog, p => p.Stock > 0));

        Console.WriteLine();
        Console.WriteLine("--- Clothing Under $100 ---");
        PrintProducts(SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));

        Console.WriteLine();
        Console.WriteLine("--- Short Report ---");
        PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

        Console.WriteLine();
        Console.WriteLine("--- Detailed Report ---");
        PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        Console.WriteLine();
        Console.WriteLine("--- Summary List ---");
        List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
        foreach (string summary in summaries)
        {
            Console.WriteLine(summary);
        }

        Console.WriteLine();
        Console.WriteLine("--- Price Labels ---");
        List<string> labels = TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
        foreach (string label in labels)
        {
            Console.WriteLine(label);
        }

        Console.WriteLine();
        Console.WriteLine("--- Low-Stock Alert ---");
        List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
        foreach (Product p in lowStock)
        {
            Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }
    }
}