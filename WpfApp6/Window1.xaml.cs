using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp6.Classes;

namespace WpfApp6
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private Employer _employer;
        public Window1(Employer emp)
        {
            InitializeComponent();
            Department d = new Department("Магазин1", "Адрес1");
            d.books.Add(new Book("Книга1", "Описание1", "Автор1", "Описание1"));
            d.books.Add(new Book("Книга2", "Описание2", "Автор2", "Описание2"));
            d.books.Add(new Book("Книга3", "Описание3", "Автор3", "Описание3"));
            d.books.Add(new Book("Книга4", "Описание4", "Автор4", "Описание4"));
            d.books.Add(new Book("Книга5", "Описание5", "Автор5", "Описание5"));
            _employer = emp;
            name_block.Text = _employer.Name;
            foreach (Book book in d.books)
            {
                book_block.Text += $"{book.Title} | {book.Description}  | {book.Author}  | {book.ImageBook}\n";
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _employer.LogOut();
        }

    }
}
