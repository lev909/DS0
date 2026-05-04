using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Order
{
    public int Id { get; set; }

    public string? AddressFrom { get; set; }

    public string? AddressTo { get; set; }

    public string? DeliveryTipe { get; set; }

    public int? RateId { get; set; }

    public int? ClientId { get; set; }

    public int? DepartureId { get; set; }

    public string? Status { get; set; }

    public int? Cost { get; set; }

    public DateTime? TimeStart { get; set; }

    public DateTime? TimeOver { get; set; }

    public DateOnly? Date { get; set; }

    public virtual ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();

    public virtual Client? Client { get; set; }

    public virtual Departure? Departure { get; set; }

    public virtual Rate? Rate { get; set; }
}
