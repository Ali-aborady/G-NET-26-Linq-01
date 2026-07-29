using LINQ.Models;
using System.Diagnostics.Metrics;
using System.Xml.Linq;
using static LINQ.DataSources.Source;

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


    }
}
