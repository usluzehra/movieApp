using Microsoft.AspNetCore.Mvc;
using movieApp.Web.Entity;
using movieApp.Web.Models;
using System.Collections.Generic;

namespace movieApp.Web.Models
{
    public class MovieViewModel
    {
        public List<Movie> Movies { get; set; }

    }  
}
