namespace Advanced_03
{
    internal class Program
    {
        public delegate string BookDelegate (Book book);
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("12345", "Route", new string[] { "bassem", "kamil" }, new DateTime(2025, 8, 30), 200),
                new Book("56789", "ecstasy", new string[] { "abdullah" }, new DateTime(2020, 7, 27), 500)
            };

            #region user define delegate
            BookDelegate bookDelegate = Book.GetTitle;
            //LibraryEngine.ProcessBooks(books, new Func<Book, string>(bookDelegate));
            //Console.WriteLine();

            //bookDelegate = Book.GetPrice;
            //LibraryEngine.ProcessBooks(books, new Func<Book, string>(bookDelegate));
            //Console.WriteLine();

            //bookDelegate = Book.GetAuthor;
            //LibraryEngine.ProcessBooks(books, new Func<Book, string>(bookDelegate));
            #endregion

            #region BCL delegate
            //Func<Book, string> func = Book.GetPrice;
            //LibraryEngine.ProcessBooks(books, func);
            //Console.WriteLine();

            //func = Book.GetTitle;
            //LibraryEngine.ProcessBooks(books, func);
            //Console.WriteLine();

            //func = Book.GetAuthor;
            //LibraryEngine.ProcessBooks(books, func);
            #endregion

            #region Anonymous Method (GetISBN)
            //Func<Book, string> Anonymous = delegate (Book b) { return $"ISBN of book is : {b.ISBN}"; };
            //LibraryEngine.ProcessBooks(books, Anonymous);
            #endregion

            #region  Lambda Expression (GetPublicationDate)
            //Func<Book , string> Lambda =  (Book b) => { return b.PublicationDate.ToShortTimeString(); };
            //LibraryEngine.ProcessBooks(books, Lambda);
            #endregion
        }
    }
}
