using System;
using System.Collections.Generic;

namespace AdminService.Models;

public partial class Admin
{
    public int AdminId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string ContactNo { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? ProfilePic { get; set; }

    public string? Address { get; set; }

    public string? District { get; set; }

    public string AccountStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AdminNotification> AdminNotifications { get; set; } = new List<AdminNotification>();

    public virtual ICollection<Auditlog> Auditlogs { get; set; } = new List<Auditlog>();

    public virtual ICollection<ServiceRegistry> ServiceRegistries { get; set; } = new List<ServiceRegistry>();
}
