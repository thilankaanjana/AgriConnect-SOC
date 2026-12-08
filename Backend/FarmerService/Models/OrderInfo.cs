using System;
using System.Collections.Generic;

namespace FarmerService.Models;

public partial class OrderInfo
{
    public int OrderId { get; set; }

    public int RequestId { get; set; }

    public int QuotationId { get; set; }

    public int SupplierId { get; set; }

    public decimal TotalAmount { get; set; }

    public string OrderStatus { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public virtual Supplyrequest Request { get; set; } = null!;
}
