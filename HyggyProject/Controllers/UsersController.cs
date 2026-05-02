using System.Security.Claims;
using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using HyggyProject.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(ApplicationContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetAll()
        {
            var users = await _userManager.Users
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            var result = new List<UserProfileDto>(users.Count);
            foreach (var user in users)
            {
                result.Add(await BuildProfileAsync(user));
            }

            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserProfileDto>> GetCurrent()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(await BuildProfileAsync(user));
        }

        [HttpPatch("me")]
        public async Task<ActionResult<UserProfileDto>> UpdateCurrent([FromBody] UserProfileUpdateDto dto)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            return await UpdateInternal(user, dto);
        }

        [HttpPost("me/favorites/{productId:int}")]
        public async Task<ActionResult<UserProfileDto>> AddFavorite(int productId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            var productExists = await _context.Products.AnyAsync(x => x.Id == productId);
            if (!productExists)
            {
                return BadRequest("Favorite product does not exist.");
            }

            var exists = await _context.Favorites.AnyAsync(x => x.UserId == user.Id && x.ProductId == productId);
            if (!exists)
            {
                await _context.Favorites.AddAsync(new Favorite
                {
                    UserId = user.Id,
                    ProductId = productId,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }

            return Ok(await BuildProfileAsync(user));
        }

        [HttpDelete("me/favorites/{productId:int}")]
        public async Task<ActionResult<UserProfileDto>> RemoveFavorite(int productId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.ProductId == productId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }

            return Ok(await BuildProfileAsync(user));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserProfileDto>> GetById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!CanManageUser(user.Id))
            {
                return Forbid();
            }

            return Ok(await BuildProfileAsync(user));
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<UserProfileDto>> Update(string id, [FromBody] UserProfileUpdateDto dto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!CanManageUser(user.Id))
            {
                return Forbid();
            }

            return await UpdateInternal(user, dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!CanManageUser(user.Id))
            {
                return Forbid();
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(x => x.Description));
            }

            return NoContent();
        }

        private async Task<ActionResult<UserProfileDto>> UpdateInternal(ApplicationUser user, UserProfileUpdateDto dto)
        {
            if (!await ApplyProfileChangesAsync(user, dto))
            {
                return BadRequest("Email already exists.");
            }

            if (dto.Favorites != null)
            {
                var requestedFavoriteIds = dto.Favorites
                    .Distinct()
                    .ToList();

                var existingProductIds = await _context.Products
                    .Where(x => requestedFavoriteIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToListAsync();

                if (existingProductIds.Count != requestedFavoriteIds.Count)
                {
                    return BadRequest("One or more favorite products do not exist.");
                }

                var currentFavorites = await _context.Favorites
                    .Where(x => x.UserId == user.Id)
                    .ToListAsync();

                var currentFavoriteIds = currentFavorites
                    .Select(x => x.ProductId)
                    .ToHashSet();

                var requestedFavoriteSet = requestedFavoriteIds.ToHashSet();

                var favoritesToRemove = currentFavorites
                    .Where(x => !requestedFavoriteSet.Contains(x.ProductId))
                    .ToList();

                var favoritesToAdd = requestedFavoriteIds
                    .Where(productId => !currentFavoriteIds.Contains(productId))
                    .Select(productId => new Favorite
                    {
                        UserId = user.Id,
                        ProductId = productId,
                        CreatedAt = DateTime.UtcNow
                    })
                    .ToList();

                if (favoritesToRemove.Count > 0)
                {
                    _context.Favorites.RemoveRange(favoritesToRemove);
                }

                if (favoritesToAdd.Count > 0)
                {
                    await _context.Favorites.AddRangeAsync(favoritesToAdd);
                }
            }

            await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            return Ok(await BuildProfileAsync(user));
        }

        private async Task<bool> ApplyProfileChangesAsync(ApplicationUser user, UserProfileUpdateDto dto)
        {
            if (dto.Email != null)
            {
                var nextEmail = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();

                if (!string.IsNullOrWhiteSpace(nextEmail) && !string.Equals(nextEmail, user.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var existing = await _userManager.FindByEmailAsync(nextEmail);
                    if (existing != null && existing.Id != user.Id)
                    {
                        return false;
                    }

                    user.Email = nextEmail;
                    user.UserName = nextEmail;
                }
            }

            if (dto.FullName != null)
            {
                user.FullName = string.IsNullOrWhiteSpace(dto.FullName) ? null : dto.FullName.Trim();
            }
            else if (dto.Name != null || dto.LastName != null || dto.Surname != null)
            {
                var (currentFirstName, currentLastName) = UserProfileMapper.SplitName(user.FullName);
                var firstName = dto.Name ?? currentFirstName;
                var lastName = dto.LastName ?? dto.Surname ?? currentLastName;
                var fullName = string.Join(" ", new[] { firstName, lastName }.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()));

                user.FullName = string.IsNullOrWhiteSpace(fullName) ? null : fullName;
            }

            if (dto.City != null)
            {
                user.City = string.IsNullOrWhiteSpace(dto.City) ? null : dto.City.Trim();
            }

            if (dto.Address != null)
            {
                user.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();
            }

            if (dto.Avatar != null)
            {
                user.Avatar = string.IsNullOrWhiteSpace(dto.Avatar) ? null : dto.Avatar.Trim();
            }

            if (dto.Phone != null)
            {
                user.PhoneNumber = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
            }

            if (dto.SubscribeToNews.HasValue)
            {
                user.SubscribeToNews = dto.SubscribeToNews.Value;
            }

            if (dto.FindPastOrders.HasValue)
            {
                user.FindPastOrders = dto.FindPastOrders.Value;
            }

            return true;
        }

        private async Task<UserProfileDto> BuildProfileAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var favoriteIds = await GetFavoriteIdsAsync(user.Id);

            return UserProfileMapper.Map(user, roles.FirstOrDefault() ?? "User", favoriteIds);
        }

        private async Task<List<int>> GetFavoriteIdsAsync(string userId)
        {
            return await _context.Favorites
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => x.ProductId)
                .ToListAsync();
        }

        private bool CanManageUser(string targetUserId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return currentUserId == targetUserId || User.IsInRole("Admin");
        }

        private async Task<ApplicationUser?> GetCurrentUserAsync()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return currentUserId == null
                ? null
                : await _userManager.FindByIdAsync(currentUserId);
        }
    }
}
