using System;
namespace LibraryApp.Models;
    public class RetBooks
{
    public int Id { get; set; }
    public DateTime ReturnDate { get; set; }

     public int IssuedBookId { get; set; } 

}