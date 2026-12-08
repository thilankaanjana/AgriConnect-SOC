using System;
using System.Collections.Generic;

namespace SupplierService.Models;

public partial class SupplierNotification
{
    public int NotificationId { get; set; }

    public int SupplierId { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? Link { get; set; }

    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
