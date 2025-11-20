using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieRatingWebsite.Data;
using MovieRatingWebsite.Models;
using System.Security.Claims;

namespace MovieRatingWebsite.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int movieId, int rating, string comment, string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                TempData["Error"] = "Please enter your name";
                return RedirectToAction("Details", "Movies", new { id = movieId });
            }

            var review = new Review
            {
                MovieId = movieId,
                UserId = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous" : "anonymous",
                UserName = userName,
                Rating = rating,
                Comment = string.IsNullOrEmpty(comment) ? "" : comment,
                ReviewDate = DateTime.Now
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Update movie average rating
            await UpdateMovieRating(movieId);

            TempData["Success"] = "Review submitted successfully!";
            return RedirectToAction("Details", "Movies", new { id = movieId });
        }

        // DELETE: Reviews/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                var movieId = review.MovieId;
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                // Update movie average rating
                await UpdateMovieRating(movieId);

                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        private async Task UpdateMovieRating(int movieId)
        {
            var movie = await _context.Movies.Include(m => m.Reviews).FirstOrDefaultAsync(m => m.Id == movieId);
            if (movie != null)
            {
                if (movie.Reviews.Any())
                {
                    movie.AverageRating = Math.Round(movie.Reviews.Average(r => r.Rating), 1);
                    movie.TotalReviews = movie.Reviews.Count;
                }
                else
                {
                    movie.AverageRating = 0;
                    movie.TotalReviews = 0;
                }
                await _context.SaveChangesAsync();
            }
        }
    }
}
