namespace HyggyProject.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public string Url { get; set; } = null!;
        public int SortOrder { get; set; }
        public bool IsMain { get; set; }
    }
}
