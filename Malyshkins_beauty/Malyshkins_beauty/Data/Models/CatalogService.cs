using System;
using System.Collections.Generic;

namespace Malyshkins_beauty.Data.Models;

public partial class CatalogService
{
    public int IdcatalogServices { get; set; }

    public int? CostServices { get; set; }

    public int? IdService { get; set; }

    public int? IdOrder { get; set; }

    public virtual Order? IdOrderNavigation { get; set; }

    public virtual Service? IdServiceNavigation { get; set; }
}
