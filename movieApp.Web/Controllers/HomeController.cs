using Microsoft.AspNetCore.Mvc;
using movieApp.Web.Data;
using movieApp.Web.Models;
using System.Collections.Generic;
using System.Linq;

namespace movieApp.Web.controllers
{
    public class HomeController : Controller
    {
        private readonly MovieContext _context;

        public HomeController(MovieContext context)
        {
            _context = context;

        }
        public IActionResult Index()
        {
            var model = new HomePageViewModel
            {
                PopularMovies = _context.Movies.ToList()
            };
            
            return View(model);
        }

        public IActionResult  About()
        {
            
            return View();
        }
    }
}
