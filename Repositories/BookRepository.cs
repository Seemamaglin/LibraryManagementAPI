using LibraryManagementAPI.Models;
using LibraryManagementAPI.Data;
using LibraryManagementAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPI.Repositories;

public class BookRepository : IBookRepository 
{
    private readonly LibraryDbContext _context;

    //before DI
    // public BookRepository()
    // {
    //     _context = new LibraryDbContext();
    // }

    // Constructor
    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Book> GetAll()
    {
        return _context.Books.ToList();
    }

    public Book? GetBookById(int id)
    {
        return _context.Books.FirstOrDefault(b => b.Id ==id);
    }

    public void Add(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public IEnumerable<Book> SearchByTitle(string title)
    {
        return _context.Books
            .Where(b => b.Title.ToLower().Contains(title.ToLower()))
            .ToList();
    }
}

