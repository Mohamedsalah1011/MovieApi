using WebApp.Models;

namespace WebApp.Services
{
    public class MovieAPI
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MovieAPI(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        private HttpClient GetHttpClient()
        {
            var client = _httpClientFactory.CreateClient("WebAPI");
            // You can set default headers or other configurations here if needed
            return client;
        }

        public async Task<IEnumerable<Movie>> GetMoviesAsync()
        {
            var client = GetHttpClient();
            var respons = await client.GetAsync("api/movie");
            List<Movie>? movies = await client.GetFromJsonAsync<List<Movie>>("api/movie");

            if (movies == null)
            {
                throw new Exception("No movies found.");
            }

            return movies;
        }

        public async Task<Movie> GetMovieByIdAsync(int id)
        {
            var client = GetHttpClient();
            var movie = await client.GetFromJsonAsync<Movie>($"api/movie/{id}");

            if (movie == null)
            {
                throw new Exception($"Movie with ID {id} not found.");
            }

            return movie;
        }

        public async Task<Movie> AddMovieAsync(Movie movie)
        {
            var client = GetHttpClient();
            await client.PostAsJsonAsync("api/movie", movie);
            return movie;
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            var client = GetHttpClient();
            var response = await client.PutAsJsonAsync($"api/movie/{movie.Id}", movie);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to update movie with ID {movie.Id}. Status code: {response.StatusCode}");
            }
        }

        public async Task DeleteMovieAsync(int id)
        {
            var client = GetHttpClient();
            var response = await client.DeleteAsync($"api/movie/{id}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to delete movie with ID {id}. Status code: {response.StatusCode}");
            }
        }
    }
}
