namespace HyggyProject.Models.Dto
{
    public class StoreSaveDto
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public StoreScheduleDto Schedule { get; set; } = new();
    }

    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Store { get; set; }
        public string? Phone { get; set; }
        public string? LastLogin { get; set; }
    }

    public class EmployeeSaveDto
    {
        public string Name { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Pin { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Store { get; set; }
        public string? Phone { get; set; }
        public string? LastLogin { get; set; }
    }

    public class WarehouseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal TotalSum { get; set; }
    }

    public class WarehouseSaveDto
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal TotalSum { get; set; }
    }

    public class StockItemDto
    {
        public string Id { get; set; } = string.Empty;
        public int? ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal CostPrice { get; set; }
        public decimal TotalValue { get; set; }
        public decimal Limit { get; set; }
        public string Warehouse { get; set; } = string.Empty;
    }

    public class SupplyItemDto
    {
        public int? Id { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Packaging { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AmountWithoutTax { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class SupplyDto
    {
        public string Id { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<SupplyItemDto> Items { get; set; } = new();
        public List<SupplyItemDto> Products { get; set; } = new();
    }

    public class SupplySaveDto
    {
        public string Date { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<SupplyItemDto> Items { get; set; } = new();
    }

    public class TransferItemDto
    {
        public int? Id { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Packing { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineAmount { get; set; }
    }

    public class TransferDto
    {
        public string Id { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string WarehouseFrom { get; set; } = string.Empty;
        public string WarehouseTo { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Employee { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<TransferItemDto> Items { get; set; } = new();
        public List<TransferItemDto> Products { get; set; } = new();
    }

    public class TransferSaveDto
    {
        public string Date { get; set; } = string.Empty;
        public string WarehouseFrom { get; set; } = string.Empty;
        public string WarehouseTo { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Employee { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<TransferItemDto> Items { get; set; } = new();
    }

    public class WriteOffItemDto
    {
        public int? Id { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Packing { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string? Details { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineAmount { get; set; }
    }

    public class WriteOffDto
    {
        public string Id { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Employee { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<WriteOffItemDto> Items { get; set; } = new();
        public List<WriteOffItemDto> Products { get; set; } = new();
    }

    public class WriteOffSaveDto
    {
        public string Date { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public string Employee { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<WriteOffItemDto> Items { get; set; } = new();
    }

    public class BlogContentBlockDto
    {
        public int? Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Value { get; set; }
        public List<string> Images { get; set; } = new();
    }

    public class BlogDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string MainCategory { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public int Popularity { get; set; }
        public List<BlogContentBlockDto> Content { get; set; } = new();
        public List<string> Keywords { get; set; } = new();
    }

    public class BlogSaveDto
    {
        public string Title { get; set; } = string.Empty;
        public string MainCategory { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public int Popularity { get; set; }
        public List<BlogContentBlockDto> Content { get; set; } = new();
        public List<string> Keywords { get; set; } = new();
    }

    public class AdminReviewDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductBrand { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string ProductCategory { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
