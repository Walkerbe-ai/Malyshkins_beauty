using System;
using System.Collections.Generic;

namespace Malyshkins_beauty.Data.Models;

public partial class Service
{
    public int IdService { get; set; }

    public string? NameService { get; set; }

    public int? CostService { get; set; }

    public int IdCategory { get; set; }

    public string? DescriptionService { get; set; }

    public TimeOnly? TimeService { get; set; }

    public virtual ICollection<CatalogService> CatalogServices { get; set; } = new List<CatalogService>();

    public virtual CategoryService IdCategoryNavigation { get; set; } = null!;
}
