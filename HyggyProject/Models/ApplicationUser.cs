using Microsoft.AspNetCore.Identity;

namespace HyggyProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? Avatar { get; set; }
        public bool SubscribeToNews { get; set; }
        public bool FindPastOrders { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
