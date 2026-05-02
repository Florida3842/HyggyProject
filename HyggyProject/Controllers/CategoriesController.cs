using HyggyProject.Data;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public CategoriesController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Slug = x.Slug,
                    Description = x.Description,
                    Image = x.Image,
                    ProductsCount = x.Products.Count
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("{slug}")]
        public async Task<ActionResult<CategoryDto>> GetBySlug(string slug)
        {
            var normalizedSlug = slug.Trim().ToLowerInvariant();
            var category = await _context.Categories
                .AsNoTracking()
                .Where(x => x.Slug.ToLower() == normalizedSlug)
                .Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Slug = x.Slug,
                    Description = x.Description,
                    Image = x.Image,
                    ProductsCount = x.Products.Count
                })
                .FirstOrDefaultAsync();

            return category == null ? NotFound() : Ok(category);
        }
    }
}
