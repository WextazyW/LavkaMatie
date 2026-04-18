using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class Service
{
    public long ServiceId { get; set; }

    public long DirectionId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int DurationMin { get; set; }

    public string? PhotoPath { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual Direction Direction { get; set; } = null!;

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<ServiceCollection> ServiceCollections { get; set; } = new List<ServiceCollection>();

    public virtual User? UpdatedByNavigation { get; set; }
}
