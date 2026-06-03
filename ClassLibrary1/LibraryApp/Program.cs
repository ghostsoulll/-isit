using System;
using LibraryApp;

class Program
{
    static void Main()
    {
        var manager = new LibraryManager();
        manager.LoadData(); 

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== Система учёта книг в библиотеке ===");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Добавить читателя");
            Console.WriteLine("3. Выдать книгу");
            Console.WriteLine("4. Вернуть книгу");
            Console.WriteLine("5. Информация о книге");
            Console.WriteLine("6. Информация о читателе");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddBook(manager);
                    break;
                case "2":
                    AddReader(manager);
                    break;
                case "3":
                    IssueBook(manager);
                    break;
                case "4":
                    ReturnBook(manager);
                    break;
                case "5":
                    GetBookInfo(manager);
                    break;
                case "6":
                    GetReaderInfo(manager);
                    break;
                case "0":
                    manager.SaveData();
                    Console.WriteLine("Данные сохранены. До свидания!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Неверный ввод. Попробуйте снова.");
                    break;
            }
        }
    }

    static void AddBook(LibraryManager manager)
    {
        Console.Write("Название книги: ");
        string title = Console.ReadLine() ?? "";
        Console.Write("Автор: ");
        string author = Console.ReadLine() ?? "";
        Console.Write("Год издания: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Некорректный год.");
            return;
        }
        manager.AddBook(title, author, year);
        Console.WriteLine("Книга добавлена.");
    }

    static void AddReader(LibraryManager manager)
    {
        Console.Write("Имя читателя: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        manager.AddReader(name, email);
        Console.WriteLine("Читатель добавлен.");
    }

    static void IssueBook(LibraryManager manager)
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out int bookId))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }
        Console.Write("ID читателя: ");
        if (!int.TryParse(Console.ReadLine(), out int readerId))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }
        bool success = manager.IssueBook(bookId, readerId, DateTime.Now);
        if (success)
            Console.WriteLine("Книга выдана.");
        else
            Console.WriteLine("Не удалось выдать книгу. Проверьте ID книги, ID читателя и доступность книги.");
    }

    static void ReturnBook(LibraryManager manager)
    {
        Console.Write("ID выдачи (IssuedBookId): ");
        if (!int.TryParse(Console.ReadLine(), out int issuedBookId))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }
        bool success = manager.ReturnBook(issuedBookId, DateTime.Now);
        if (success)
            Console.WriteLine("Книга возвращена.");
        else
            Console.WriteLine("Не удалось вернуть книгу. Проверьте, что выдача существует и ещё не возвращена.");
    }

    static void GetBookInfo(LibraryManager manager)
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out int bookId))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }
        manager.GetBookInfo(bookId);
    }

    static void GetReaderInfo(LibraryManager manager)
    {
        Console.Write("ID читателя: ");
        if (!int.TryParse(Console.ReadLine(), out int readerId))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }
        manager.GetReaderInfo(readerId);
    }
}
