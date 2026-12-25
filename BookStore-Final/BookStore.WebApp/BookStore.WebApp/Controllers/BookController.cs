using BookStore.Models;
using BookStore.WebApp.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStore.WebApp.Controllers
{
    public class BookController : Controller
    {
        
        public ActionResult Index()
        {
            var bookList = BasicFunctions.GetAllBooksWithDetails(); 
            return View(bookList);
        }

       
        public ActionResult Details(int id)
        {
            var book = BasicFunctions.GetBookWithDetailsById(id);
            return View(book);
        }

      
        public ActionResult Create()
        {
            
            ViewBag.AuthorId = DropDownFormatter.FormatAuthors();
            ViewBag.GenreId = DropDownFormatter.FormatGenres();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }


        public ActionResult Edit(int id)
        {
            var book = BasicFunctions.GetBookWithDetailsById(id);

            
            ViewBag.GenreId = new SelectList(
                BasicFunctions.GetAllGenres().ToDictionary(
                    genre => genre.GenreId,
                    genre => genre.GenreType
                ),
                "Key",
                "Value"
            );

            ViewBag.AuthorId = new SelectList(
                BasicFunctions.GetAllAuthors().ToDictionary(
                    author => author.AuthorId,
                    author => $"{author.AuthorLast}, {author.AuthorFirst}"
                ),
                "Key",
                "Value"
            );

            return View(book);
        }

        // POST: AdminController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Book bookToEdit)
        {
            try
            {
                BasicFunctions.EditBook(bookToEdit);
                return RedirectToAction("Admin", " Home");
            }
            catch
            {
                return View();
            }
        }

        // GET: AdminController/Delete/5
        public ActionResult Delete(int id)
        {
            var book = BasicFunctions.GetBookWithDetailsById(id);
            return View(book);
        }

        // POST: AdminController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Book book)
        {
            try
            {
                BasicFunctions.DeleteBook(book.BookId); 
                return RedirectToAction(nameof(Index)); 
            }
            catch
            {
                return View(book); 
            }
        }
    }
}
