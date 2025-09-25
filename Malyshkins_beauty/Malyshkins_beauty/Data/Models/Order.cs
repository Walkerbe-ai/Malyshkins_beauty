using System;
using System.Collections.Generic;

namespace Malyshkins_beauty.Data.Models;

public partial class Order
{
    public int IdOrders { get; set; }

    public string? NameClient { get; set; }

    public string? NumberPhone { get; set; }

    public int? IdEmployee { get; set; }

    public DateTime DataOrder { get; set; }

    public TimeOnly? StartTimeOrder { get; set; }

    public int? IdStatus { get; set; }

    public TimeOnly? FinalTimeOrder { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<CatalogService> CatalogServices { get; set; } = new List<CatalogService>();

    public virtual User? IdEmployeeNavigation { get; set; }

    public virtual Statusorder? IdStatusNavigation { get; set; }
}
