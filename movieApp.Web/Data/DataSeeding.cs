using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using movieApp.Web.Entity;
using System.Collections.Generic;
using System.Linq;

namespace movieApp.Web.Data
{
    public  static class DataSeeding
    {
        public static void Seed(IApplicationBuilder app)
        {
            var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetService<MovieContext>();

            context.Database.Migrate();

            if (context.Database.GetPendingMigrations().Count()==0)
            {
                if (context.Movies.Count() == 0)
                {
                    context.Movies.AddRange(new List<Movie>()
            {
                new Movie {
             
                    Title="film1",
                    Description="açıklama1",


                    ImageUrl="film1.jpg",
                    GenreId=1,
                },

                new Movie {
            
                    Title="film2",
                    Description="açıklama2",


                    ImageUrl="film2.jpg",
                    GenreId=2
                },
                new Movie {
            
                    Title="film3",
                    Description="açıklama3",


                    ImageUrl="film3.jpg",
                    GenreId=3

                },
                new Movie {
              
                    Title="film4",
                    Description="açıklama4",


                    ImageUrl="film1.jpg",
                    GenreId=1
                },

                new Movie {
               
                    Title="film5",
                    Description="açıklama2",


                    ImageUrl="film2.jpg",
                    GenreId=2
                },
                new Movie {
                 
                    Title="film6",
                    Description="açıklama3",

                    ImageUrl="film3.jpg",
                    GenreId=3
                }

            });
                }

                if (context.Genres.Count()==0)
                {
                    context.Genres.AddRange(
                        new List<Genre>()
            {
                 new Genre {Name="Macera"},
                new Genre {Name="Komedi"},
                new Genre { Name="Romantik"},
                new Genre { Name="Savaş"},
                new Genre { Name="Bilim Kurgu"},
            }
                        );
                }


                context.SaveChanges();
            }
        }
    }
}
