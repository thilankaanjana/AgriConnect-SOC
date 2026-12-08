using System;
using System.Collections.Generic;

namespace FarmerService.Models;

public partial class Croplisting
{
    public int CropId { get; set; }

    public int FarmerId { get; set; }

    public string CropName { get; set; } = null!;

    public string? Variety { get; set; }

    public string QualityLabel { get; set; } = null!;

    public decimal AvailableQty { get; set; }

    public string Unit { get; set; } = null!;

    public string? QtyText { get; set; }

    public decimal UnitPrice { get; set; }

    public string? Location { get; set; }

    public string? ContactNo { get; set; }

    public string? CropImage { get; set; }

    public DateTime? HarvestDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CropOrder> CropOrders { get; set; } = new List<CropOrder>();

    public virtual Farmer Farmer { get; set; } = null!;
}
