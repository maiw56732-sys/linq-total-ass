using System.Linq;
using ConsoleApp3;

var products = ListGenerators.ProductList;

// 1. Find all products that are out of stock.
var result1 = products.Where(p => p.UnitsInStock == 0);

// 2. Find all products that are in stock and cost more than 3.00 per unit.
var result2 = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

// 3. Returns digits whose name is shorter than their value.
string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

var result3 = Arr.Where((name, index) => name.Length < index);

