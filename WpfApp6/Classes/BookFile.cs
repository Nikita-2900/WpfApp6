using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace WpfApp6.Classes
{
    public static class BookFile
    {
        public static string path = "bookList.txt";
        public static string text = "";
        public static void Load()
        {
            text += "Книга1 | Описание1 | Автор1 | Описание1\n";
            text += "Книга2 | Описание2 | Автор2 | Описание2\n";
            text += "Книга3 | Описание3 | Автор3 | Описание3\n";
            text += "Книга4 | Описание4 | Автор4 | Описание4\n";
            text += "Книга5 | Описание5 | Автор5 | Описание5\n";
            File.WriteAllText(path, text);
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] user = line.Split("|", StringSplitOptions.TrimEntries);
                BookList.AddBook(user[0], user[1], user[2], user[3]);
            }
        }
        public static void ReadAdd()
        {
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] user = line.Split("|", StringSplitOptions.TrimEntries);
                BookList.AddBook(user[0], user[1], user[2], user[3]);
            }
        }
        public static void AddBook(string title, string description, string author, string imageBook)
        {
            string text2 = $"{title} | {description}  | {author}  | {imageBook}\n";
            File.AppendAllText(path, text2);
        }
        public static void Save()
        {
            BookList.ClearAll();
            BookFile.ReadAdd();
        }
        public static void EditBook(string oldtitle, string title, string description, string author, string imageBook)
        {
            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] user = lines[i].Split("|", StringSplitOptions.TrimEntries);
                if (user[0] == oldtitle)
                {
                    lines[i] = $"{title} | {description}  | {author}  | {imageBook}";
                }
            }
            File.WriteAllText(path, string.Empty);
            foreach (string line2 in lines)
            {
                File.AppendAllText(path, $"{line2}\n");
            }


        }
        public static void DeleteBook(string title)
        {
            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] user = lines[i].Split("|", StringSplitOptions.TrimEntries);
                if (user[0] == title)
                {
                    lines[i] = "";
                }
            }
            File.WriteAllText(path, string.Empty);
            foreach (string line2 in lines)
            {
                if (line2 != "")
                {
                    File.AppendAllText(path, $"{line2}\n");
                }
            }

        }
        static BookFile()
        {

        }
    }
}
