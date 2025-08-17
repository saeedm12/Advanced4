using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced04
{
    public delegate object BookFuncDelegate(Book b);
    public class LibraryEngine
    {
     public static void ProcessBooks(List<Book> books , BookFuncDelegate func)
        {
            foreach (var book in books)
            {
             Console.WriteLine(func(book));
            }
        }
        public static void ProcessBooksBuiltIn(List<Book> books , Func<Book,object> func)
        {
            foreach (var book in books)
            {
                Console.WriteLine(func(book));  
            }
        }
    }
  
}
