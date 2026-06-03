using System;
namespace LibraryApp.Models;
    public class IssBooks
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int ReaderId { get; set; }
    public DateTime IssueDate { get; set; }
}