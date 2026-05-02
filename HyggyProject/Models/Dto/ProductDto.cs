namespace HyggyProject.Models.Dto
{
    public class CharacteristicDto
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class ReviewDto
    {
        public int Id { get; set; }
        public string Author { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateReviewDto
    {
        public int ProductId { get; set; }
        public string? Author { get; set; }
        public int Rating { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Comment { get; set; }
    }

    public class ProductCreateUpdateDto
    {
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public string Brand { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }

        public bool IsNew { get; set; }
        public bool IsAlwaysLowPrice { get; set; }
        public bool IsGreatDeal { get; set; }
        public bool HasDelivery { get; set; }
        public bool InStock { get; set; }

        public string? ShortDescription { get; set; }
        public string? Description { get; set; }
        public DateTime? PromoEndDate { get; set; }

        public int CategoryId { get; set; }
        public string? Category { get; set; }

        public int? DiscountPercent { get; set; }
        public bool? AlwaysLowPrice { get; set; }
        public bool? IsGreatOffer { get; set; }
        public string? Image { get; set; }

        public List<CharacteristicDto>? Characteristics { get; set; }
        public List<string>? Images { get; set; }
    }

    public class ProductListDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public bool InStock { get; set; }
        public bool HasDelivery { get; set; }
        public string? ShortDescription { get; set; }
        public DateTime? PromoEndDate { get; set; }
        public bool IsAlwaysLowPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public double? Rating { get; set; }
        public bool IsNew { get; set; }
        public bool IsGreatDeal { get; set; }
        public string Article { get; set; } = string.Empty;
        public string? Image { get; set; }
        public List<string> Images { get; set; } = new();
        public List<ReviewDto> Reviews { get; set; } = new();
    }

    public class ProductDetailDto : ProductListDto
    {
        public string? Description { get; set; }
        public List<CharacteristicDto> Characteristics { get; set; } = new();
    }
}
