using System;
using System.Linq;
using System.Collections.Generic;

record Product(string Name, decimal UnitPrice, int UnitsInStock);

static class ListGenerators
{
    public static List<Product> ProductList { get; } = new()
    {
        new Product("Apple", 1.50m, 0),
        new Product("Orange", 4.00m, 10),
        new Product("Bread", 2.50m, 5)
    };
}

internal partial class Program
{
    static void Main()
    {
        var products = ListGenerators.ProductList;

        // 1. Find all products that are out of stock.
        var result1 = products.Where(p => p.UnitsInStock == 0);

        // 2. Find all products that are in stock and cost more than 3.00 per unit.
        var result2 = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

        // 3. Returns digits whose name is shorter than their value.
        string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        var result3 = Arr.Where((name, index) => name.Length < index);

        // optional: observe results
        Console.WriteLine("Out of stock:");
        foreach (var p in result1) Console.WriteLine(p.Name);

        Console.WriteLine("\nIn stock and > 3.00:");
        foreach (var p in result2) Console.WriteLine(p.Name);

        Console.WriteLine("\nDigits with name shorter than value:");
        foreach (var s in result3) Console.WriteLine(s);
    }
}
