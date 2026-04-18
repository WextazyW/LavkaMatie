using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class Direction
{
    public long DirectionId { get; set; }

    public string DirectionName { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
