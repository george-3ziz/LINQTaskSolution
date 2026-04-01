using LINQTask.DataSources;
using LINQTask.Models;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Xml.Linq;

namespace LINQTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task for session 

            //#region Q01
            ///* Using ProductList, find all products that are in stock AND have a UnitPrice greater than $50.
            // * Display ProductName, UnitPrice, and UnitsInStock */
            //// amswer == >

            //var q01 = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 50);

            //Console.WriteLine("Q01: In Stock & Price > 50");
            //foreach (var item in q01)
            //    Console.WriteLine($"Name: {item.ProductName}, Price: {item.UnitPrice}, Stock: {item.UnitsInStock}");
            //#endregion

            //#region Q02
            ///*Get all products in the "Seafood" category that cost less than $25. 
            // * Write it in both Method Syntax and Query Syntax.*/
            //var q02Method = Source.ProductList.Where(p => p.Category == "Seafood" && p.UnitPrice < 25);

            //// Query Syntax
            //var q02Query = from p in Source.ProductList
            //               where p.Category == "Seafood" && p.UnitPrice < 25
            //               select p;
            //#endregion

            //#region Q03
            ///* Get all products within the first 10 items of ProductList that have a UnitPrice above $20.*/
            //var q03 = Source.ProductList.Take(10).Where(p => p.UnitPrice > 20);
            //#endregion

            //#region Q04
            ///* Create an ArrayList containing: 10, "LINQ", 3.14, true, 42, "CSharp", 99. 
            // * Extract only the integer values. 
            // * Then Extract only the strings. Print both results.*/
            //ArrayList mixedList = new ArrayList { 10, "LINQ", 3.14, true, 42, "CSharp", 99 };

            //var onlyInts = mixedList.OfType<int>();
            //var onlyStrings = mixedList.OfType<string>();

            //Console.WriteLine("\nQ04: ArrayList Results");
            //Console.WriteLine("Integers: " + string.Join(", ", onlyInts));
            //Console.WriteLine("Strings: " + string.Join(", ", onlyStrings));
            //#endregion

            //#region Q05
            ///* Project each product into new Format: 
            // * ProductName (renamed to Name), Category, and a new boolean property IsExpensive that is true if UnitPrice > $30.*/

            //var q05 = Source.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Category = p.Category,
            //    IsExpensive = p.UnitPrice > 30
            //});
            //#endregion

            //#region Q06
            ///* Using CustomerList, Get all customer orders into a single list showing: 
            // * CustomerID, OrderID, and Total. 
            // * Do this with both syntax [Method Syntax - Query Syntax ] */
            //var q06Method = Source.CustomerList.SelectMany(c => c.Orders, (c, o) => new
            //{
            //    c.CustomerID,
            //    o.OrderID,
            //    o.Total
            //});

            //// Query Syntax
            //var q06Query = from c in Source.CustomerList
            //               from o in c.Orders
            //               select new { c.CustomerID, o.OrderID, o.Total };
            //#endregion
            //#region Q07
            ///* Order all products by UnitPrice ascending. Display ProductName and UnitPrice. */
            //var q07 = Source.ProductList.OrderBy(p => p.UnitPrice)
            //                            .Select(p => new { p.ProductName, p.UnitPrice });
            //#endregion

            //#region Q08
            ///* Order all products by UnitsInStock descending. 
            // * If two products have the same stock, order them by ProductName ascending*/

            //var q08 = Source.ProductList
            //    .OrderByDescending(p => p.UnitsInStock)
            //    .ThenBy(p => p.ProductName);
            //#endregion


            #endregion


            //1.Get all products from the "Seafood" category.Print each product's name and price. 

            // 1. هات كل المنتجات اللي من تصنيف "Seafood"
            Console.WriteLine("--- 1. Seafood Category ---");
            var q01 = Source.ProductList.Where(p => p.Category == "Seafood");
            foreach (var p in q01)
                Console.WriteLine($"{p.ProductName}: {p.UnitPrice}"); // طباعة الاسم والسعر

            //2.Get a list of only the product names from ProductList.Print
            //each name. 

            // 2. استخراج قائمة بأسماء المنتجات فقط (Projecting just names)
            Console.WriteLine("\n--- 2. Product Names Only ---");
            var q02 = Source.ProductList.Select(p => p.ProductName); // هنا بناخد الاسم بس
            foreach (var name in q02)
                Console.WriteLine(name);

            //3.Sort all products by UnitPrice(ascending). Print each
            //product's name and price. 

            // 3. ترتيب كل المنتجات حسب السعر من الصغير للكبير (Ascending)
            Console.WriteLine("\n--- 3. Sorted by Price (Asc) ---");
            var q03 = Source.ProductList.OrderBy(p => p.UnitPrice); // OrderBy هي اللي بترتب


            foreach (var p in q03)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            //4.Get all products where UnitPrice is between 10 and 30
            // 4. المنتجات اللي سعرها بين 10 و 30 (Range filter)
            Console.WriteLine("\n--- 4. Price between 10 & 30 ---");
            var q04 = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            foreach (var p in q04)
                Console.WriteLine($"{p.ProductName}: {p.UnitPrice}");

            //5.Get all products that are in stock(UnitsInStock > 0) and
            //belong to the "Condiments" category.


            // 5. المنتجات اللي موجودة في المخزن (Stock > 0) وتصنيفها "Condiments"
            Console.WriteLine("\n--- 5. In Stock Condiments ---");
            var q05 = Source.ProductList.Where(p => p.Category == "Condiments" && p.UnitsInStock > 0);
            foreach (var p in q05)
                Console.WriteLine(p.ProductName);

            //6.Create a new anonymous type with three properties: 
            //● Name → the product name
            //● Price → the unit price
            //● StockStatus → a string: "Available" if UnitsInStock > 0, 
            //otherwise "Out of Stock"
            //● Print the result.



            // 6. عمل نوع جديد (Anonymous Type) فيه الاسم والسعر وحالة المخزن كـ نص
            Console.WriteLine("\n--- 6. Anonymous Type with Status ---");
            var q06 = Source.ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                // لو Stock أكبر من صفر اكتب Available غير كدة اكتب Out of Stock
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });
            foreach (var item in q06)
                Console.WriteLine($"{item.Name} ({item.Price}) -> {item.StockStatus}");


            //7.Print each product's name along with its position (1-based) 
            //in the list. Expected format: 1.Chai, 2.Chang, etc.

            // 7. طباعة الاسم مع رقمه في اللستة (باستخدام الـ Index بتاع الـ Select)
            Console.WriteLine("\n--- 7. Name with Position ---");
            // index يبدأ من 0، عشان كدة بنزود 1 عشان يبقى (1-based)
            var q07 = Source.ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");
            foreach (var line in q07)
                Console.WriteLine(line);

            //8.Sort ProductList by Category ascending, then within each
            //category, sort by UnitPrice descending. 


            // 8. ترتيب مركب: حسب التصنيف (أ-ي) وبعدين جوه كل تصنيف رتب بالسعر (من الكبير للصغير)
            Console.WriteLine("\n--- 8. Category Asc / Price Desc ---");
            var q08 = Source.ProductList
                        .OrderBy(p => p.Category) // الترتيب الأول
                        .ThenByDescending(p => p.UnitPrice); // الترتيب الفرعي (ThenBy)
            foreach (var p in q08)
                Console.WriteLine($"[{p.Category}] {p.ProductName}: {p.UnitPrice}");

            //9.Get all products from the "Beverages" category, sorted by
            //UnitsInStock descending. Print name and stock. 


            // 9. مشروبات (Beverages) ومرتبة حسب الكمية في المخزن من الكتير للقليل
            Console.WriteLine("\n--- 9. Beverages by Stock Desc ---");
            var q09 = Source.ProductList
                        .Where(p => p.Category == "Beverages") // فلترة الأول
                        .OrderByDescending(p => p.UnitsInStock); // ترتيب تاني
            foreach (var p in q09)
                Console.WriteLine($"{p.ProductName}: {p.UnitsInStock}");

            //10.Using QUERY SYNTAX with a compound from clause, list
            //all orders placed in 1997 or later showing CustomerID and
            //OrderDate.
            // 10. استخدام الـ Query Syntax (طريقة الـ SQL) لجلب أوردرات سنة 1997 وما بعدها
            Console.WriteLine("\n--- 10. Query Syntax: Orders 1997+ ---");
            var q10 = from customer in Source.CustomerList // ادخل على قائمة العملاء
                      from order in customer.Orders       // وادخل جوه كل أوردر عند كل عميل (SelectMany)
                      where order.OrderDate.Year >= 1997   // شرط التاريخ
                      select new { customer.CustomerID, order.OrderDate }; // النتيجة اللي محتاجها

            foreach (var item in q10)
                Console.WriteLine($"ID: {item.CustomerID}, Date: {item.OrderDate.ToShortDateString()}");
            // --- السؤال 11: عرض رقم الترتيب بجانب اسم المنتج ---
            Console.WriteLine("--- 11. Position with ProductName ---");
            // بنستخدم الـ Overload بتاع Select اللي بيدينا الـ index (مكان العنصر)
            // الـ index بيبدأ من 0، فبنعمل index + 1 عشان الترقيم يبدأ من 1
            var q11 = Source.ProductList.Select((p, index) => new
            {
                Position = index + 1,
                Name = p.ProductName
            });

            foreach (var item in q11)
                Console.WriteLine($"{item.Position}. {item.Name}");


            // --- السؤال 12: ترتيب الكلمات حسب طولها ثم ترتيب أبجدي غير حساس لحالة الأحرف ---
            Console.WriteLine("\n--- 12. Sort by Length then Case-Insensitive ---");
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            // 1. OrderBy(s => s.Length): بيرتب الكلمات حسب عدد حروفها (من القصير للطويل)
            // 2. ThenBy(s => s, StringComparer.OrdinalIgnoreCase): 
            // الـ ThenBy بتستخدم للترتيب الثانوي، و StringComparer بيخلي "a" و "A" زي بعض في الترتيب
            var q12 = Arr.OrderBy(s => s.Length)
                         .ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

            foreach (var word in q12)
                Console.WriteLine(word);


            // --- السؤال 13: فلترة كلمات الأرقام اللي تاني حرف فيها 'i' ثم عكس الترتيب ---
            Console.WriteLine("\n--- 13. Second letter 'i' and Reversed ---");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            // 1. Where(d => d[1] == 'i'): بنوصل لتاني حرف عن طريق الـ Index [1] وبنتأكد إنه 'i'
            // 2. Reverse(): بتعكس ترتيب العناصر اللي طلعت من الفلترة (مش ترتيب الحروف جوه الكلمة)
            var q13 = digits.Where(d => d.Length > 1 && d[1] == 'i')
                            .Reverse();

            foreach (var d in q13)
                Console.WriteLine(d);
            Console.WriteLine("\nDone!");
            Console.ReadKey(); // عشان الشاشة متقفلش بسرعة

        }
    }
}
