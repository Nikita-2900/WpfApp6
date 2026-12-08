using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp6.Classes
{
    internal class Book
    {
        public string Title {get; private set;}
        public string Description {get; private set;}
        public string Author {get; private set;}
        public string ImageBook {get; private set;}
        public Book(string title, string description, string author, string imageBook)
        {
            Title = title;
            Description = description;
            Author = author;
            ImageBook = imageBook;
        }
    }
}
