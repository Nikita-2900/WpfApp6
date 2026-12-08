using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp6.Classes
{
    public class Client: User
    {
        public override void LogIn()
        {
            new Window2(this).Show();
        }
        public Client(string name, string login, string password)
        {
            Name = name;
            Login = login;
            Password = password;
        }
    }
}
