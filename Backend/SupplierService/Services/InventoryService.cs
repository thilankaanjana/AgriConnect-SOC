using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.Models;

namespace SupplierService.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly SupplierDbContext _context;

        public InventoryService(SupplierDbContext context)
        {
            _context = context;
        }

        private static string CalculateStockLevel(int qty)
        {
            if (qty <= 0)
                return "Out of stock";

            if (qty <= 20)
                return "Low stock";

            return "In stock";
        }

        private static InventoryItemDto MapToDto(Inventory item)
        {
            int qty = (int)Math.Round(item.QtyInStock);
            return new InventoryItemDto
            {
                Id = item.ItemId,
                SupplierId = item.SupplierId,
                Item = item.ItemName,
                Qty = qty,
                Unit = item.Unit,
                Price = item.UnitPrice,
                Level = CalculateStockLevel(qty)
            };
        }

        public async Task<IEnumerable<InventoryItemDto>> GetMyInventoryAsync(int supplierId)
        {
            var items = await _context.Inventories
                .Where(i => i.SupplierId == supplierId)
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            return items.Select(MapToDto);
        }

        public async Task<InventoryItemDto?> GetInventoryByIdAsync(int id, int supplierId)
        {
            var item = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ItemId == id && i.SupplierId == supplierId);

            return item == null ? null : MapToDto(item);
        }

        public async Task<(bool Success, int StatusCode, string Message, InventoryItemDto? Data)> CreateInventoryAsync(
            int supplierId,
            CreateInventoryItemDto dto)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

            if (supplier == null)
            {
                return (false, 404, "Supplier account not found.", null);
            }

            var entity = new Inventory
            {
                SupplierId = supplierId,
                ItemCategory = "General",
                ItemName = dto.Item.Trim(),
                QtyInStock = dto.Qty,
                Unit = dto.Unit.Trim(),
                UnitPrice = dto.Price,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Inventories.Add(entity);
            await _context.SaveChangesAsync();

            var history = new InventoryStockHistory
            {
                ItemId = entity.ItemId,
                ChangeType = "Initial Stock",
                QuantityChange = dto.Qty,
                PreviousQty = 0,
                NewQty = dto.Qty,
                Remarks = "Initial inventory item added",
                ChangedAt = DateTime.UtcNow
            };

            _context.InventoryStockHistories.Add(history);
            await _context.SaveChangesAsync();

            return (true, 201, "Inventory item created.", MapToDto(entity));
        }

        public async Task<(bool Success, int StatusCode, string Message, InventoryItemDto? Data)> UpdateInventoryAsync(
            int id,
            int supplierId,
            UpdateInventoryItemDto dto)
        {
            var item = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ItemId == id && i.SupplierId == supplierId);

            if (item == null)
            {
                return (false, 404, "Inventory item not found.", null);
            }

            decimal previousQty = item.QtyInStock;
            decimal newQty = dto.Qty;
            decimal quantityChange = newQty - previousQty;

            item.QtyInStock = newQty;
            item.UnitPrice = dto.Price;
            item.UpdatedAt = DateTime.UtcNow;

            if (quantityChange != 0)
            {
                var history = new InventoryStockHistory
                {
                    ItemId = item.ItemId,
                    ChangeType = quantityChange > 0 ? "Restock" : "Adjustment",
                    QuantityChange = quantityChange,
                    PreviousQty = previousQty,
                    NewQty = newQty,
                    Remarks = "Manual stock adjustment",
                    ChangedAt = DateTime.UtcNow
                };

                _context.InventoryStockHistories.Add(history);
            }

            await _context.SaveChangesAsync();

            return (true, 200, "Inventory item updated.", MapToDto(item));
        }

        public async Task<(bool Success, int StatusCode, string Message)> DeleteInventoryAsync(int id, int supplierId)
        {
            var item = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ItemId == id && i.SupplierId == supplierId);

            if (item == null)
            {
                return (false, 404, "Inventory item not found.");
            }

            _context.Inventories.Remove(item);
            await _context.SaveChangesAsync();

            return (true, 204, "Inventory item deleted.");
        }

        public async Task<IEnumerable<StockMovementDto>> GetStockHistoryAsync(int supplierId)
        {
            var history = await _context.InventoryStockHistories
                .Include(h => h.Item)
                .Where(h => h.Item.SupplierId == supplierId)
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();

            return history.Select(h => new StockMovementDto
            {
                Id = h.HistoryId,
                InventoryItemId = h.ItemId,
                Created = h.ChangedAt,
                Item = h.Item.ItemName,
                Change = (int)Math.Round(h.QuantityChange),
                Unit = h.Item.Unit,
                Balance = (int)Math.Round(h.NewQty),
                Note = string.IsNullOrWhiteSpace(h.Remarks) ? h.ChangeType : h.Remarks
            });
        }

        public async Task<IEnumerable<SupplierStockItemDto>> GetSupplierStockForFarmersAsync(
            string? search,
            string? district)
        {
            var query = _context.Inventories
                .Include(i => i.Supplier)
                .Where(i => i.Supplier.AccountStatus == "Active");

            if (!string.IsNullOrWhiteSpace(district))
            {
                string districtLower = district.Trim().ToLower();
                query = query.Where(i => i.Supplier.District.ToLower() == districtLower);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string searchLower = search.Trim().ToLower();
                query = query.Where(i =>
                    i.ItemName.ToLower().Contains(searchLower) ||
                    i.Supplier.CompanyName.ToLower().Contains(searchLower));
            }

            var items = await query
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            return items.Select(i => new SupplierStockItemDto
            {
                Id = i.ItemId,
                SupplierId = i.SupplierId,
                Item = i.ItemName,
                Supplier = i.Supplier.CompanyName,
                District = i.Supplier.District,
                Contact = i.Supplier.ContactNo,
                Qty = (int)Math.Round(i.QtyInStock),
                Unit = i.Unit,
                Price = i.UnitPrice
            });
        }
    }
}