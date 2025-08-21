using Microsoft.AspNetCore.Mvc;
using MovieApi.Data;
using MovieApi.Model;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IRepository<Movie> _repository;

        public MovieController(IRepository<Movie> repository)
        {
            _repository = repository;
        }
        [HttpGet]

        public ActionResult<IEnumerable<Movie>> GetAllMovies()
        {
            var movies = _repository.GetAll();
            return movies.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Movie> GetMovieById(int id)
        {
            var existingMovie = _repository.GetByID(id);
            if (existingMovie == null)
            {
                return NotFound($"Movie with ID {id} not found. ");
            }
            return Ok(existingMovie);
        }
        [HttpPost]
        public ActionResult<Movie> CreateMovie(Movie movie)
        {
            if (movie == null)
            {
                return BadRequest("Movie cannot be null. ");
            }
            _repository.Add(movie);
            return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, movie);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateMovie(Movie movie)
        {
            if (movie == null)
            {
                return BadRequest("Movie cannot be null.");
            }

            try
            {
                _repository.Update(movie);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteMovie(int id)
        {
            try
            {
                _repository.Delete(id);
                return NoContent(); 
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message); 
            }
        }

    }
}