using System;
using System.Collections.Generic;

namespace AdminService.Models;

public partial class ServiceHealthLog
{
    public int HealthLogId { get; set; }

    public int ServiceId { get; set; }

    public string Status { get; set; } = null!;

    public int? ResponseTimeMs { get; set; }

    public int? HttpStatusCode { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime CheckedAt { get; set; }

    public virtual ServiceRegistry Service { get; set; } = null!;
}
