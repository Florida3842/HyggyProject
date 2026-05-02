using HyggyProject.Data;
using HyggyProject.Models;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Services
{
    public class InventoryService
    {
        private readonly ApplicationContext _context;

        public InventoryService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task ApplySupplyAsync(SupplyRecord supply, int direction)
        {
            var products = await LoadProductsAsync(supply.Items.Select(x => x.ProductId));

            foreach (var item in supply.Items)
            {
                var product = item.ProductId.HasValue && products.TryGetValue(item.ProductId.Value, out var loadedProduct)
                    ? loadedProduct
                    : null;
                await AdjustStockAsync(
                    item.ProductId,
                    item.ProductName,
                    product?.Category?.Name ?? product?.Category?.Slug ?? string.Empty,
                    supply.Warehouse,
                    item.Quantity * direction,
                    item.UnitPrice);
            }
        }

        public async Task ApplyTransferAsync(TransferRecord transfer, int direction)
        {
            var products = await LoadProductsAsync(transfer.Items.Select(x => x.ProductId));

            foreach (var item in transfer.Items)
            {
                var product = item.ProductId.HasValue && products.TryGetValue(item.ProductId.Value, out var loadedProduct)
                    ? loadedProduct
                    : null;
                var category = product?.Category?.Name ?? product?.Category?.Slug ?? string.Empty;

                await AdjustStockAsync(
                    item.ProductId,
                    item.ProductName,
                    category,
                    transfer.WarehouseFrom,
                    -item.Quantity * direction,
                    item.UnitPrice);

                await AdjustStockAsync(
                    item.ProductId,
                    item.ProductName,
                    category,
                    transfer.WarehouseTo,
                    item.Quantity * direction,
                    item.UnitPrice);
            }
        }

        public async Task ApplyWriteOffAsync(WriteOffRecord writeOff, int direction)
        {
            var products = await LoadProductsAsync(writeOff.Items.Select(x => x.ProductId));

            foreach (var item in writeOff.Items)
            {
                var product = item.ProductId.HasValue && products.TryGetValue(item.ProductId.Value, out var loadedProduct)
                    ? loadedProduct
                    : null;
                await AdjustStockAsync(
                    item.ProductId,
                    item.ProductName,
                    product?.Category?.Name ?? product?.Category?.Slug ?? string.Empty,
                    writeOff.Warehouse,
                    -item.Quantity * direction,
                    item.UnitPrice);
            }
        }

        private async Task<Dictionary<int, Product>> LoadProductsAsync(IEnumerable<int?> productIds)
        {
            var ids = productIds
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();

            if (ids.Count == 0)
            {
                return new Dictionary<int, Product>();
            }

            return await _context.Products
                .Include(x => x.Category)
                .Where(x => ids.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id);
        }

        private async Task AdjustStockAsync(
            int? productId,
            string productName,
            string category,
            string warehouse,
            decimal quantityDelta,
            decimal unitPrice)
        {
            var normalizedWarehouse = string.IsNullOrWhiteSpace(warehouse) ? "Main warehouse" : warehouse.Trim();

            var stockItem = await _context.StockItems.FirstOrDefaultAsync(x =>
                x.Warehouse == normalizedWarehouse &&
                ((productId.HasValue && x.ProductId == productId) ||
                 (!productId.HasValue && x.Name == productName)));

            if (stockItem == null)
            {
                stockItem = new StockItem
                {
                    ProductId = productId,
                    Name = productName,
                    Category = category,
                    Warehouse = normalizedWarehouse,
                    CostPrice = unitPrice,
                    Quantity = 0,
                    MinimumLimit = 0,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.StockItems.Add(stockItem);
            }

            stockItem.Name = string.IsNullOrWhiteSpace(productName) ? stockItem.Name : productName.Trim();
            stockItem.Category = string.IsNullOrWhiteSpace(category) ? stockItem.Category : category.Trim();
            stockItem.Warehouse = normalizedWarehouse;
            stockItem.Quantity += quantityDelta;
            stockItem.CostPrice = unitPrice > 0 ? unitPrice : stockItem.CostPrice;
            stockItem.UpdatedAt = DateTime.UtcNow;

            if (stockItem.Quantity < 0)
            {
                stockItem.Quantity = 0;
            }
        }
    }
}
