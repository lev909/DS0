using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Transport
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? TransportTipeId { get; set; }

    public string? IsAviable { get; set; }

    public string? RegistrationNumber { get; set; }

    public virtual ICollection<Departure> Departures { get; set; } = new List<Departure>();

    public virtual TransportTipe? TransportTipe { get; set; }
}
