namespace Advanced04
{
    internal class Program
    {
        static void Main()
        {
            #region Problem1
            //    List<Book> library = new List<Book>
            //{
            //    new Book("111", "C# Basics", new string[]{"John Doe"}, new DateTime(2021, 5, 1), 99.99m),
            //    new Book("222", "Advanced C#", new string[]{"Jane Smith"}, new DateTime(2023, 3, 10), 150m),
            //    new Book("333", "Databases", new string[]{"Ali", "Sara"}, new DateTime(2020, 1, 15), 80m)
            //};
            //    Console.WriteLine("=== Using User Defined Delegate (GetTitle) ===");
            //    LibraryEngine.ProcessBooks(library, new BookFuncDelegate(BookFunctions.GetTitle));
            //    Console.WriteLine("\n=== Using Built-in Func Delegate (GetPrice) ===");
            //    LibraryEngine.ProcessBooksBuiltIn(library, BookFunctions.GetPrice);
            //    Console.WriteLine("\n=== Using Anonymous Method (GetISBN) ===");
            //    LibraryEngine.ProcessBooksBuiltIn(library, delegate (Book book) { return book.ISBN; });
            //    LibraryEngine.ProcessBooksBuiltIn(library,book=>book.ISBN);
            #endregion


            #region Problem2
            //MyList<int> numbers = new MyList<int>();
            //numbers.Add(10);
            //numbers.Add(20);
            //numbers.Add(30);
            //numbers.Add(40);
            //numbers.Add(50);

            //Console.WriteLine("Exists > 25? " + numbers.Exists(n => n > 25));
            //Console.WriteLine("Find > 25: " + numbers.Find(n => n > 25));

            //var all = numbers.FindAll(n => n > 25);
            //Console.WriteLine("FindAll > 25: " + string.Join(", ", all));

            //Console.WriteLine("FindIndex > 25: " + numbers.FindIndex(n => n > 25));
            //Console.WriteLine("FindLast > 25: " + numbers.FindLast(n => n > 25));
            //Console.WriteLine("FindLastIndex > 25: " + numbers.FindLastIndex(n => n > 25));

            //Console.WriteLine("ForEach: ");
            //numbers.ForEach(n => Console.WriteLine("Value: " + n));

            //Console.WriteLine("TrueForAll > 5? " + numbers.TrueForAll(n => n > 5));
            #endregion

        }
    }
}
