using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class Review
{
    public long ReviewId { get; set; }

    public long AuthorUserId { get; set; }

    public long? ServiceId { get; set; }

    public long? MasterUserId { get; set; }

    public short Rating { get; set; }

    public string? ReviewText { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User AuthorUser { get; set; } = null!;

    public virtual User? MasterUser { get; set; }

    public virtual Service? Service { get; set; }
}
