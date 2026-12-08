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
        List<User> users = new List<User>();
        public MainWindow()
        {
            InitializeComponent();
            users.Add(new Employer("Сотрудник1", "admin1", "bbb1"));
            users.Add(new Employer("Сотрудник2", "admin2", "bbb2"));
            users.Add(new Employer("Сотрудник3", "admin3", "bbb3"));
            users.Add(new Client("Клиент1", "client1", "aaa1"));
            users.Add(new Client("Клиент2", "client2", "aaa2"));
            users.Add(new Client("Клиент3", "client3", "aaa3"));
            users.Add(new Client("Клиент4", "client4", "aaa4"));
            users.Add(new Client("Клиент5", "client5", "aaa5"));
            Department d = new Department("Магазин1", "Адрес1");
            d.books.Add(new Book("Книга1", "Описание1", "Автор1", "Описание1"));
            d.books.Add(new Book("Книга2", "Описание2", "Автор2", "Описание2"));
            d.books.Add(new Book("Книга3", "Описание3", "Автор3", "Описание3"));
            d.books.Add(new Book("Книга4", "Описание4", "Автор4", "Описание4"));
            d.books.Add(new Book("Книга5", "Описание5", "Автор5", "Описание5"));
            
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
            foreach(User user in users) 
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
            else
            {
                error_box.Text = "Что-то пошло не так";
            }

        }
    }
}