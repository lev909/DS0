using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Departure
{
    public int Id { get; set; }

    public DateTime? TimeStart { get; set; }

    public DateTime? TimeOver { get; set; }

    public string? Status { get; set; }

    public int? Distance { get; set; }

    public int? CourierId { get; set; }

    public int? TransportId { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string DisplayInfo { get; set; }

    public virtual Courier? Courier { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Transport? Transport { get; set; }
}
