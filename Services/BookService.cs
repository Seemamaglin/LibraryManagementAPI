using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using LibraryManagementAPI.Data;

namespace LibraryManagementAPI.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public IEnumerable<Book> GetAllBooks()
    {
        return _bookRepository.GetAll();
    }

    public Book? GetBookById(int id)
    {
        return _bookRepository.GetBookById(id);
    }

    public void AddBook(Book book)
    {
        _bookRepository.Add(book);
    }

    public IEnumerable<Book> SearchByTitle(string title)
    {
        return _bookRepository.SearchByTitle(title);
    }

}