using System;
using System.Linq;
using System.Collections.Generic;
using ConsoleApp2;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main()
        {
            // retrieve products list used by the queries
            var products = ListGenerators.ProductList;

            // 1. Sort products by name
            var result4 = products.OrderBy(p => p.ProductName);

            // 2. Case-insensitive sort
            string[] Arr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var result5 = Arr1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            // 3. Sort by UnitsInStock descending
            var result6 = products.OrderByDescending(p => p.UnitsInStock);

            // 4. Sort digits by length then alphabetically
            string[] Arr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result7 = Arr2
                .OrderBy(w => w.Length)
                .ThenBy(w => w);

            // 5. Sort by length then case-insensitive
            var result8 = Arr1
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            // 6. Sort by category then price descending
            var result9 = products
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            // 7. Sort by length then case-insensitive descending
            var result10 = Arr1
                .OrderBy(w => w.Length)
                .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            // 8. Digits whose second letter is 'i' reversed
            var result11 = Arr2
                .Where(w => w.Length > 1 && w[1] == 'i')
                .Reverse();
        }
    }
}

