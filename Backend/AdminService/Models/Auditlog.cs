using System;
using System.Collections.Generic;

namespace AdminService.Models;

public partial class Auditlog
{
    public int LogId { get; set; }

    public int? AdminId { get; set; }

    public int UserId { get; set; }

    public string ActorName { get; set; } = null!;

    public string UserRole { get; set; } = null!;

    public string ActionType { get; set; } = null!;

    public string? Details { get; set; }

    public DateTime Timestamp { get; set; }

    public virtual Admin? Admin { get; set; }
}
