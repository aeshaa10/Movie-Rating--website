using System.ComponentModel.DataAnnotations;

namespace MovieRatingWebsite.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Genre { get; set; } = string.Empty;

        [Required]
        public string Director { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public double AverageRating { get; set; }

        public int TotalReviews { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
