using BooksApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BooksApp.Data
{
    public class BookContext : DbContext
    {
        public BookContext(DbContextOptions<BookContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "The Lord of the Rings", Author = "J.R.R. Tolkien", YearPublished = 1954},
                new Book { Id = 2, Title = "A Song of Ice and Fire", Author = "George R.R. Martin", YearPublished = 1996 },
                new Book { Id = 3, Title = "The General Theory of Employment, Interest and Money", Author = "John Maynard Keynes", YearPublished = 1936 }
            );
        }
    }
}
