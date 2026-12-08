using System;
using System.Collections.Generic;

namespace FarmerService.Models;

public partial class Supplyrequest
{
    public int RequestId { get; set; }

    public int FarmerId { get; set; }

    public int? AssignedOfficerId { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public decimal RequiredQty { get; set; }

    public string Unit { get; set; } = null!;

    public DateTime ExpectedDate { get; set; }

    public string DeliveryAddressLine1 { get; set; } = null!;

    public string? DeliveryAddressLine2 { get; set; }

    public string? DeliveryAddressLine3 { get; set; }

    public string DeliveryDistrict { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? ReviewNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Farmer Farmer { get; set; } = null!;

    public virtual OrderInfo? OrderInfo { get; set; }
}
