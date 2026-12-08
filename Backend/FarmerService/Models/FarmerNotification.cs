using System;
using System.Collections.Generic;

namespace FarmerService.Models;

public partial class FarmerNotification
{
    public int NotificationId { get; set; }

    public int FarmerId { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? Link { get; set; }

    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Farmer Farmer { get; set; } = null!;
}
