using System;
using System.Collections.Generic;

namespace SupplierService.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string ContactNo { get; set; } = null!;

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public string? ProfilePic { get; set; }

    public string AccountStatus { get; set; } = null!;

    public string AddressLine1 { get; set; } = null!;

    public string? AddressLine2 { get; set; }

    public string? AddressLine3 { get; set; }

    public string District { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();

    public virtual ICollection<SupplierNotification> SupplierNotifications { get; set; } = new List<SupplierNotification>();
}
