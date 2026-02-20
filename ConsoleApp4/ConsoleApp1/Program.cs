using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

internal partial class Program
{
    static void Main(string[] args)
    {
        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        string[] words = File.ReadAllLines("dictionary_english.txt");

        // =========================
        // LINQ - Element Operators
        // =========================

        var q1 = ListGenerators.ProductList.First(p => p.UnitsInStock == 0);
        var q2 = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
        var q3 = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();

        // =========================
        // LINQ - Aggregate Operators
        // =========================

        var q4 = Arr.Count(n => n % 2 != 0);

        var q5 = ListGenerators.CustomerList
                   .Select(c => new { c.CustomerName, OrderCount = c.Orders.Count });

        var q6 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Select(g => new { g.Key, Count = g.Count() });

        var q7 = Arr.Sum();
        var q8 = words.Sum(w => w.Length);
        var q9 = words.Min(w => w.Length);
        var q10 = words.Max(w => w.Length);
        var q11 = words.Average(w => w.Length);

        var q12 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Select(g => new { g.Key, Total = g.Sum(p => p.UnitsInStock) });

        var q13 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Select(g => new { g.Key, Min = g.Min(p => p.UnitPrice) });

        var q14 = from p in ListGenerators.ProductList
                  group p by p.Category into g
                  let min = g.Min(x => x.UnitPrice)
                  from p in g
                  where p.UnitPrice == min
                  select p;

        var q15 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Select(g => new { g.Key, Max = g.Max(p => p.UnitPrice) });

        var q16 = from p in ListGenerators.ProductList
                  group p by p.Category into g
                  let max = g.Max(x => x.UnitPrice)
                  from p in g
                  where p.UnitPrice == max
                  select p;

        var q17 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Select(g => new { g.Key, Avg = g.Average(p => p.UnitPrice) });

        // =========================
        // LINQ - Set Operators
        // =========================

        var q18 = ListGenerators.ProductList.Select(p => p.Category).Distinct();

        var q19 = ListGenerators.ProductList.Select(p => p.ProductName[0])
                   .Union(ListGenerators.CustomerList.Select(c => c.CustomerName[0]));

        var q20 = ListGenerators.ProductList.Select(p => p.ProductName[0])
                   .Intersect(ListGenerators.CustomerList.Select(c => c.CustomerName[0]));

        var q21 = ListGenerators.ProductList.Select(p => p.ProductName[0])
                   .Except(ListGenerators.CustomerList.Select(c => c.CustomerName[0]));

        var q22 = ListGenerators.ProductList.Select(p => p.ProductName[^3..])
                   .Concat(ListGenerators.CustomerList.Select(c => c.CustomerName[^3..]));

        // =========================
        // LINQ - Partitioning Operators
        // =========================

        var q23 = ListGenerators.CustomerList
                   .Where(c => c.City == "Washington")
                   .SelectMany(c => c.Orders)
                   .Take(3);

        var q24 = ListGenerators.CustomerList
                   .Where(c => c.City == "Washington")
                   .SelectMany(c => c.Orders)
                   .Skip(2);

        var q25 = numbers.TakeWhile((n, i) => n >= i);
        var q26 = numbers.SkipWhile(n => n % 3 != 0);
        var q27 = numbers.SkipWhile((n, i) => n >= i);

        // =========================
        // LINQ - Quantifiers
        // =========================

        var q28 = words.Any(w => w.Contains("ei"));

        var q29 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Where(g => g.Any(p => p.UnitsInStock == 0));

        var q30 = ListGenerators.ProductList
                   .GroupBy(p => p.Category)
                   .Where(g => g.All(p => p.UnitsInStock > 0));

        // =========================
        // LINQ - Grouping Operators
        // =========================

        List<int> nums = new() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
        var q31 = nums.GroupBy(n => n % 5);

        var q32 = words.GroupBy(w => w[0]);

        string[] Arr2 = { "from", "salt", "earn", "last", "near", "form" };
        var q33 = Arr2.GroupBy(w => String.Concat(w.OrderBy(c => c)));

        Console.WriteLine("Assignment Completed Successfully ✅");
    }
}

internal static class ListGenerators
{
    public static List<Product> ProductList { get; } = new List<Product>
    {
        new Product("Tea", "Beverages", 10, 18.0m),
        new Product("Coffee", "Beverages", 0, 12.5m),
        new Product("Bread", "Food", 5, 2.5m),
        new Product("Laptop", "Electronics", 3, 1200m)
    };

    public static List<Customer> CustomerList { get; } = new List<Customer>
    {
        new Customer("Alice", "Washington", new List<Order>{ new Order(1), new Order(2) }),
        new Customer("Bob", "Seattle", new List<Order>{ new Order(3) })
    };
}

internal class Product
{
    public string ProductName { get; }
    public string Category { get; }
    public int UnitsInStock { get; }
    public decimal UnitPrice { get; }

    public Product(string name, string category, int units, decimal price)
    {
        ProductName = name;
        Category = category;
        UnitsInStock = units;
        UnitPrice = price;
    }
}

internal class Customer
{
    public string CustomerName { get; }
    public string City { get; }
    public List<Order> Orders { get; }

    public Customer(string name, string city, List<Order> orders)
    {
        CustomerName = name;
        City = city;
        Orders = orders;
    }
}

internal class Order
{
    public int OrderId { get; }
    public Order(int id) => OrderId = id;
}
