using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly MovieAPI movieAPI;

        private readonly MovieAPI _movieAPI;

        public MovieController(MovieAPI movieAPI)
        {
            _movieAPI = movieAPI;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _movieAPI.GetMoviesAsync();
            return View(movies);
        }
    }
}
