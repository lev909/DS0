using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Courier
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int? Salary { get; set; }

    public virtual ICollection<Departure> Departures { get; set; } = new List<Departure>();
}
