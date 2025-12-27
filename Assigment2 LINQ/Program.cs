using Assigment2_LINQ.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text.RegularExpressions;
using System.Threading;
using static Assigment2_LINQ.Data.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assigment2_LINQ.Data
{
    internal class Program
    {
        static void Main()
        {

            #region ElementOperators

            /*Q1*/

            /*
            var product = ProductList?.FirstOrDefault(p=>p.UnitsInStock == 0);
            Console.WriteLine(product);
            */

            /*Q2*/

            /*
            var result = ProductList?.FirstOrDefault(p=>p.UnitPrice > 1000);
            Console.WriteLine(result);
            */

            /*Q3*/

            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = Arr.Where(n => n > 5).Skip(1).First();//9,8,7,6
            Console.WriteLine(result);
            */
            #endregion

            #region Aggregate Operators
            /*Q1*/

            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = Arr.Count(N => N%2 != 0);
            Console.WriteLine(result);
            */

            /*Q2*/
            /*
            var result = CustomerList?.Select(C => new { C.CustomerName, OrdersCount = C.Orders.Count() });
            foreach (var item in result)
            {
                Console.WriteLine($"{item.CustomerName} -> {item.OrdersCount}");
            }
            */

            /*Q3*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Select(p => new { category = p.Key, productCount = p.Count() });

            foreach (var item in result)
            {
                Console.WriteLine($"{item.category} -> {item.productCount}");
            }
            */

            /*Q4*/

            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result = Arr.Sum();
            Console.WriteLine(result);
            */

            /*Q5*/

            /*
            Dictionary<int, string> dictionary = new Dictionary<int, string>()
            {
                  {1, "apple"},
                  {2, "banana"},
                  {3, "computer"},
                  {4, "cat"},
                  {5, "dictionary"}
            };

            string[] words = dictionary.Values.ToArray();
            int totalChar = words.Sum(w => w.Length);
            Console.WriteLine($"Total number of characters = {totalChar}");
            */

            /*Q6*/

            /*
            Dictionary<int, string> dictionary = new Dictionary<int, string>()
            {
                  {1, "apple"},
                  {2, "banana"},
                  {3, "computer"},
                  {4, "cat"},
                  {5, "dictionary"}
            };
            string[] words = dictionary.Values.ToArray();
            int shortestLength = words.Min(w => w.Length);
            Console.WriteLine($"Shortest word length = {shortestLength}");
            */

            /*Q7*/

            /*
            Dictionary<int, string> dictionary = new Dictionary<int, string>()
            {
                  {1, "apple"},
                  {2, "banana"},
                  {3, "computer"},
                  {4, "cat"},
                  {5, "dictionary"}
            };
            string[] words = dictionary.Values.ToArray();
            int largesrLength = words.Max(w => w.Length);
            Console.WriteLine($"Largest word length = {largesrLength}");
            */

            /*Q8*/

            /*
            Dictionary<int, string> dictionary = new Dictionary<int, string>()
            {
                  {1, "apple"},
                  {2, "banana"},
                  {3, "computer"},
                  {4, "cat"},
                  {5, "dictionary"}
            };
            string[] words = dictionary.Values.ToArray();
            double avgLength = words.Average(w => w.Length);
            Console.WriteLine($"avgerage word length = {avgLength}");
            */

            /*Q9*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Select(p => new { Category = p.Key, totalunits = p.Sum(p => p.UnitsInStock) });

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category} -> {item.totalunits}");
            }
            */

            /*Q10*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Select(p => new { Category = p.Key, CheapestPrice = p.Min(p => p.UnitPrice) });

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category} -> {item.CheapestPrice}");
            }
            */

            /*Q11*/

            /*
            var result = from p in ProductList
                                   let minPrice = ProductList?.Where(x => x.Category == p.Category).Min(x => x.UnitPrice)
                                   where p.UnitPrice == minPrice
                                   select new
                                    {
                                             p.Category,
                                             p.ProductName,
                                             p.UnitPrice
                                    };


            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category} - {item.ProductName} -> {item.UnitPrice}");
            }
            */

            /*Q12*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Select(p => new { Category = p.Key, MaxPrice = p.Max(p => p.UnitPrice) });

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category} -> {item.MaxPrice}");
            }
            */

            /*Q13*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).SelectMany(c => c.Where(p => p.UnitPrice == c.Max(d =>d.UnitPrice)));

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category} - {item.ProductName} -> {item.UnitPrice}");
            }
            */

            /*Q14*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Select(c => new { Category = c.Key, AvgPrice = c.Average(p => p.UnitPrice) });

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category} -> {item.AvgPrice}");
            }
            */


            #endregion

            #region Set Operators

            /*Q1*/

            /*
            var result = ProductList?.Select(p => p.Category).Distinct();

            foreach (var c in result)
            {
                Console.WriteLine(c);
            }
            */

            /*Q2*/

            /*
            var ProductL = ProductList?.Select(p => p.ProductName[0]);
            var CustomerL = CustomerList?.Select(p => p.CustomerName[0]);

            var uniqueFL = ProductL.Union(CustomerL);
            foreach (var letter in uniqueFL)
            {
                Console.WriteLine(letter);
            }
            */

            /*Q3*/

            /*
            var ProductL = ProductList?.Select(p => p.ProductName[0]);
            var CustomerL = CustomerList?.Select(p => p.CustomerName[0]);
            var CommonFL = ProductL.Intersect(CustomerL);
            foreach (var letter in CommonFL)
            {
                Console.WriteLine(letter);
            }
            */

            /*Q4*/

            /*
            var ProductL = ProductList?.Select(p => p.ProductName[0]);
            var CustomerL = CustomerList?.Select(p => p.CustomerName[0]);
            var NotFL = ProductL.Except(CustomerL);
            foreach (var letter in NotFL)
            {
                Console.WriteLine(letter);
            }
            */

            /*Q5*/

            /*
            var Product = ProductList?.Select(p => p.ProductName.Substring(p.ProductName.Length - 3));
            var customer = CustomerList?.Select(c => c.CustomerName.Substring(c.CustomerName.Length - 3));

            var result = Product.Concat(customer);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */


            #endregion

            #region Partitioning Operators

            /*Q1*/

            /*
            var result = CustomerList?.Where(c => c.City =="Washington").SelectMany(c => c.Orders).Take(3);

            foreach (var order in result)
            {
                Console.WriteLine(order.OrderID);
            }
            */

            /*Q2*/

            /*
            var result = CustomerList?.Where(c => c.City == "Washington").SelectMany(c => c.Orders).Skip(2);

            foreach (var order in result)
            {
                Console.WriteLine(order.OrderID);
            }
            */

            /*Q3*/

            /*
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = numbers.TakeWhile((N, I) => N >= I);

            foreach(var n in result)
            {
                Console.WriteLine(n);
            }
            */

            /*Q4*/

            /*
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = numbers.SkipWhile(N => N % 3 != 0);

            foreach (var n in result)
            {
                Console.WriteLine(n);
            }
            */

            /*Q5*/

            /*
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = numbers.SkipWhile((N, I) => N >= I);

            foreach (var n in result)
            {
                Console.WriteLine(n);
            }
            */

            #endregion

            #region Quantifiers

            /*Q1*/
            /*
            string[] words = { "apple", "their", "friend", "science", "book" };

            bool result = words.Any(w => w.Contains("ei"));

            Console.WriteLine(result);
            */


            /*Q2*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Where(c => c.Any(p => p.UnitsInStock == 0));

            foreach (var c in result)
            {
                Console.WriteLine(c.Key);
            }
            */

            /*Q3*/

            /*
            var result = ProductList?.GroupBy(p => p.Category).Where(c => c.All(p => p.UnitsInStock == 0));

            foreach (var c in result)
            {
                Console.WriteLine(c.Key);
            }
            */


            #endregion

            #region Grouping Operators

            /*Q1*/

            /*
            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            var result = numbers.GroupBy(N => N % 5);

            foreach (var group in result)
            {
                Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");

                foreach (var num in group)
                {
                    Console.WriteLine(num);
                }
            }
            */

            /*Q2*/
            /*
            string[] words = { "apple", "ant", "banana", "book", "cat", "car" };

            var result = words.GroupBy(w => w[0]);

            foreach (var group in result)
            {
                Console.WriteLine($"Words starting with '{group.Key}':");

                foreach (var word in group)
                {
                    Console.WriteLine(word);
                }

                Console.WriteLine();
            }
            */

            /*Q3*/

            /*
            string[] Arr = { "from", "salt", "earn", "last", "near", "form" };
            var groups =Arr.GroupBy( word => string.Concat(word.OrderBy(c => c)));

            foreach (var group in groups)
            {
                foreach (var word in group)
                {
                    Console.WriteLine(word);
                }

                Console.WriteLine("----");
            }
            */
            #endregion



        }
    }
}
