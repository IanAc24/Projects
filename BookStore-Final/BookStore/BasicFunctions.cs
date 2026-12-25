using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStore
{
    public class BasicFunctions
    {
        #region Book Functions

        public static Book? GetBookById(int bookId)
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Books.Find(bookId);
            }
        }

        public static List<Book> GetAllBooks()
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Books.ToList();
            }
        }

        public static List<Book> GetAllBooksWithDetails()
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Books
                    .Include(book => book.Author)
                    .Include(book => book.Genre)
                    .ToList();
            }
        }

        public static Book? GetBookWithDetailsById(int bookId)
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Books
                    .Include(book => book.Author)
                    .Include(book => book.Genre)
                    .FirstOrDefault(book => book.BookId == bookId);
            }
        }

        public static List<Book> GetBooksByAuthorLastName(string lastName)
        {
            using (var context = new Se407BookStoreContext())
            {
                var books = context.Authors
                    .Where(a => a.AuthorLast == lastName)
                    .Join(
                        context.Books,
                        author => author.AuthorId,
                        book => book.AuthorId,
                        (author, book) => book
                    )
                    .ToList();

                return books ?? new List<Book>(); // Ensure it doesn't return null
            }
        }

        public static void UpdateBook(int bookId, string updatedTitle, short updatedReleaseYear, Author updatedAuthor, Genre updatedGenre)
        {
            using (var context = new Se407BookStoreContext())
            {
                var bookToUpdate = GetBookById(bookId);

                if (bookToUpdate == null)
                {
                    throw new Exception($"Book with ID {bookId} not found.");
                }

                bookToUpdate.BookTitle = updatedTitle;
                bookToUpdate.YearOfRelease = updatedReleaseYear;
                bookToUpdate.Author = updatedAuthor;
                bookToUpdate.Genre = updatedGenre;

                context.Update(bookToUpdate);
                context.SaveChanges();
            }
        }

        public static void DeleteBook(int id)
        {
            try
            {
                using (var db = new Se407BookStoreContext())
                {
                    var bookToDelete = db.Books.Find(id);
                    if (bookToDelete != null)
                    {
                        db.Books.Remove(bookToDelete);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting book: {ex.Message}");
            }
        }

        public static void EditBook(Book book)
        {
            try
            {
                using (var db = new Se407BookStoreContext())
                {
                    db.Books.Update(book);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating book: {ex.Message}");
            }
        }

        #endregion

        #region Author Functions

        public static List<Author> GetAllAuthors()
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Authors.ToList();
            }
        }

        public static Author? GetAuthorById(int authorId)
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Authors.Find(authorId);
            }
        }

        public static void CreateAuthor(Author author)
        {
            using (var context = new Se407BookStoreContext())
            {
                context.Authors.Add(author);
                context.SaveChanges();
            }
        }

        public static void EditAuthor(Author author)
        {
            try
            {
                using (var context = new Se407BookStoreContext())
                {
                    context.Authors.Update(author);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating author: {ex.Message}");
            }
        }

        public static void DeleteAuthor(int authorId)
        {
            try
            {
                using (var context = new Se407BookStoreContext())
                {
                    var authorToDelete = context.Authors.Find(authorId);
                    if (authorToDelete != null)
                    {
                        context.Authors.Remove(authorToDelete);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting author: {ex.Message}");
            }
        }

        #endregion

        #region Genre Functions

        public static List<Genre> GetAllGenres()
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Genres.ToList();
            }
        }

        public static Genre? GetGenreById(int genreId)
        {
            using (var context = new Se407BookStoreContext())
            {
                return context.Genres.Find(genreId);
            }
        }

        public static void CreateGenre(Genre genre)
        {
            using (var context = new Se407BookStoreContext())
            {
                context.Genres.Add(genre);
                context.SaveChanges();
            }
        }

        public static void EditGenre(Genre genre)
        {
            try
            {
                using (var context = new Se407BookStoreContext())
                {
                    context.Genres.Update(genre);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating genre: {ex.Message}");
            }
        }

        public static void DeleteGenre(int genreId)
        {
            try
            {
                using (var context = new Se407BookStoreContext())
                {
                    var genreToDelete = context.Genres.Find(genreId);
                    if (genreToDelete != null)
                    {
                        context.Genres.Remove(genreToDelete);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting genre: {ex.Message}");
            }
        }

        #endregion
    }
}
