using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class MasterService
{
    public long MasterServiceId { get; set; }

    public long MasterUserId { get; set; }

    public long ServiceId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual User MasterUser { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
