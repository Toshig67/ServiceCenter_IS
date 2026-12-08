using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class Service
{
    public int ServiceId { get; set; }

    public int? DiscountId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public virtual Discount? Discount { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
