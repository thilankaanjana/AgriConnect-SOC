using System;
using System.Collections.Generic;

namespace SupplierService.Models;

public partial class Quotation
{
    public int QuotationId { get; set; }

    public int SupplierId { get; set; }

    public int? ItemId { get; set; }

    public int RequestId { get; set; }

    public int? FarmerId { get; set; }

    public decimal QuotedPrice { get; set; }

    public decimal AvailableStock { get; set; }

    public string DeliveryEstimate { get; set; } = null!;

    public DateTime? EstimatedDeliveryDate { get; set; }

    public string Status { get; set; } = null!;

    public string? ReviewNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Delivery? Delivery { get; set; }

    public virtual Inventory? Item { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
