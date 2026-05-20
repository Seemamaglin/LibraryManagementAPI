using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Interfaces;

public interface IBookRepository 
{
    IEnumerable<Book> GetAll();
    Book? GetBookById(int id);
    void Add(Book book);
    IEnumerable<Book> SearchByTitle(string title);
}
        