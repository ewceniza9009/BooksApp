using BooksApp.Data;
using BooksApp.Models;

namespace BooksApp.Services
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        Book? GetBookById(int id);
        void AddBook(Book book);

        //Other Methods
        bool UpdateBookById(int id, Book book);
        bool DeleteBookById(int id);


    }

    public class BookService : IBookService
    {
        BookContext _bookContext;
        public BookService(BookContext bookContext)
        {
            _bookContext = bookContext;
        }

        public void AddBook(Book book)
        {
            _bookContext.Books.Add(book);
            _bookContext.SaveChanges();
        }

        public List<Book> GetAllBooks()
        {
            return _bookContext.Books.ToList();
        }

        public Book? GetBookById(int id)
        {
            return _bookContext.Books.Find(id);
        }       

        public bool UpdateBookById(int id, Book book)
        {
            var bookFound = _bookContext.Books.Find(id);

            if (bookFound is not null) 
            {
                //We can use automapper on this...
                bookFound.Title = book.Title;
                bookFound.Author = book.Author;
                bookFound.YearPublished = book.YearPublished;

                _bookContext.SaveChanges();

                return true;
            }

            return false;
        }

        public bool DeleteBookById(int id)
        {
            var bookFound = _bookContext.Books.Find(id);

            if (bookFound is not null)
            {
                _bookContext.Books.Remove(bookFound);
                _bookContext.SaveChanges();

                return true;
            }

            return false;
        }
    }
}
