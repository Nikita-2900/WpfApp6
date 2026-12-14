using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;
using WpfApp6.Classes;

namespace WpfApp6
{
    public static class UserFile
    {
        public static string path = "userList.txt";
        public static string text = "";
        public static List<User> users = new List<User>();
        public static void Load()
        {
            text += "Сотрудник1 | admin1 | bbb1 | admin\n";
            text += "Сотрудник2 | admin2 | bbb2 | admin\n";
            text += "Сотрудник3 | admin3 | bbb3 | admin\n";
            text += "Клиент1 | client1 | aaa1 | client\n";
            text += "Клиент2 | client2 | aaa2 | client\n";
            text += "Клиент3 | client3 | aaa3 | client\n";
            text += "Клиент4 | client4 | aaa4 | client\n";
            text += "Клиент5 | client5 | aaa5 | client\n";
            File.WriteAllText(path, text);
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] user = line.Split("|", StringSplitOptions.TrimEntries);
                if (user[3] == "admin")
                {
                    users.Add(new Employer(user[0], user[1], user[2]));
                }
                else if (user[3] == "client")
                {
                    users.Add(new Client(user[0], user[1], user[2]));
                }
            }
        }
        public static void Save()
        {
            users = new List<User>();
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] user = line.Split("|", StringSplitOptions.TrimEntries);
                if (user[3] == "admin")
                {
                    users.Add(new Employer(user[0], user[1], user[2]));
                }
                else if (user[3] == "client")
                {
                    users.Add(new Client(user[0], user[1], user[2]));
                }
            }
        }
        public static void EditPassword(string login, string password)
        {
            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] user = lines[i].Split("|", StringSplitOptions.TrimEntries);
                if (user[1] == login)
                {
                    lines[i] = $"{user[0]} | {user[1]} | {password} | {user[3]}";
                }
            }
            File.WriteAllText(path, string.Empty);
            foreach (string line2 in lines)
            {
                File.AppendAllText(path, $"{line2}\n");
            }
        }
        public static void AddUser(string username, string login, string password)
        {
            File.AppendAllText(path, $"{username} | {login} | {password} | client");
        }
    }
}
