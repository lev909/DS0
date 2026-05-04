using System;
using System.Collections.Generic;

namespace DS0.Models;

public partial class Manager
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Name { get; set; }

    public int? Salary { get; set; }

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();
}
