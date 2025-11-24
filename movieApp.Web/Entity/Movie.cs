using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace movieApp.Web.Entity
{
  
        public class Movie
        {
            public int MovieId { get; set; }
            [Required]
            [StringLength(50, MinimumLength = 5, ErrorMessage = "fim başlığı 5-50 karakter arasında olmalı")]
            public string Title { get; set; }

            [Required]
            public string Description { get; set; }

            

            [Required]
            public string ImageUrl { get; set; }


        [Required]
        public Genre Genre { get; set; }
        public int? GenreId { get; set; }
        }
    
}
