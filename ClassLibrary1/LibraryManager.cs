using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using LibraryApp.Models;

namespace LibraryApp;

public class LibraryManager
{
    public List<Books> Books { get; set; } = new List<Books>();
    public List<Readers> Readers { get; set; } = new List<Readers>();
    public List<IssBooks> IssuedBooks { get; set; } = new List<IssBooks>();
    public List<RetBooks> ReturnedBooks { get; set; } = new List<RetBooks>();

    private int nextBookId = 1;
    private int nextReaderId = 1;
    private int nextIssuedId = 1;
    private int nextReturnId = 1;

    public void SaveData(string filePath = "library.json")
{
    var storage = new StorageData
    {
        Books = this.Books,
        Readers = this.Readers,
        IssuedBooks = this.IssuedBooks,
        ReturnedBooks = this.ReturnedBooks,
        NextBookId = this.nextBookId,
        NextReaderId = this.nextReaderId,
        NextIssuedId = this.nextIssuedId,
        NextReturnId = this.nextReturnId
    };
    
    var options = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(storage, options);
    File.WriteAllText(filePath, json);
}
    public void LoadData(string filePath = "library.json")
{
    if (!File.Exists(filePath))
        return; 
    
    string json = File.ReadAllText(filePath);
    var storage = JsonSerializer.Deserialize<StorageData>(json);
    
    if (storage != null)
    {
        this.Books = storage.Books ?? new List<Books>();
        this.Readers = storage.Readers ?? new List<Readers>();
        this.IssuedBooks = storage.IssuedBooks ?? new List<IssBooks>();
        this.ReturnedBooks = storage.ReturnedBooks ?? new List<RetBooks>();
        this.nextBookId = storage.NextBookId;
        this.nextReaderId = storage.NextReaderId;
        this.nextIssuedId = storage.NextIssuedId;
        this.nextReturnId = storage.NextReturnId;
    }
}

    
    public void AddBook(string title, string author, int year)
    {
        Books.Add(new Books
        {
            Id = nextBookId++,
            Title = title,
            Author = author,
            Year = year
        }
        );
    }
    public void AddReader(string name, string email)
    {
        Readers.Add(new Models.Readers
        {
            Id = nextReaderId++,
            Name = name,
            Email = email
        });
    }
    public bool IsBookAvailable(int bookId)
    {
        var issuances = IssuedBooks.Where(i => i.BookId == bookId);

        bool hasUnreturned = issuances.Any(issue =>
        !ReturnedBooks.Any(ret => ret.IssuedBookId == issue.Id)
        );

         return !hasUnreturned;
    }
    public bool IssueBook(int bookId, int readerId, DateTime issueDate)
    {
        bool bookExists = Books.Any(b => b.Id == bookId);
        
        bool readerExists = Readers.Any(r => r.Id == readerId);

        bool available = IsBookAvailable(bookId);

        if(bookExists && readerExists && available)
        {
            var newIssued = new IssBooks{
                Id = nextIssuedId++,
                BookId = bookId,
                ReaderId = readerId,
                IssueDate = issueDate
            };
            IssuedBooks.Add(newIssued);
            return true;
        }

        return false;
    }
    public bool ReturnBook(int issuedBookId, DateTime returnDate)
    {
        bool issuanceExists = IssuedBooks.Any(i => i.Id == issuedBookId);
        
        bool alreadyReturned = ReturnedBooks.Any(r => r.IssuedBookId == issuedBookId);

        if (issuanceExists && !alreadyReturned)
        {
            var newReturn = new RetBooks
            {
                Id = nextReturnId++,
                IssuedBookId = issuedBookId,
                ReturnDate = returnDate
            };
            ReturnedBooks.Add(newReturn);
            return true;
        }
        return false;
    }
    public void GetBookInfo(int bookId)
    {
        var book = Books.FirstOrDefault(b => b.Id == bookId);

        if (book == null)
        {
            Console.WriteLine($"Книга с ID {bookId} не найдена.");
            return;
        }

        bool available = IsBookAvailable(bookId);
        string status = available ? "Доступна": "Выдана";

        Console.WriteLine($"ID: {book.Id}");
        Console.WriteLine($"Название: {book.Title}");
        Console.WriteLine($"Автор: {book.Author}");
        Console.WriteLine($"Год: {book.Year}");
        Console.WriteLine($"Статус: {status}");
    }
    public void GetReaderInfo(int readerId)
    {
        var reader = Readers.FirstOrDefault(r => r.Id == readerId);
        
        if (reader == null)
        {
            Console.WriteLine($"Читатель с ID {readerId} не найден.");
            return;
        }

        Console.WriteLine($"ID читателя: {readerId}");
        Console.WriteLine($"Имя: {reader.Name}");
        Console.WriteLine($"Email: {reader.Email}");
        Console.WriteLine();

        var activeIssuances = IssuedBooks.Where(i => i.ReaderId == readerId && 
        !ReturnedBooks.Any(r => r.IssuedBookId == i.Id)).ToList();

        if (activeIssuances.Count == 0)
    {
        Console.WriteLine("На руках нет книг.");
    }
    else
    {
        Console.WriteLine("Книги на руках:");
        foreach (var issuance in activeIssuances)
        {
            var book = Books.FirstOrDefault(b => b.Id == issuance.BookId);
            if (book != null)
            {
                Console.WriteLine($"  - {book.Title} (ID книги: {book.Id}, дата выдачи: {issuance.IssueDate:dd.MM.yyyy})");
            }
            else
            {
                Console.WriteLine($"  - Книга с ID {issuance.BookId} не найдена (ошибка данных)");
            }
        }
    }
    }

    private class StorageData
    {
        public List<Books> Books { get; set; } = new();
        public List<Readers> Readers { get; set; } = new();
        public List<IssBooks> IssuedBooks { get; set; } = new();
        public List<RetBooks> ReturnedBooks { get; set; } = new();
        public int NextBookId { get; set; }
        public int NextReaderId { get; set; }
        public int NextIssuedId { get; set; }
        public int NextReturnId { get; set; }
    }
}