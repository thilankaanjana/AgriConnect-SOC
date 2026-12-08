using System;
using System.Collections.Generic;

namespace FarmerService.Models;

public partial class CropOrder
{
    public int CropOrderId { get; set; }

    public int CropId { get; set; }

    public int? BuyerUserId { get; set; }

    public string BuyerName { get; set; } = null!;

    public string BuyerRole { get; set; } = null!;

    public string BuyerContact { get; set; } = null!;

    public string? BuyerEmail { get; set; }

    public decimal OrderedQty { get; set; }

    public decimal UnitPriceAtOrder { get; set; }

    public decimal TotalAmount { get; set; }

    public string? DeliveryAddressLine1 { get; set; }

    public string? DeliveryAddressLine2 { get; set; }

    public string? DeliveryAddressLine3 { get; set; }

    public string? DeliveryDistrict { get; set; }

    public string? BuyerNote { get; set; }

    public string OrderStatus { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public virtual Croplisting Crop { get; set; } = null!;
}
