using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp6.Classes
{
    public class Employer: User
    {
        public override void LogIn()
        {
            new Window1(this).Show();
        }
        public Employer(string name, string login, string password)
        {
            Name = name;
            Login = login;
            Password = password;
        }
    }
}
