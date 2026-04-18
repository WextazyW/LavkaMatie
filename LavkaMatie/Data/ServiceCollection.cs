using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class ServiceCollection
{
    public long ServiceCollectionId { get; set; }

    public long ServiceId { get; set; }

    public long CollectionId { get; set; }

    public virtual Collection Collection { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
