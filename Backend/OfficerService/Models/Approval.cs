using System;
using System.Collections.Generic;

namespace OfficerService.Models;

public partial class Approval
{
    public int ApprovalId { get; set; }

    public int OfficerId { get; set; }

    public int RequestId { get; set; }

    public int? QuotationId { get; set; }

    public int? SupplierId { get; set; }

    public string VerificationType { get; set; } = null!;

    public string ComplianceStatus { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int PassedChecks { get; set; }

    public int TotalChecks { get; set; }

    public string? Remarks { get; set; }

    public DateTime ActionDate { get; set; }

    public virtual Officer Officer { get; set; } = null!;
}
