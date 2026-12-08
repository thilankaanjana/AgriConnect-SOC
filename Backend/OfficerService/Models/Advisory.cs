using System;
using System.Collections.Generic;

namespace OfficerService.Models;

public partial class Advisory
{
    public int AdvisoryId { get; set; }

    public int OfficerId { get; set; }

    public int? RequestId { get; set; }

    public string AdvisoryType { get; set; } = null!;

    public string TargetCrop { get; set; } = null!;

    public string Topic { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? AttachmentImage { get; set; }

    public string SeverityLevel { get; set; } = null!;

    public DateTime PublishedDate { get; set; }

    public virtual Officer Officer { get; set; } = null!;
}
