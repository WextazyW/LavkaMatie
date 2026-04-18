using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class Appointment
{
    public long AppointmentId { get; set; }

    public long ClientUserId { get; set; }

    public long MasterServiceId { get; set; }

    public DateTime AppointmentAt { get; set; }

    public DateOnly QueueDate { get; set; }

    public int QueueNumber { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User ClientUser { get; set; } = null!;

    public virtual MasterService MasterService { get; set; } = null!;
}
