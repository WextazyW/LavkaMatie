using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class QualificationRequest
{
    public long RequestId { get; set; }

    public long MasterUserId { get; set; }

    public long TargetLevelId { get; set; }

    public string Status { get; set; } = null!;

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public long? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public virtual User MasterUser { get; set; } = null!;

    public virtual User? ReviewedByNavigation { get; set; }

    public virtual QualificationLevel TargetLevel { get; set; } = null!;
}
