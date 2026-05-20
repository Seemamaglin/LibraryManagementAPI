using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementAPI.Services;
using Microsoft.AspNetCore.Components.Web;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetAllBooks()
        {
            var books= _bookService.GetAllBooks();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
                return NotFound(new { message = $"Book with ID {id} not found." });
            return Ok(book);
        }

        [HttpPost]
        public ActionResult AddBook(Book book)
        {
            try
            {
                if (string.IsNullOrEmpty(book.Title))
                {
                    return BadRequest(new { message = "Title is required." });
                }
                else if (string.IsNullOrEmpty(book.Author))
                {
                    return BadRequest(new { message = "Author is required." });
                }
                else if (book.AvailableCopies < 0)
                {
                    return BadRequest(new { message = "AvailableCopies cannot be negative." });
                }
                _bookService.AddBook(book);
                return Created("", new { message = "Book added successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while adding the book.", error = ex.Message });
            }
        }
        [HttpGet("search")]
        public ActionResult<IEnumerable<Book>> SearchByTitle(string title)
        {
            if (string.IsNullOrEmpty(title))
                return BadRequest(new { message = "Title query parameter is required." });
            var books = _bookService.SearchByTitle(title);
            return Ok(books);
        }

    }
}