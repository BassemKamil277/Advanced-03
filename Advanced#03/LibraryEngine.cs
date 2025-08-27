using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_03
{
    internal class LibraryEngine
    {

        public static void ProcessBooks(List<Book> BookList , Func<Book , string> fptr )
        {
            foreach (Book B in BookList)
            {
                Console.WriteLine(fptr(B));
            }
        }
    }
}
