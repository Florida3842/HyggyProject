namespace HyggyProject.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class StoreLocation
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public StoreSchedule Schedule { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class StoreSchedule
    {
        public ScheduleEntry Mon { get; set; } = new();
        public ScheduleEntry Tue { get; set; } = new();
        public ScheduleEntry Wed { get; set; } = new();
        public ScheduleEntry Thu { get; set; } = new();
        public ScheduleEntry Fri { get; set; } = new();
        public ScheduleEntry Sat { get; set; } = new();
        public ScheduleEntry Sun { get; set; } = new();
    }

    public class ScheduleEntry
    {
        public string Start { get; set; } = "10:00";
        public string End { get; set; } = "19:00";
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Store { get; set; }
        public string? Phone { get; set; }
        public string? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class BlogPost
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string MainCategory { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public int Popularity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<BlogKeyword> Keywords { get; set; } = new List<BlogKeyword>();
        public ICollection<BlogContentBlock> Content { get; set; } = new List<BlogContentBlock>();
    }

    public class BlogKeyword
    {
        public int Id { get; set; }
        public int BlogPostId { get; set; }
        public BlogPost BlogPost { get; set; } = null!;
        public string Value { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    public class BlogContentBlock
    {
        public int Id { get; set; }
        public int BlogPostId { get; set; }
        public BlogPost BlogPost { get; set; } = null!;
        public string Type { get; set; } = string.Empty;
        public string? Value { get; set; }
        public int SortOrder { get; set; }
        public ICollection<BlogContentImage> Images { get; set; } = new List<BlogContentImage>();
    }

    public class BlogContentImage
    {
        public int Id { get; set; }
        public int BlogContentBlockId { get; set; }
        public BlogContentBlock BlogContentBlock { get; set; } = null!;
        public string Url { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    public class StockItem
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal CostPrice { get; set; }
        public decimal MinimumLimit { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class SupplyRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Supplier { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public ICollection<SupplyItem> Items { get; set; } = new List<SupplyItem>();
    }

    public class SupplyItem
    {
        public int Id { get; set; }
        public int SupplyRecordId { get; set; }
        public SupplyRecord SupplyRecord { get; set; } = null!;
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Packaging { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AmountWithoutTax { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class TransferRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string WarehouseFrom { get; set; } = string.Empty;
        public string WarehouseTo { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Employee { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public ICollection<TransferItem> Items { get; set; } = new List<TransferItem>();
    }

    public class TransferItem
    {
        public int Id { get; set; }
        public int TransferRecordId { get; set; }
        public TransferRecord TransferRecord { get; set; } = null!;
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Packing { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineAmount { get; set; }
    }

    public class WriteOffRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Warehouse { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Employee { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public ICollection<WriteOffItem> Items { get; set; } = new List<WriteOffItem>();
    }

    public class WriteOffItem
    {
        public int Id { get; set; }
        public int WriteOffRecordId { get; set; }
        public WriteOffRecord WriteOffRecord { get; set; } = null!;
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Packing { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string? Details { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineAmount { get; set; }
    }
}
