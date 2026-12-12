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
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class Window3 : Window
    {
        private Employer _employer;
        public Window3(Employer emp)
        {
            InitializeComponent();
            _employer = emp;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Title_Box.Text == "" || Description_Box.Text == "" || Author_Box.Text == "" || ImageBook_Box.Text == "")
            {
                Console_Block.Text = "Вы ввели не всю информацию";
            }
            else
            {
                BookFile.AddBook(Title_Box.Text, Description_Box.Text, Author_Box.Text, ImageBook_Box.Text);
                Console_Block.Text = "Книга добавлена";
            }
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            _employer.LogIn();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            bool x = false;
            foreach(Book b in BookList.GetAll())
            {
                if (b.Title == Title2_Box.Text)
                {
                    x = true;
                }
            }
            if (x)
            {
                BookList.RemoveByTitle(Title2_Box.Text);
                Console_Block.Text = "Книга удалена";
            }
            else
            {
                Console_Block.Text = "Книга не найдена";
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            bool x = false;
            foreach (Book b in BookList.GetAll())
            {
                if (b.Title == Title3_1_Box.Text)
                {
                    x = true;
                }
            }
            if (x)
            {
                if (Title3_Box.Text == "" || Description3_Box.Text == "" || Author3_Box.Text == "" || ImageBook3_Box.Text == "")
                {
                    Console_Block.Text = "Вы ввели не всю информацию";
                }
                else
                {
                    BookList.EditByTitle(Title3_1_Box.Text, Title3_Box.Text, Description3_Box.Text, Author3_Box.Text, ImageBook3_Box.Text);
                    Console_Block.Text = "Книга изменена";
                }
            }
            else
            {
                Console_Block.Text = "Книга не найдена";
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            BookFile.Save();
        }
    }
}
