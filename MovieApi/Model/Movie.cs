using System.ComponentModel.DataAnnotations;

namespace MovieApi.Model
{
    public class Movie
    {
        public int Id { get; set; }
        [Display(Name = "Movie Title")]
        public string Title { get; set; }   

        public string Director { get; set; }
        public  int ReleaseYear { get; set; }
    }
}
