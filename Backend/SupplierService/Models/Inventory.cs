using System;
using System.Collections.Generic;

namespace SupplierService.Models;

public partial class Inventory
{
    public int ItemId { get; set; }

    public int SupplierId { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public string? ItemImage { get; set; }

    public decimal QtyInStock { get; set; }

    public string Unit { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<InventoryStockHistory> InventoryStockHistories { get; set; } = new List<InventoryStockHistory>();

    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();

    public virtual Supplier Supplier { get; set; } = null!;
}
