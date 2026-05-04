using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class CargoTipe
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? SpecialConditions { get; set; }

    public virtual ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();
}
