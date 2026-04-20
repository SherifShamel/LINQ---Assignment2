using LINQ.Models;
using LINQ___Assignment1.DataSources;
namespace LINQ___Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1. take first 3 expensive
            //var Result = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2. Page size 5, second page
            //var Result = Source.ProductList.Skip(5).Take(5);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3. less than 25
            //var Result = Source.ProductList.Where(p => p.UnitPrice < 25).OrderBy(p => p.UnitPrice);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4. if all exist
            //var Result = Source.ProductList.Where(p=>p.Category=="Seafood").All(p => p.UnitsInStock >0);
            //Console.WriteLine(Result);
            #endregion

            #region 5. contains id
            //int[] ids = { 3, 9, 13, 18 };
            //var Result = ids.Contains(9);
            //Console.WriteLine(Result);
            #endregion

            #region 6. Group By
            //var Groups = Source.ProductList.GroupBy(p => p.Category);
            //foreach(var group in Groups)
            //{
            //    Console.WriteLine($"[{group.Key}] => {group.Count()} Products");
            //    Console.WriteLine("--------");
            //    foreach(var item in group)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    Console.WriteLine("============");
            //}
            #endregion

            #region 7. by Category and just print product names
            //var Groups = Source.ProductList.GroupBy(p => p.Category);
            //foreach(var group in Groups)
            //{
            //    Console.WriteLine($"{group.Key} => {group.Count()} Products:");
            //    foreach(var item in group)
            //        Console.WriteLine($"{item.ProductName}");
            //    Console.WriteLine("======================================");
            //}
            #endregion

            #region 8. groups that have more than 3 products
            //var Groups = Source.ProductList.GroupBy(p => p.Category).Where(p => p.Count() > 3);
            //foreach (var group in Groups)
            //{
            //    Console.WriteLine($"{group.Key} => {group.Count()} Products:");
            //    foreach (var item in group)
            //        Console.WriteLine($"{item.ProductName}");
            //    Console.WriteLine("======================================");
            //}
            #endregion

            #region 9.query syntax grouping
            //var Result = from c in Source.CustomerList
            //             group c by c.Country
            //             into customer
            //             select new
            //             {
            //                 Country = customer.Key,
            //                 Customers = customer.Count(),
            //                 TotalOrdersAmout = customer.SelectMany(c=>c.Orders).Sum(o=>o.Total)
            //             };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 10. Total Products
            //var Result = Source.ProductList.Count(p => p.UnitsInStock > 0);
            //Console.WriteLine(Result);
            #endregion

            #region 11. Cheapest and most expensive
            //var MostExpensive = Source.ProductList.Max(p => p.UnitPrice);
            //var Cheapest = Source.ProductList.Min(p => p.UnitPrice);
            //var MostExpensiveProduct = Source.ProductList.Where(p => p.UnitPrice == MostExpensive);
            //var CheapestProduct = Source.ProductList.Where(p => p.UnitPrice == Cheapest);

            //Console.WriteLine($"Most Expensive product:[{MostExpensiveProduct.First().ProductName}]: {MostExpensive}");
            //Console.WriteLine($"Cheapest product:[{CheapestProduct.First().ProductName}]:  {Cheapest}");

            #endregion

            #region 12. distinct product categories
            //var Result = Source.ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 13. Find Product By Id
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            //var Result = Source.ProductList.Where(p => setA.Contains(p.ProductID) && !setB.Contains(p.ProductID));
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            //or we can use this
            //var Result = setA.Except(setB);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 14. case insensitive
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            //var Result = list1.Select(s => s).Where(s2=>!list2.Contains(s2, StringComparer.OrdinalIgnoreCase));

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            //or we can this this as well
            //var Result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 15. product with ID
            //var Result = from p in Source.ProductList
            //             where p.ProductID == 18
            //             select p;
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);         // ==> I did not study the Dictionary yet, so I will use where and select to get the product with ID 18
            //}
            #endregion

            #region 16. first greater than 50
            //var Result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 50);
            //Console.WriteLine(Result);
            #endregion

            #region 17. a price > $500.
            //var Result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            //Console.WriteLine(Result);

            #endregion

            #region 18. Multiplication table
            //Generate a multiplication table row for 7
            //var numbers = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            //var Result = numbers.Aggregate((current, next) => current *= next);
            //Console.WriteLine($"Multiplication of numbers: {Result}");
            #endregion

            #region 19. Even Numbers
            //for(int i = 0; i < 30; i++)
            //{
            //    if (i % 2 == 0)
            //        Console.WriteLine(i);
            //}
            #endregion

            #region 20. first 3 product names
            //var Products = Source.ProductList.Select(p => p.ProductName).Take(3);
            //var Companies = Source.CustomerList.Select(c => c.CompanyName).Take(3);

            //var Result = Products.Aggregate((current, next) => current + next);
            //var Result2 = Companies.Aggregate((current, next) => current + next);
            //Console.WriteLine(Result+Result2);
            #endregion

            #region 21. customer position pair
            //var Products = Source.ProductList.Select(p => p).Distinct().ToList();
            //var Customers = Source.CustomerList.Select(c => c).Distinct().ToList();

            //for (int i =0;i<Products.Count();i++)
            //{
            //    Console.WriteLine($"[{Products[i].ProductName}] sold to [{Customers[i].CompanyName}]");
            //}
            #endregion
        }
    }
}