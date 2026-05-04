using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class TransportTipe
{
    public int Id { get; set; }

    public string? Model { get; set; }

    public string? Description { get; set; }

    public int? Capacity { get; set; }

    public virtual ICollection<Transport> Transports { get; set; } = new List<Transport>();
}
