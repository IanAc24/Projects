using BookStore.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Collections.Generic;

namespace BookStore.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Book()
        {
            return View();
        }
        public IActionResult Books()
        {
            var bookList = BasicFunctions.GetAllBooksWithDetails();
            return View(bookList);
        }
        public IActionResult Authors()
        {
            var authorList = BasicFunctions.GetAllAuthors(); 
            return View(authorList); 
        }

        
        public IActionResult Genres()
        {
            var genreList = BasicFunctions.GetAllGenres(); 
            return View(genreList); 
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
