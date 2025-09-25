using System;
using System.Collections.Generic;

namespace Malyshkins_beauty.Data.Models;

public partial class CategoryService
{
    public int IdCategory { get; set; }

    public string? NameCategory { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
