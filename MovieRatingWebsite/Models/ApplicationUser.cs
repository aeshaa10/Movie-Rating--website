using Microsoft.AspNetCore.Identity;

namespace MovieRatingWebsite.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; } = DateTime.Now;
    }
}
