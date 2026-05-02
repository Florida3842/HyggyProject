using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("blogs")]
    public class BlogsController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly IWebHostEnvironment _environment;

        public BlogsController(ApplicationContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BlogDto>>> GetAll()
        {
            var blogs = await LoadBlogsQuery()
                .OrderByDescending(x => x.Popularity)
                .ThenByDescending(x => x.UpdatedAt)
                .ToListAsync();

            return Ok(blogs.Select(MapBlog));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BlogDto>> GetById(int id)
        {
            var blog = await LoadBlogsQuery().FirstOrDefaultAsync(x => x.Id == id);
            return blog == null ? NotFound() : Ok(MapBlog(blog));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [RequestSizeLimit(25_000_000)]
        public async Task<ActionResult<BlogDto>> Create([FromBody] BlogSaveDto dto)
        {
            var validationError = ValidateBlog(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var blog = new BlogPost
            {
                CreatedAt = DateTime.UtcNow
            };

            ApplyBlog(blog, dto);
            _context.BlogPosts.Add(blog);
            await _context.SaveChangesAsync();

            var created = await LoadBlogsQuery().FirstAsync(x => x.Id == blog.Id);
            return CreatedAtAction(nameof(GetById), new { id = blog.Id }, MapBlog(created));
        }

        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin")]
        [RequestSizeLimit(25_000_000)]
        public async Task<ActionResult<BlogDto>> Update(int id, [FromBody] BlogSaveDto dto)
        {
            var validationError = ValidateBlog(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var blog = await _context.BlogPosts
                .Include(x => x.Keywords)
                .Include(x => x.Content)
                    .ThenInclude(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (blog == null)
            {
                return NotFound();
            }

            ApplyBlog(blog, dto);
            await _context.SaveChangesAsync();

            var updated = await LoadBlogsQuery().FirstAsync(x => x.Id == id);
            return Ok(MapBlog(updated));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var blog = await _context.BlogPosts.FirstOrDefaultAsync(x => x.Id == id);
            if (blog == null)
            {
                return NotFound();
            }

            _context.BlogPosts.Remove(blog);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private IQueryable<BlogPost> LoadBlogsQuery()
        {
            return _context.BlogPosts
                .AsNoTracking()
                .Include(x => x.Keywords)
                .Include(x => x.Content.OrderBy(block => block.SortOrder))
                    .ThenInclude(x => x.Images);
        }

        private void ApplyBlog(BlogPost blog, BlogSaveDto dto)
        {
            blog.Title = dto.Title.Trim();
            blog.MainCategory = dto.MainCategory.Trim();
            blog.CoverImage = NormalizeImageValue(dto.CoverImage);
            blog.Popularity = dto.Popularity;
            blog.UpdatedAt = DateTime.UtcNow;

            blog.Keywords.Clear();
            foreach (var keyword in (dto.Keywords ?? new List<string>()).Where(x => !string.IsNullOrWhiteSpace(x)).Select((value, index) => new { value, index }))
            {
                blog.Keywords.Add(new BlogKeyword
                {
                    Value = keyword.value.Trim(),
                    SortOrder = keyword.index
                });
            }

            blog.Content.Clear();
            foreach (var block in (dto.Content ?? new List<BlogContentBlockDto>()).Where(x => x != null).Select((value, index) => new { value, index }))
            {
                var contentBlock = new BlogContentBlock
                {
                    Type = string.IsNullOrWhiteSpace(block.value.Type) ? "text" : block.value.Type.Trim(),
                    Value = string.IsNullOrWhiteSpace(block.value.Value) ? null : block.value.Value.Trim(),
                    SortOrder = block.index
                };

                foreach (var image in (block.value.Images ?? new List<string>()).Where(x => !string.IsNullOrWhiteSpace(x)).Select((value, imageIndex) => new { value, imageIndex }))
                {
                    contentBlock.Images.Add(new BlogContentImage
                    {
                        Url = NormalizeImageValue(image.value),
                        SortOrder = image.imageIndex
                    });
                }

                blog.Content.Add(contentBlock);
            }
        }

        private static string? ValidateBlog(BlogSaveDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return "Blog title is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.MainCategory))
            {
                return "Blog category is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.CoverImage))
            {
                return "Blog cover image is required.";
            }

            return null;
        }

        private string NormalizeImageValue(string? value)
        {
            var trimmed = value?.Trim() ?? string.Empty;
            return IsDataImage(trimmed) ? SaveDataImage(trimmed) : trimmed;
        }

        private static bool IsDataImage(string value)
        {
            return value.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase)
                && value.Contains(";base64,", StringComparison.OrdinalIgnoreCase);
        }

        private string SaveDataImage(string dataUrl)
        {
            var separatorIndex = dataUrl.IndexOf(',');
            if (separatorIndex < 0)
            {
                return dataUrl;
            }

            var metadata = dataUrl[..separatorIndex];
            var mimeType = metadata
                .Replace("data:", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace(";base64", string.Empty, StringComparison.OrdinalIgnoreCase)
                .ToLowerInvariant();

            var extension = mimeType switch
            {
                "image/jpeg" => ".jpg",
                "image/jpg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                _ => ".bin"
            };

            if (extension == ".bin")
            {
                return dataUrl;
            }

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(dataUrl[(separatorIndex + 1)..]);
            }
            catch (FormatException)
            {
                return dataUrl;
            }

            var uploadsDirectory = Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), "uploads", "blogs");
            Directory.CreateDirectory(uploadsDirectory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            System.IO.File.WriteAllBytes(Path.Combine(uploadsDirectory, fileName), bytes);

            return $"/uploads/blogs/{fileName}";
        }

        private static BlogDto MapBlog(BlogPost blog)
        {
            return new BlogDto
            {
                Id = blog.Id.ToString(),
                Title = blog.Title,
                MainCategory = blog.MainCategory,
                CoverImage = blog.CoverImage,
                Popularity = blog.Popularity,
                Keywords = blog.Keywords
                    .OrderBy(x => x.SortOrder)
                    .Select(x => x.Value)
                    .ToList(),
                Content = blog.Content
                    .OrderBy(x => x.SortOrder)
                    .Select(block => new BlogContentBlockDto
                    {
                        Id = block.Id,
                        Type = block.Type,
                        Value = block.Value,
                        Images = block.Images
                            .OrderBy(x => x.SortOrder)
                            .Select(x => x.Url)
                            .ToList()
                    })
                    .ToList()
            };
        }
    }
}
