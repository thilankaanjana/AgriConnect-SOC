using System;
using System.Collections.Generic;

namespace FarmerService.Models;

public partial class Farmer
{
    public int FarmerId { get; set; }

    public string FirstName { get; set; } = null!;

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

    public virtual ICollection<Croplisting> Croplistings { get; set; } = new List<Croplisting>();

    public virtual ICollection<FarmerNotification> FarmerNotifications { get; set; } = new List<FarmerNotification>();

    public virtual ICollection<Supplyrequest> Supplyrequests { get; set; } = new List<Supplyrequest>();
}
