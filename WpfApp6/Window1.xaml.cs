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
            _employer = emp;
            name_block.Text = _employer.Name;
            foreach (Book book in BookList.GetAll())
            {
                book_block.Text += $"{book.Title} | {book.Description}  | {book.Author}  | {book.ImageBook}\n";
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {



            _employer.LogOut();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            new Window3(_employer).Show();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            book_block.Text = "";
            foreach (Book book in BookList.GetAll())
            {
                book_block.Text += $"{book.Title} | {book.Description}  | {book.Author}  | {book.ImageBook}\n";
            }
        }
    }
}
