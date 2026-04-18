using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class QualificationLevel
{
    public long LevelId { get; set; }

    public string LevelName { get; set; } = null!;

    public int LevelRank { get; set; }

    public virtual ICollection<QualificationRequest> QualificationRequests { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
