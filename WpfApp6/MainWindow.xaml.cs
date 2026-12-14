using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp6.Classes;

namespace WpfApp6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //foreach ( Book book in d.books )
            //{
            //    Console.WriteLine(book.Title);
            //}
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            string log = login_box.Text;
            string pass = password_box.Text;
            foreach(User user in UserFile.users) 
            { 
                if (user.Login == log && user.Password == pass)
                {
                    err = 1;
                    user.LogIn();
                    break;
                }
            }
            if (err == 0)
            {
                error_box.Text = $"Неверный логин или пароль";
            }
            else if (err != 1)
            {
                error_box.Text = "Что-то пошло не так";
            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            new Window4().Show();
        }
    }
}