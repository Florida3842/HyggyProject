using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using HyggyProject.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ProductsController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductListDto>>> GetAll(
            [FromQuery] int? categoryId,
            [FromQuery(Name = "category")] string? categorySlug,
            [FromQuery(Name = "categories")] string? categorySlugs,
            [FromQuery(Name = "q")] string? queryText,
            [FromQuery] string? brand,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] bool? inStock,
            [FromQuery] bool? hasDelivery,
            [FromQuery] bool? isNew,
            [FromQuery] bool? isGreatDeal,
            [FromQuery] bool? isAlwaysLowPrice,
            [FromQuery] bool? onlySale,
            [FromQuery] bool? hasDiscount,
            [FromQuery] string? sort,
            [FromQuery(Name = "id")] int[]? ids,
            [FromQuery(Name = "id_ne")] int? excludedId,
            [FromQuery(Name = "_limit")] int? limit)
        {
            var query = _context.Products
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Category)
                .Include(x => x.Images)
                .Include(x => x.Reviews)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }

            var categories = SplitQueryValues(categorySlugs);
            if (!string.IsNullOrWhiteSpace(categorySlug))
            {
                categories.Add(categorySlug);
            }

            if (categories.Count > 0)
            {
                var normalizedCategories = categories
                    .Select(x => x.Trim().ToLowerInvariant())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                query = query.Where(x => normalizedCategories.Contains(x.Category.Slug.ToLower()));
            }

            if (ids is { Length: > 0 })
            {
                query = query.Where(x => ids.Contains(x.Id));
            }

            if (excludedId.HasValue)
            {
                query = query.Where(x => x.Id != excludedId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryText))
            {
                var normalizedQuery = queryText.Trim().ToLowerInvariant();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(normalizedQuery) ||
                    x.Brand.ToLower().Contains(normalizedQuery) ||
                    x.Article.ToLower().Contains(normalizedQuery) ||
                    x.Slug.ToLower().Contains(normalizedQuery) ||
                    x.Category.Name.ToLower().Contains(normalizedQuery) ||
                    x.Category.Slug.ToLower().Contains(normalizedQuery) ||
                    (x.ShortDescription != null && x.ShortDescription.ToLower().Contains(normalizedQuery)) ||
                    (x.Description != null && x.Description.ToLower().Contains(normalizedQuery)) ||
                    x.Characteristics.Any(ch =>
                        ch.Label.ToLower().Contains(normalizedQuery) ||
                        ch.Value.ToLower().Contains(normalizedQuery))
                );
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                var normalizedBrand = brand.Trim().ToLowerInvariant();
                query = query.Where(x => x.Brand.ToLower() == normalizedBrand);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(x => x.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(x => x.Price <= maxPrice.Value);
            }

            if (inStock.HasValue)
            {
                query = query.Where(x => x.InStock == inStock.Value);
            }

            if (hasDelivery.HasValue)
            {
                query = query.Where(x => x.HasDelivery == hasDelivery.Value);
            }

            if (isNew.HasValue)
            {
                query = query.Where(x => x.IsNew == isNew.Value);
            }

            if (isGreatDeal.HasValue)
            {
                query = query.Where(x => x.IsGreatDeal == isGreatDeal.Value);
            }

            if (isAlwaysLowPrice.HasValue)
            {
                query = query.Where(x => x.IsAlwaysLowPrice == isAlwaysLowPrice.Value);
            }

            if (onlySale == true || hasDiscount == true)
            {
                query = query.Where(x => x.OldPrice.HasValue && x.OldPrice > x.Price);
            }

            query = sort?.Trim().ToLowerInvariant() switch
            {
                "price-asc" => query.OrderBy(x => x.Price).ThenByDescending(x => x.Id),
                "price-desc" => query.OrderByDescending(x => x.Price).ThenByDescending(x => x.Id),
                "rating" => query.OrderByDescending(x => x.Reviews.Average(r => (double?)r.Rating) ?? 0).ThenByDescending(x => x.Id),
                "newest" => query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id),
                "oldest" => query.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),
                "name" => query.OrderBy(x => x.Name).ThenBy(x => x.Id),
                _ => query.OrderByDescending(x => x.Id)
            };

            if (limit.HasValue && limit.Value > 0)
            {
                query = query.Take(limit.Value);
            }

            var products = await query.ToListAsync();
            return Ok(products.Select(MapProductList));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDetailDto>> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Category)
                .Include(x => x.Images)
                .Include(x => x.Characteristics)
                .Include(x => x.Reviews)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(MapProductDetail(product));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductDetailDto>> Create([FromBody] ProductCreateUpdateDto dto)
        {
            var validationError = ValidateProduct(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var categoryId = await ResolveCategoryIdAsync(dto);
            if (!categoryId.HasValue)
            {
                return BadRequest("Category does not exist.");
            }

            if (await _context.Products.AnyAsync(x => x.Article == dto.Article.Trim()))
            {
                return BadRequest("Product article already exists.");
            }

            var slug = await EnsureUniqueSlugAsync(dto.Slug, dto.Name);
            var product = new Product
            {
                Article = dto.Article.Trim(),
                Name = dto.Name.Trim(),
                Slug = slug,
                Brand = dto.Brand.Trim(),
                Price = dto.Price,
                OldPrice = ResolveOldPrice(dto),
                IsNew = dto.IsNew,
                IsAlwaysLowPrice = dto.AlwaysLowPrice ?? dto.IsAlwaysLowPrice,
                IsGreatDeal = dto.IsGreatOffer ?? dto.IsGreatDeal,
                HasDelivery = dto.HasDelivery,
                InStock = dto.InStock,
                ShortDescription = dto.ShortDescription?.Trim(),
                Description = dto.Description?.Trim(),
                PromoEndDate = dto.PromoEndDate,
                CategoryId = categoryId.Value,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Characteristics = BuildCharacteristics(dto.Characteristics),
                Images = BuildImages(GetImageSources(dto))
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var created = await LoadProductAsync(product.Id);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, MapProductDetail(created!));
        }

        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductCreateUpdateDto dto)
        {
            var validationError = ValidateProduct(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var product = await _context.Products
                .Include(x => x.Characteristics)
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var categoryId = await ResolveCategoryIdAsync(dto);
            if (!categoryId.HasValue)
            {
                return BadRequest("Category does not exist.");
            }

            if (await _context.Products.AnyAsync(x => x.Article == dto.Article.Trim() && x.Id != id))
            {
                return BadRequest("Product article already exists.");
            }

            product.Article = dto.Article.Trim();
            product.Name = dto.Name.Trim();
            product.Slug = await EnsureUniqueSlugAsync(dto.Slug, dto.Name, product.Id);
            product.Brand = dto.Brand.Trim();
            product.Price = dto.Price;
            product.OldPrice = ResolveOldPrice(dto);
            product.IsNew = dto.IsNew;
            product.IsAlwaysLowPrice = dto.AlwaysLowPrice ?? dto.IsAlwaysLowPrice;
            product.IsGreatDeal = dto.IsGreatOffer ?? dto.IsGreatDeal;
            product.HasDelivery = dto.HasDelivery;
            product.InStock = dto.InStock;
            product.ShortDescription = dto.ShortDescription?.Trim();
            product.Description = dto.Description?.Trim();
            product.PromoEndDate = dto.PromoEndDate;
            product.CategoryId = categoryId.Value;
            product.UpdatedAt = DateTime.UtcNow;

            _context.ProductCharacteristics.RemoveRange(product.Characteristics);
            _context.ProductImages.RemoveRange(product.Images);

            product.Characteristics = BuildCharacteristics(dto.Characteristics);
            product.Images = BuildImages(GetImageSources(dto));

            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static string? ValidateProduct(ProductCreateUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Article))
            {
                return "Product article is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Product name is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.Brand))
            {
                return "Product brand is required.";
            }

            if (dto.Price <= 0)
            {
                return "Product price must be greater than zero.";
            }

            if (dto.DiscountPercent.HasValue && (dto.DiscountPercent.Value < 0 || dto.DiscountPercent.Value >= 100))
            {
                return "Product discount is invalid.";
            }

            if (GetImageSources(dto).Count == 0)
            {
                return "Product image is required.";
            }

            return null;
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static List<string> SplitQueryValues(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new List<string>();
            }

            return value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();
        }

        private async Task<Product?> LoadProductAsync(int id)
        {
            return await _context.Products
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Category)
                .Include(x => x.Images)
                .Include(x => x.Characteristics)
                .Include(x => x.Reviews)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        private async Task<string> EnsureUniqueSlugAsync(string? requestedSlug, string fallbackName, int? currentProductId = null)
        {
            var baseSlug = SlugGenerator.ToSlug(string.IsNullOrWhiteSpace(requestedSlug) ? fallbackName : requestedSlug);
            var slug = baseSlug;
            var suffix = 2;

            while (await _context.Products.AnyAsync(x => x.Slug == slug && (!currentProductId.HasValue || x.Id != currentProductId.Value)))
            {
                slug = $"{baseSlug}-{suffix}";
                suffix++;
            }

            return slug;
        }

        private static List<ProductCharacteristic> BuildCharacteristics(List<CharacteristicDto>? source)
        {
            var characteristics = source ?? new List<CharacteristicDto>();

            return characteristics
                .Where(x => !string.IsNullOrWhiteSpace(x.Label) && !string.IsNullOrWhiteSpace(x.Value))
                .Select((x, index) => new ProductCharacteristic
                {
                    Label = x.Label.Trim(),
                    Value = x.Value.Trim(),
                    SortOrder = index
                })
                .ToList();
        }

        private static List<ProductImage> BuildImages(List<string>? source)
        {
            var images = (source ?? new List<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            return images
                .Select((url, index) => new ProductImage
                {
                    Url = url,
                    IsMain = index == 0,
                    SortOrder = index
                })
                .ToList();
        }

        private static ProductListDto MapProductList(Product product)
        {
            var orderedImages = product.Images
                .OrderByDescending(x => x.IsMain)
                .ThenBy(x => x.SortOrder)
                .Select(x => x.Url)
                .ToList();

            return new ProductListDto
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Category = product.Category.Slug,
                CategoryName = product.Category.Name,
                Slug = product.Slug,
                Brand = product.Brand,
                Name = product.Name,
                Price = product.Price,
                OldPrice = product.OldPrice,
                InStock = product.InStock,
                HasDelivery = product.HasDelivery,
                ShortDescription = product.ShortDescription,
                PromoEndDate = product.PromoEndDate,
                IsAlwaysLowPrice = product.IsAlwaysLowPrice,
                DiscountPercent = CalculateDiscountPercent(product.Price, product.OldPrice),
                Rating = CalculateAverageRating(product.Reviews),
                IsNew = product.IsNew,
                IsGreatDeal = product.IsGreatDeal,
                Article = product.Article,
                Image = orderedImages.FirstOrDefault(),
                Images = orderedImages,
                Reviews = product.Reviews
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(MapReview)
                    .ToList()
            };
        }

        private static ProductDetailDto MapProductDetail(Product product)
        {
            var listDto = MapProductList(product);

            return new ProductDetailDto
            {
                Id = listDto.Id,
                CategoryId = listDto.CategoryId,
                Category = listDto.Category,
                CategoryName = listDto.CategoryName,
                Slug = listDto.Slug,
                Brand = listDto.Brand,
                Name = listDto.Name,
                Price = listDto.Price,
                OldPrice = listDto.OldPrice,
                InStock = listDto.InStock,
                HasDelivery = listDto.HasDelivery,
                ShortDescription = listDto.ShortDescription,
                PromoEndDate = listDto.PromoEndDate,
                IsAlwaysLowPrice = listDto.IsAlwaysLowPrice,
                DiscountPercent = listDto.DiscountPercent,
                Rating = listDto.Rating,
                IsNew = listDto.IsNew,
                IsGreatDeal = listDto.IsGreatDeal,
                Article = listDto.Article,
                Image = listDto.Image,
                Images = listDto.Images,
                Reviews = listDto.Reviews,
                Description = product.Description,
                Characteristics = product.Characteristics
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new CharacteristicDto
                    {
                        Label = x.Label,
                        Value = x.Value
                    })
                    .ToList()
            };
        }

        private static ReviewDto MapReview(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                Author = review.Author,
                Rating = review.Rating,
                Text = review.Text,
                CreatedAt = review.CreatedAt
            };
        }

        private static int? CalculateDiscountPercent(decimal price, decimal? oldPrice)
        {
            if (!oldPrice.HasValue || oldPrice.Value <= 0 || oldPrice.Value <= price)
            {
                return null;
            }

            return (int)Math.Round((oldPrice.Value - price) / oldPrice.Value * 100);
        }

        private async Task<int?> ResolveCategoryIdAsync(ProductCreateUpdateDto dto)
        {
            if (dto.CategoryId > 0)
            {
                var categoryExists = await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId);
                if (categoryExists)
                {
                    return dto.CategoryId;
                }
            }

            if (string.IsNullOrWhiteSpace(dto.Category))
            {
                return null;
            }

            var normalizedCategory = dto.Category.Trim().ToLowerInvariant();

            return await _context.Categories
                .Where(x => x.Slug.ToLower() == normalizedCategory)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        private static decimal? ResolveOldPrice(ProductCreateUpdateDto dto)
        {
            if (dto.OldPrice.HasValue && dto.OldPrice.Value > dto.Price)
            {
                return dto.OldPrice.Value;
            }

            if (dto.DiscountPercent.HasValue && dto.DiscountPercent.Value > 0 && dto.DiscountPercent.Value < 100 && dto.Price > 0)
            {
                return Math.Round(dto.Price / (1 - dto.DiscountPercent.Value / 100m), 2);
            }

            return null;
        }

        private static List<string> GetImageSources(ProductCreateUpdateDto dto)
        {
            var images = dto.Images?.ToList() ?? new List<string>();

            if (images.Count == 0 && !string.IsNullOrWhiteSpace(dto.Image))
            {
                images.Add(dto.Image);
            }

            return images;
        }

        private static double? CalculateAverageRating(IEnumerable<Review> reviews)
        {
            var reviewList = reviews.ToList();
            if (reviewList.Count == 0)
            {
                return null;
            }

            return Math.Round(reviewList.Average(x => x.Rating), 1);
        }
    }
}
