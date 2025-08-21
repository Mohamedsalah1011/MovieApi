using MovieApi.Model;

namespace MovieApi.Data
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();
        T GetByID(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void Delete(int id);
    }

    public class Repo : IRepository<Movie>
    {
        public static List<Movie> _movies = new List<Movie>
        {
               new Movie { Id = 1, Title = "Inception", Director = "Christopher Nolan", ReleaseYear = 2010 },
               new Movie { Id = 2, Title = "The Matrix", Director = "Lana Wachowski, Lilly Wachowski", ReleaseYear = 1999 },
               new Movie { Id = 3, Title = "Interstellar", Director = "Christopher Nolan", ReleaseYear = 2014 }
        };


        public IEnumerable<Movie> GetAll()
        {
            return _movies;
        }

        public Movie GetById(int id)
        {
            var movie = _movies.FirstOrDefault(x => x.Id == id);
            if (movie == null)
            {
                throw new KeyNotFoundException($"MOvie with ID {id} not found");

            }
            return movie;
        }

        public void Add(Movie movie)
        {
            _movies.Add(movie);
        }

        public void Delete(int id)
        {
            var movie = _movies.FirstOrDefault(x => x.Id == id);
            if (movie == null)
            {
                throw new KeyNotFoundException($"MOvie with ID {id} not found");

            }
            _movies.Remove(movie);
        }

        public void Update(Movie entity)
        {
            var existingmovie = _movies.FirstOrDefault(x => x.Id == entity.Id);
            if (existingmovie == null)
            {
                throw new KeyNotFoundException($"Movie with ID {entity.Id} not found");

            }
            existingmovie.Title = entity.Title;
            existingmovie.Director = entity.Director;
            existingmovie.ReleaseYear = entity.ReleaseYear;
        }

        public Movie GetByID(int id)
        {
            throw new NotImplementedException();
        }

        public void Delete(Movie entity)
        {
            throw new NotImplementedException();
        }
    }
}
