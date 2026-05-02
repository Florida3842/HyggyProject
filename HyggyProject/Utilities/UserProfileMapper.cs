using HyggyProject.Models;
using HyggyProject.Models.Dto;

namespace HyggyProject.Utilities
{
    public static class UserProfileMapper
    {
        public static UserProfileDto Map(ApplicationUser user, string role, IEnumerable<int> favoriteIds)
        {
            var (firstName, lastName) = SplitName(user.FullName);

            return new UserProfileDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Name = firstName,
                FullName = user.FullName,
                LastName = lastName,
                Surname = lastName,
                City = user.City,
                Address = user.Address,
                Avatar = user.Avatar,
                Phone = user.PhoneNumber,
                Role = role,
                Group = role,
                SubscribeToNews = user.SubscribeToNews,
                FindPastOrders = user.FindPastOrders,
                CreatedAt = user.CreatedAt,
                Favorites = favoriteIds
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList()
            };
        }

        public static (string? FirstName, string? LastName) SplitName(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return (null, null);
            }

            var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 1 ? (parts[0], null) : (parts[0], parts[1]);
        }
    }
}
