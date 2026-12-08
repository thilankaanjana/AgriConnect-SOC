using System;
using System.Collections.Generic;

namespace SupplierService.Models;

public partial class InventoryStockHistory
{
    public int HistoryId { get; set; }

    public int ItemId { get; set; }

    public int? OrderId { get; set; }

    public string ChangeType { get; set; } = null!;

    public decimal QuantityChange { get; set; }

    public decimal PreviousQty { get; set; }

    public decimal NewQty { get; set; }

    public string? Remarks { get; set; }

    public DateTime ChangedAt { get; set; }

    public virtual Inventory Item { get; set; } = null!;
}
