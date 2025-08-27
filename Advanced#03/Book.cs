using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_03
{
    internal class Book
    {

        public string  ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }  



        public Book(string iSBN, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"title : {Title}\n author : {Authors}";
        }

        public static string GetTitle(Book b)
        {
            return $"Book title is : {b.Title}"  ;
        }

        public static string GetAuthor(Book b)
        {
            string? result = "";
            foreach(var item in b.Authors)
            {
                if(result.Length > 0)
                {                 
                    result+= ", " ;
                }
                    result += item;
            }
            return result ;
        }

        public static string GetPrice(Book b)
        {
            return $"price of book is : {b.Price.ToString()} "; 
        }
    }
}
