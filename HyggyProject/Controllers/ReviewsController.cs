using HyggyProject.Data;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("reviews")]
    public class ReviewsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ReviewsController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AdminReviewDto>>> GetAll()
        {
            var reviews = await _context.Reviews
                .AsNoTracking()
                .Include(x => x.Product)
                    .ThenInclude(x => x.Images)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Category)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(reviews.Select(review => new AdminReviewDto
            {
                Id = review.Id,
                ProductId = review.ProductId,
                ProductName = review.Product?.Name ?? "Product",
                ProductBrand = review.Product?.Brand ?? string.Empty,
                ProductImage = review.Product?.Images.OrderByDescending(x => x.IsMain).ThenBy(x => x.SortOrder).Select(x => x.Url).FirstOrDefault() ?? string.Empty,
                ProductCategory = review.Product?.Category?.Slug ?? string.Empty,
                Author = review.Author,
                Rating = review.Rating,
                Text = review.Text,
                CreatedAt = review.CreatedAt
            }));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ReviewDto>> Create([FromBody] CreateReviewDto dto)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            var reviewText = string.IsNullOrWhiteSpace(dto.Text) ? dto.Comment : dto.Text;
            if (string.IsNullOrWhiteSpace(reviewText))
            {
                return BadRequest("Review text is required.");
            }

            var productExists = await _context.Products.AnyAsync(x => x.Id == dto.ProductId);
            if (!productExists)
            {
                return BadRequest("Product does not exist.");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUser = currentUserId == null
                ? null
                : await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == currentUserId);

            var review = new HyggyProject.Models.Review
            {
                ProductId = dto.ProductId,
                Author = string.IsNullOrWhiteSpace(dto.Author)
                    ? currentUser?.FullName ?? currentUser?.Email ?? "HYGGY Customer"
                    : dto.Author.Trim(),
                Rating = dto.Rating,
                Text = reviewText.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return Created(string.Empty, new ReviewDto
            {
                Id = review.Id,
                Author = review.Author,
                Rating = review.Rating,
                Text = review.Text,
                CreatedAt = review.CreatedAt
            });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(x => x.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
