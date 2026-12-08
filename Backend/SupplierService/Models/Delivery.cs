using System;
using System.Collections.Generic;

namespace SupplierService.Models;

public partial class Delivery
{
    public int DeliveryId { get; set; }

    public int QuotationId { get; set; }

    public int OrderId { get; set; }

    public string DeliveryStatus { get; set; } = null!;

    public DateTime? DispatchedDate { get; set; }

    public DateTime? DeliveredDate { get; set; }

    public string? Remarks { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Quotation Quotation { get; set; } = null!;
}
