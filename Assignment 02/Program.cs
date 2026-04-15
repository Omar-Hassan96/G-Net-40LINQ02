namespace Assignment_02
{
    public class Program
    {
        public static void Main()
        {
            // افترضنا وجود قوائم المنتجات والعملاء كما في الدروس السابقة
            var ProductList = ListGenerators.ProductList;
            var CustomerList = ListGenerators.CustomerList;

            // 1. Get top 3 most expensive products
            var top3Expensive = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            Console.WriteLine("1. Top 3 Expensive Products:");
            foreach (var p in top3Expensive) Console.WriteLine($"{p.ProductName}: {p.UnitPrice}");

            // 2. Show page 2 of products, with page size = 5
            var page2 = ProductList.Skip(5).Take(5);
            Console.WriteLine("\n2. Page 2 (5 items):");
            foreach (var p in page2) Console.WriteLine(p.ProductName);

            // 3. Take products as long as Their UnitPrice is less than $25 (List must be ordered first)
            var takenWhile = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            Console.WriteLine("\n3. Products < $25 (TakeWhile):");
            foreach (var p in takenWhile) Console.WriteLine($"{p.ProductName}: {p.UnitPrice}");

            // 4. Check if ALL products in the "Seafood" category are in stock
            bool allSeafoodInStock = ProductList.Where(p => p.Category == "Seafood")
                                                .All(p => p.UnitsInStock > 0);
            Console.WriteLine($"\n4. All Seafood in stock: {allSeafoodInStock}");

            // 5. Check if the ID list contains 9
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);
            Console.WriteLine($"\n5. List contains 9: {contains9}");

            // 6. Group products by Category and print product count
            var countByCategory = ProductList.GroupBy(p => p.Category)
                                             .Select(g => new { Category = g.Key, Count = g.Count() });
            Console.WriteLine("\n6. Category Counts:");
            foreach (var item in countByCategory) Console.WriteLine($"{item.Category}: {item.Count}");

            // 7. Group products by Category and project only product names per group
            var namesByCategory = ProductList.GroupBy(p => p.Category);
            Console.WriteLine("\n7. Names per Category:");
            foreach (var group in namesByCategory)
            {
                Console.WriteLine($"[{group.Key}]: " + string.Join(", ", group.Select(p => p.ProductName)));
            }

            // 8. Find all categories that have MORE THAN 3 products
            var largeCategories = ProductList.GroupBy(p => p.Category)
                                             .Where(g => g.Count() > 3)
                                             .Select(g => g.Key);
            Console.WriteLine("\n8. Categories with > 3 products: " + string.Join(", ", largeCategories));

            // 9. QUERY SYNTAX: Group customers by Country, and select { Country, Count, TotalOrderValue }
            var customerStats = from c in CustomerList
                                group c by c.Country into g
                                select new
                                {
                                    Country = g.Key,
                                    Count = g.Count(),
                                    TotalOrderValue = g.SelectMany(c => c.Orders).Sum(o => o.Total)
                                };
            Console.WriteLine("\n9. Customer Stats by Country (Query Syntax):");
            foreach (var stat in customerStats) Console.WriteLine($"{stat.Country}: Orders Count {stat.Count}");

            // 10. Total units in stock across all products
            var totalStock = ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"\n10. Total units in stock: {totalStock}");

            // 11. Find the CHEAPEST and MOST EXPENSIVE product prices
            var minPrice = ProductList.Min(p => p.UnitPrice);
            var maxPrice = ProductList.Max(p => p.UnitPrice);
            Console.WriteLine($"\n11. Prices: Min={minPrice}, Max={maxPrice}");

            // 12. Get a distinct list of all product categories
            var categories = ProductList.Select(p => p.Category).Distinct();
            Console.WriteLine("\n12. Distinct Categories: " + string.Join(", ", categories));

            // 13. Product IDs in setA but NOT in setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var diff = setA.Except(setB);
            Console.WriteLine("\n13. setA Except setB: " + string.Join(", ", diff));

            // 14. Countries in list1 but NOT in list2 (case-insensitive)
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var countryDiff = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("\n14. Countries difference: " + string.Join(", ", countryDiff));

            // 15. Build a Dictionary<int, Product> keyed by ProductID, print ID=18
            var productDict = ProductList.ToDictionary(p => p.ProductID);
            if (productDict.TryGetValue(18, out var prod18))
                Console.WriteLine($"\n15. Product ID 18: {prod18.ProductName}");

            // 16. First product price > $50
            var firstOver50 = ProductList.First(p => p.UnitPrice > 50);
            Console.WriteLine($"\n16. First product > $50: {firstOver50.ProductName}");

            // 17. First product > $500 (returns null instead of error)
            var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine($"\n17. Product > $500: {(firstOver500?.ProductName ?? "Not Found")}");

            // 18. Generate a multiplication table row for 7
            var multTable7 = Enumerable.Range(1, 10).Select(i => i * 7);
            Console.WriteLine("\n18. Multiplication Table for 7: " + string.Join(", ", multTable7));

            // 19. Generate even numbers between 1 and 30
            var evenNumbers = Enumerable.Range(1, 30).Where(i => i % 2 == 0);
            Console.WriteLine("\n19. Even numbers 1-30: " + string.Join(", ", evenNumbers));

            // 20. Concatenate first 3 product names with first 3 customer names
            var concatList = ProductList.Take(3).Select(p => p.ProductName)
                             .Concat(CustomerList.Take(3).Select(c => c.CompanyName));
            Console.WriteLine("\n20. Concatenated Names: " + string.Join(", ", concatList));

            // 21. Pair each product with a customer (by position)
            var paired = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
            Console.WriteLine("\n21. Zipped Pairs:");
            foreach (var item in paired.Take(5)) Console.WriteLine(item);
        }
    }
}
