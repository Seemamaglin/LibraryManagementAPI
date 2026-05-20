using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Interfaces
{
    public interface IBookService
    {
        IEnumerable<Book> GetAllBooks();
        Book? GetBookById(int id);
        void AddBook(Book book);
        IEnumerable<Book> SearchByTitle(string title);
    }
}