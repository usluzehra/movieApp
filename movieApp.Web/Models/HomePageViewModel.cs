using movieApp.Web.Entity;
using movieApp.Web.Models;
using System.Collections.Generic;

namespace movieApp.Web.Models
{
    public class HomePageViewModel
    {
        public List<Movie> PopularMovies { get; set; }
    }
}
