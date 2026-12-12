using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp6.Classes
{
    public static class BookList
    {
        public static Department d = new Department("Магазин1", "Адрес1");

        static BookList()
        {
            BookFile.Load();
        }
        public static void AddBook(string title, string description, string author, string imageBook)
        {
            d.books.Add(new Book(title, description, author, imageBook));
        }
        public static List<Book> GetAll()
        {
            return d.books;
        }
        public static void RemoveByTitle(string title)
        {
            for (int i = 0; i < d.books.Count; i++)
            {
                if (d.books[i].Title == title)
                {
                    d.books.RemoveAt(i);
                    return;
                }
            }
        }
        public static void EditByTitle(string oldtitle, string newtitle, string newdescription, string newauthor, string newImageBook)
        {
            for (int i = 0; i < d.books.Count; i++)
            {
                if (d.books[i].Title == oldtitle)
                {
                    d.books[i] = new Book(newtitle, newdescription, newauthor, newImageBook);
                    return;
                }
            }
        }
        public static void ClearAll()
        {
            d.books.Clear();
        }
    }
}
