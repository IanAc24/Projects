using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using BookStore;
using BookStore.Models;

namespace BookStore.WebApp.Helpers
{
    public class DropDownFormatter
    {
        public static SelectList FormatAuthors()
        {
            var authors = BasicFunctions.GetAllAuthors() ?? new List<Author>();
            return new SelectList(
                authors.OrderBy(a => a.AuthorLast)
                       .ToDictionary(a => a.AuthorId, a => $"{a.AuthorLast}, {a.AuthorFirst}"),
                "Key",
                "Value"
            );
        }

        public static SelectList FormatGenres()
        {
            var genres = BasicFunctions.GetAllGenres() ?? new List<Genre>();
            return new SelectList(
                genres.OrderBy(g => g.GenreType)
                      .ToDictionary(g => g.GenreId, g => g.GenreType),
                "Key",
                "Value"
            );
        }
    }
}
