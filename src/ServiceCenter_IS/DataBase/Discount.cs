using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class Discount
{
    public int DiscountId { get; set; }

    public string DiscountName { get; set; } = null!;

    public int DiscountPercent { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
