using System;
using System.Collections.Generic;

namespace OfficerService.Models;

public partial class OfficerNotification
{
    public int NotificationId { get; set; }

    public int OfficerId { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? Link { get; set; }

    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Officer Officer { get; set; } = null!;
}
