using BooksApp.Models;
using BooksApp.Services;
using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;

namespace BooksApp.Controllers
{
    [ApiController]
    [Route("api")]
    public class BookController : Controller
    {
        private IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost("books")]
        public IActionResult AddBook(Book book)
        {
            _bookService.AddBook(book);

            return Ok();
        }

        [HttpGet("books")]
        public IActionResult GetAllBooks()
        {
            var books = _bookService.GetAllBooks();
            
            return new JsonResult(books);
        }

        [HttpGet("books/{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            return new JsonResult(book);
        }

        [HttpPut("books/{id}")]
        public IActionResult UpdateBookId(int id, Book book) 
        {
            var success = _bookService.UpdateBookById(id, book);

            if (success) 
            {
                return Ok();
            }

            return NotFound();
        }

        [HttpDelete("books/{id}")]
        public IActionResult DeleteBookById(int id)
        {
            var success = _bookService.DeleteBookById(id);

            if (success)
            {
                return Ok();
            }

            return NotFound();
        }
    }
}
