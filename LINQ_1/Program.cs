using LINQ.Models;
using System.Diagnostics.Metrics;
using System.Net.NetworkInformation;
using System.Xml.Linq;
using static LINQ.DataSources.Source;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LINQ_1.Model;

internal class Program
{
    static void Main(string[] args)
    {

        #region Question 1
        //var seafoodProducts = ProductList
        //    .Where(p => p.Category == "Seafood");

        //foreach (var product in seafoodProducts)
        //{
        //    Console.WriteLine($"Name: {product.ProductName}, Price: {product.UnitPrice}");
        //}

        #endregion

        #region Question 2
        //var productNames = ProductList
        //    .Select(p => p.ProductName);

        //foreach (var name in productNames)
        //{
        //    Console.WriteLine(name);
        //}

        #endregion

        #region Question 3
        //var sortedByPrice = ProductList
        //    .OrderBy(p => p.UnitPrice);

        //foreach (var product in sortedByPrice)
        //{
        //    Console.WriteLine($"Name: {product.ProductName}, Price: {product.UnitPrice}");
        //}

        #endregion

        #region Question 4
        //var productsBetween10And30 = ProductList
        //    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

        //foreach (var product in productsBetween10And30)
        //{
        //    Console.WriteLine($"Name: {product.ProductName}, Price: {product.UnitPrice}");
        //}

        #endregion

        #region Question 5
        //var condimentsInStock = ProductList
        //    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

        //foreach (var product in condimentsInStock)
        //{
        //    Console.WriteLine($"Name: {product.ProductName}, Stock: {product.UnitsInStock}");
        //}
        #endregion

        #region Question 6
        //var productInfo = ProductList
        //    .Select(p => new
        //{
        //Name = p.ProductName,
        //Price = p.UnitPrice,
        //StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
        //});

        //foreach (var item in productInfo)
        //{
        //    Console.WriteLine($"Name: {item.Name}, Price: {item.Price}, Status: {item.StockStatus}");
        //}

        #endregion

        #region Question 7
        //var productsWithPosition = ProductList
        //    .Select((p, index) => new
        //{
        //Position = index + 1,
        //Name = p.ProductName
        //});

        //foreach (var item in productsWithPosition)
        //{
        //    Console.WriteLine($"{item.Position}. {item.Name}");
        //}

        #endregion

        #region Question 8

        //var sortedProducts = ProductList
        //    .OrderBy(p => p.Category)
        //    .ThenByDescending(p => p.UnitPrice);

        //foreach (var product in sortedProducts)
        //{
        //    Console.WriteLine($"Category: {product.Category}, Name: {product.ProductName}, Price: {product.UnitPrice}");
        //}

        #endregion

        #region Question 9

        //var beveragesSortedByStock = ProductList
        //    .Where(p => p.Category == "Beverages")
        //    .OrderByDescending(p => p.UnitsInStock);

        //foreach (var product in beveragesSortedByStock)
        //{
        //    Console.WriteLine($"Name: {product.ProductName}, Stock: {product.UnitsInStock}");
        //}

        #endregion

        #region Question 10

        //var ordersFrom1997 =
        //from c in CustomerList
        //from o in c.Orders
        //where o.OrderDate.Year >= 1997
        //select new
        //{
        //    c.CustomerID,
        //    o.OrderDate
        //}
        //;

        //foreach (var order in ordersFrom1997)
        //{
        //    Console.WriteLine($"CustomerID: {order.CustomerID}, OrderDate: {order.OrderDate:d}");
        //}

        #endregion

        #region Question 11

        //var result = ProductList
        //    .Select((p, index) => new
        //{
        //Position = index + 1,
        //ProductName = p.ProductName
        //});

        //foreach (var item in result)
        //{
        //    Console.WriteLine($"{item.Position}. {item.ProductName}");
        //}

        #endregion

        #region Question 12

        //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        //var sortedWords = Arr
        //    .OrderBy(word => word.Length)
        //    .ThenBy(word => word, StringComparer.OrdinalIgnoreCase);

        //foreach (var word in sortedWords)
        //{
        //    Console.WriteLine(word);
        //}

        #endregion

        #region Question 13

        //string[] digits =
        //    {
        //    "zero","one","two","three","four",
        //    "five","six","seven","eight","nine"
        //    };

        //var result = digits
        //    .Where(d => d.Length > 1 && d[1] == 'i')
        //    .Reverse();

        //foreach (var digit in result)
        //{
        //    Console.WriteLine(digit);
        //}

        #endregion
    }
}
