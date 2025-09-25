using System;
using System.Collections.Generic;

namespace Malyshkins_beauty.Data.Models;

public partial class Statusorder
{
    public int IdStatusOrder { get; set; }

    public string NameStatusOrder { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
