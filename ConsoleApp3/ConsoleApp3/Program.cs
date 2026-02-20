using System;
using System.Linq;
using System.Collections.Generic;

namespace ConsoleApp3
{
    public static class Program
    {
        public static void Main()
        {
            // Provide a sample products collection so `products` exists in this file's scope.
            var products = new[]
            {
                new { ProductName = "Apple", Category = "Fruits", UnitPrice = 1.00m },
                new { ProductName = "Blueberry", Category = "Fruits", UnitPrice = 2.50m },
                new { ProductName = "Carrot", Category = "Vegetables", UnitPrice = 0.75m }
            };

            // 1. Names of products only
            var result12 = products.Select(p => p.ProductName);

            // 2. Uppercase & lowercase (Anonymous Type)
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var result13 = words.Select(w => new
            {
                Upper = w.ToUpper(),
                Lower = w.ToLower()
            });

            // 3. Select properties + rename UnitPrice to Price
            var result14 = products.Select(p => new
            {
                p.ProductName,
                p.Category,
                Price = p.UnitPrice
            });

            // 4. Check if number matches its position
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result15 = Arr3.Select((num, index) => new
            {
                Number = num,
                InPlace = num == index
            });

            // 5. All pairs where A < B
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var result16 = from a in numbersA
                           from b in numbersB
                           where a < b
                           select new { a, b };

            // 6. Orders where total < 500
            var customers = ListGenerators.CustomerList;

            var result17 = customers
                .SelectMany(c => c.Orders)
                .Where(o => o.Total < 500.00m);

            // 7. Orders made in 1998 or later
            var result18 = customers
                .SelectMany(c => c.Orders)
                .Where(o => o.OrderDate.Year >= 1998);

            // Prevent "unused variable" warnings in release builds by enumerating results locally.
            _ = result12?.ToList();
            _ = result13?.ToList();
            _ = result14?.ToList();
            _ = result15?.ToList();
            _ = result16?.ToList();
            _ = result17?.ToList();
            _ = result18?.ToList();

            // New queries from ListGenerator.cs
            var result1 = ListGeneratorExamples.Result1;
            var result2 = ListGeneratorExamples.Result2;
            var result3 = ListGeneratorExamples.Result3;

            _ = result1.ToList();
            _ = result2.ToList();
            _ = result3.ToList();
        }
    }

    // Minimal supporting types and a sample ListGenerators to fix CS0103.
    public class Order
    {
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }

    public class Customer
    {
        public string Name { get; set; } = string.Empty;
        public List<Order> Orders { get; set; } = new();
    }

    public class Product
    {
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public static class ListGenerators
    {
        public static List<Customer> CustomerList { get; } = new List<Customer>
        {
            new Customer
            {
                Name = "Alice",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1997, 1, 1), Total = 100.00m },
                    new Order { OrderDate = new DateTime(1999, 6, 1), Total = 600.00m }
                }
            },
            new Customer
            {
                Name = "Bob",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1998, 5, 10), Total = 200.00m }
                }
            }
        };

        public static List<Product> ProductList { get; } = new List<Product>
        {
            new Product { ProductName = "Apple", Category = "Fruits", UnitPrice = 1.00m, UnitsInStock = 10 },
            new Product { ProductName = "Banana", Category = "Fruits", UnitPrice = 0.75m, UnitsInStock = 0 },
            new Product { ProductName = "Cherry", Category = "Fruits", UnitPrice = 3.50m, UnitsInStock = 5 }
        };
    }

    public static class ListGeneratorExamples
    {
        public static IEnumerable<Product> Result1 =>
            ListGenerators.ProductList.Where(p => p.UnitsInStock == 0);

        public static IEnumerable<Product> Result2 =>
            ListGenerators.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

        public static IEnumerable<string> Result3
        {
            get
            {
                string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
                return Arr.Where((name, index) => name.Length < index);
            }
        }
    }
}
