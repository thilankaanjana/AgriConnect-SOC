using System;
using System.Collections.Generic;

namespace AdminService.Models;

public partial class ServiceRegistry
{
    public int ServiceId { get; set; }

    public int? ManagedByAdminId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string BaseUrl { get; set; } = null!;

    public string HealthEndpoint { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Admin? ManagedByAdmin { get; set; }

    public virtual ICollection<ServiceHealthLog> ServiceHealthLogs { get; set; } = new List<ServiceHealthLog>();
}
