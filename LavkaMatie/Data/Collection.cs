using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class Collection
{
    public long CollectionId { get; set; }

    public string CollectionName { get; set; } = null!;

    public string? Description { get; set; }

    public string? PhotoPath { get; set; }

    public virtual ICollection<ServiceCollection> ServiceCollections { get; set; } = new List<ServiceCollection>();
}
