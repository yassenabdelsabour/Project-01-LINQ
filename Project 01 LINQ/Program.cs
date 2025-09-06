using Day_01_G03;

namespace Project_01_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(ListGenerator.ProductsList[0]); // Test Data
            #region 01 LINQ - Restriction Operators 
            #region 01 Find all products that are out of stock 
            //var outOfStockProducts = from p in ListGenerator.ProductsList
            //                         where p.UnitsInStock == 0
            //                         select p;
            //foreach (var item in outOfStockProducts)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            Console.WriteLine("==========================================");

            #region 02 Find all products that are in stock and cost more than 3.00 per unit
            //var inStockAndCostMoreThan3 = from p in ListGenerator.ProductsList
            //                              where p.UnitsInStock > 0 && p.UnitPrice > 3.00M
            //                              select p;
            //foreach (var item in inStockAndCostMoreThan3)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            Console.WriteLine("==========================================");

            #region 03 Returns digits whose name is shorter than their value.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var shortDigits = from d in Arr
            //                  where d.Length < Array.IndexOf(Arr, d)
            //                  select d;
            //foreach (var item in shortDigits)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            Console.WriteLine("==========================================");

            #region 02 LINQ - Element Operators
            #region 01 Get first Product out of Stock 
            var firstOutOfStock = (from p in ListGenerator.ProductsList
                                   where p.UnitsInStock == 0
                                   select p).FirstOrDefault();//FirstOrDefault() => It's Extension Method  used for the first element in the Collection OR if there is no element it will return (Default)=> null 
            if (firstOutOfStock != null)// Check if there is an element 
            {
                Console.WriteLine(firstOutOfStock);
            }

            #endregion

            Console.WriteLine("==========================================");

            #region 02 Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var upperAndLowerCaseWords = from w in words
            //                             select new { Upper = w.ToUpper(), Lower = w.ToLower() };// Anonymous Types
            //foreach (var item in upperAndLowerCaseWords)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            Console.WriteLine("==========================================");

            #region 03 Retrieve the second number greater than 5 
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondNumberGreaterThan5 = (from n in numbers
                                            where n > 5
                                            select n).Skip(1).FirstOrDefault();// Skip(1) => Skip the first element and take the next one
            if (secondNumberGreaterThan5 != 0)// Check if there is an element
            {
                Console.WriteLine(secondNumberGreaterThan5);
            }
            #endregion

            #endregion

            Console.WriteLine("==========================================");

            #region 03 LINQ - Aggregate Operators
            #region 01. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int oddNumbersCount = (from n in Arr
            //                       where n % 2 == 1
            //                       select n).Count();
            //Console.WriteLine(oddNumbersCount);
            #endregion

            Console.WriteLine("==========================================");

            #region 02.Return a list of customers and how many orders each has.
            //var customerOrderCounts = from c in ListGenerator.CustomersList
            //                          select new { c.CustomerID, OrderCount = c.Orders.Length };// Anonymous Types
            //foreach (var item in customerOrderCounts)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 03.Return a list of categories and how many products each has
            //var categoryCounts = from p in ListGenerator.ProductsList
            //                     group p by p.Category into g
            //                     select new { Category = g.Key, ProductCount = g.Count() };// Anonymous Types
            //foreach (var item in categoryCounts)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 04. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int total = (from n in Arr
            //             select n).Sum();
            //Console.WriteLine(total);
            #endregion

            Console.WriteLine("==========================================");

            #region 05. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines(@"E:\BackEnd\.Net\Project\LINQ\project 01\Files\dictionary_english.txt");
            //int totalCharacters = (from w in words
            //                       select w.Length).Sum();
            //Console.WriteLine(totalCharacters);
            #endregion

            Console.WriteLine("==========================================");

            #region 06. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines(@"E:\BackEnd\.Net\Project\LINQ\project 01\Files\dictionary_english.txt");
            //int shortestWordLength = (from w in words
            //                          select w.Length).Min();
            //Console.WriteLine(shortestWordLength);
            #endregion

            Console.WriteLine("==========================================");

            #region 07. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines(@"E:\BackEnd\.Net\Project\LINQ\project 01\Files\dictionary_english.txt");
            //int longestWordLength = (from w in words
            //                         select w.Length).Max();
            //Console.WriteLine(longestWordLength);
            #endregion

            Console.WriteLine("==========================================");

            #region 08. Get the average word length of all the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines(@"E:\BackEnd\.Net\Project\LINQ\project 01\Files\dictionary_english.txt");
            //double averageWordLength = (from w in words
            //                            select w.Length).Average();
            //Console.WriteLine(averageWordLength);
            #endregion
            #endregion

            Console.WriteLine("==========================================");

            #region 04 LINQ - Ordering Operators
            #region 01. Sort a list of products by name
            //var productsByName = from p in ListGenerator.ProductsList
            //                     orderby p.ProductName
            //                     select p;
            //foreach (var item in productsByName)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 02. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWords = from w in Arr
            //                  orderby w.ToLower()// Custom Comparer
            //                  select w;
            //foreach (var item in sortedWords)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 03. Sort a list of products by units in stock from highest to lowest.
            //var productsByUnitsInStock = from p in ListGenerator.ProductsList
            //                             orderby p.UnitsInStock descending
            //                             select p;
            //foreach (var item in productsByUnitsInStock)
            //    Console.WriteLine(item);
            #endregion


            Console.WriteLine("==========================================");

            #region 04. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var sortedDigits = from d in Arr
            //                   orderby d.Length, d
            //                   select d;
            //foreach (var item in sortedDigits)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 05. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWords = from w in Arr
            //                  orderby w.Length, w.ToLower()// Custom Comparer
            //                  select w;
            //foreach (var item in sortedWords)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 06. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var productsByCategoryAndPrice = from p in ListGenerator.ProductsList
            //                                 orderby p.Category, p.UnitPrice descending
            //                                 select p;
            //foreach (var item in productsByCategoryAndPrice)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 07.  Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWords = from w in Arr
            //                  orderby w.Length, w.ToLower() descending// Custom Comparer
            //                  select w;
            //foreach (var item in sortedWords)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 08. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var reversedDigits = (from d in Arr
            //                      where d.Length > 1 && d[1] == 'i'
            //                      select d).Reverse();
            //foreach (var item in reversedDigits)
            //    Console.WriteLine(item);
            #endregion
            #endregion

            Console.WriteLine("==========================================");

            #region 05 LINQ – Transformation Operators
            #region 1. Return a sequence of just the names of a list of products.
            //var productNames = from p in ListGenerator.ProductsList
            //                   select p.ProductName;
            //foreach (var item in productNames)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 02. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperAndLowerCaseWords = from w in words
                                         select new { Upper = w.ToUpper(), Lower = w.ToLower() };// Anonymous Types
            foreach (var item in upperAndLowerCaseWords)
                Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 03  Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var productInfos = from p in ListGenerator.ProductsList
            //                   select new { p.ProductName, p.Category, Price = p.UnitPrice };// Anonymous Types
            //foreach (var item in productInfos)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //foreach (var item in Arr)
            //{
            //   bool isMatch = Array.IndexOf(Arr, item) == item;
            //    Console.WriteLine($" {item}: {isMatch}");
            //}

            #endregion

            Console.WriteLine("==========================================");

            #region 05.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { A = a, B = b };
            //Console.WriteLine("Pair where a < b :");
            //foreach (var item in pairs)
            //    Console.WriteLine($"{item.A} is less than {item.B}");

            #endregion

            Console.WriteLine("==========================================");

            #region 06. Select many orders where the order total is less than 500.00.
            //var lowTotalOrders = from c in ListGenerator.CustomersList
            //                     from o in c.Orders
            //                     where o != null && o.Total < 500.00M
            //                     select new { c.CustomerID, o.OrderID, o.Total };
            //foreach (var item in lowTotalOrders)
            //    Console.WriteLine(item);
            #endregion

            Console.WriteLine("==========================================");

            #region 07. Select all orders where the order was made in 1998 or later.
            var recentOrders = from c in ListGenerator.CustomersList
                               from o in c.Orders
                               where o != null && o.OrderDate.Year >= 1998
                               select new { c.CustomerID, o.OrderID, o.OrderDate };
            foreach (var item in recentOrders)
                Console.WriteLine(item);
            #endregion

            #endregion


        }
    }
}
