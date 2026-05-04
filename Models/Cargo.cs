using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Cargo
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public int? CargoTipeId { get; set; }

    public int? Weight { get; set; }

    public int? Volume { get; set; }

    public string? Description { get; set; }

    public virtual CargoTipe? CargoTipe { get; set; }

    public virtual Order? Order { get; set; }
}
