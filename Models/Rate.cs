using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Rate
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? Ratio { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
