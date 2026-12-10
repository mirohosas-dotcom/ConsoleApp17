using System;
namespace ConsoleApp17
{
    class BookList
    {
        private ArrayList books = new ArrayList();

        public int Count
        {
            get { return books.Count; }
        }

        public string this[int index]
        {
            get { return books[index].ToString(); }
        }

        public bool Contains(string book)
        {
            return books.Contains(book);
        }

        public static BookList operator +(BookList list, string book)
        {
            list.books.Add(book);
            return list;
        }

        public static BookList operator -(BookList list, string book)
        {
            list.books.Remove(book);
            return list;
        }

        public void ShowBooks()
        {
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BookList list = new BookList();

            list += "Кобзар";
            list += "Гаррі Поттер";
            list += "Маленький принц";

            Console.WriteLine("Список книг:");
            list.ShowBooks();

            Console.WriteLine("Перша книга: " + list[0]);

            Console.WriteLine("Чи є Кобзар: " + list.Contains("Кобзар"));

            list -= "Гаррі Поттер";

            Console.WriteLine("Після видалення:");
            list.ShowBooks();

            Console.WriteLine("Кількість книг: " + list.Count);
        }
    }
}