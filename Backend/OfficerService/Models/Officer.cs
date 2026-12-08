using System;
using System.Collections.Generic;

namespace OfficerService.Models;

public partial class Officer
{
    public int OfficerId { get; set; }

    public string? EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string ContactNo { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? ProfilePic { get; set; }

    public string AccountStatus { get; set; } = null!;

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? AddressLine3 { get; set; }

    public string District { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Advisory> Advisories { get; set; } = new List<Advisory>();

    public virtual ICollection<Approval> Approvals { get; set; } = new List<Approval>();

    public virtual ICollection<OfficerNotification> OfficerNotifications { get; set; } = new List<OfficerNotification>();
}
