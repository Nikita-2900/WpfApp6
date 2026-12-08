using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp6.Classes
{
    internal class Department
    {
        public string Name { get; set; }
        public string Addres { get; set; }
        public List<Book> books { get; private set; }
        public Department(string name, string address) 
        { 
            books = new List<Book>();
            Name = name;
            Addres = address;
        }
    }
}
