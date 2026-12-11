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
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        private Client _client;
        public Window2(Client cl)
        {
            InitializeComponent();
            _client = cl;
            name_block.Text = _client.Name;
            foreach (Book book in BookList.GetAll())
            {
                book_block.Text += $"{book.Title}\n";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _client.LogOut();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            book_block.Text = "";
            foreach (Book book in BookList.GetAll())
            {
                book_block.Text += $"{book.Title}\n";
            }
        }
    }
}
