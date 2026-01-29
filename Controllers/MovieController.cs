using asp.net_exercise_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace asp.net_exercise_1.Controllers
{
    public class MovieController : Controller
    {
        private static List<MovieViewModel> _movies = new List<MovieViewModel>();
        public IActionResult Index()
        {
            MovieViewModel initMovie = new MovieViewModel
            {
                Title = "Inception",
                Director = "Christopher Nolan",
                Year = 2010,
                Image = "https://png.pngtree.com/template/20220118/ourmid/pngtree-movie-poster-background-psd-template-image_811769.jpg"
            };
            _movies.Add(initMovie);
            return View(_movies); 
        }
        public IActionResult Create()
        {
            var movieVM = new MovieViewModel();
            return View(movieVM);
        }
        public IActionResult CreateMovie(MovieViewModel movie)
        {
            _movies.Add(movie);
            return RedirectToAction(nameof(Index));
        }
    }
}
