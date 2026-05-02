using System.ComponentModel.DataAnnotations;

namespace HyggyProject.Models.Dto
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public string? FullName { get; set; }
        public string? Name { get; set; }
        public bool SubscribeToNews { get; set; }
        public bool FindPastOrders { get; set; }
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class ConfirmEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;
    }

    public class EmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class UserProfileDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? FullName { get; set; }
        public string? LastName { get; set; }
        public string? Surname { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? Avatar { get; set; }
        public string? Phone { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? Group { get; set; }
        public bool SubscribeToNews { get; set; }
        public bool FindPastOrders { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<int> Favorites { get; set; } = new();
    }

    public class UserProfileUpdateDto
    {
        public string? Name { get; set; }
        public string? FullName { get; set; }
        public string? LastName { get; set; }
        public string? Surname { get; set; }
        public string? Email { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? Avatar { get; set; }
        public string? Phone { get; set; }
        public bool? SubscribeToNews { get; set; }
        public bool? FindPastOrders { get; set; }
        public List<int>? Favorites { get; set; }
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public UserProfileDto User { get; set; } = new();
    }
}
