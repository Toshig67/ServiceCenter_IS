using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class Part
{
    public int PartId { get; set; }

    public int CategoryId { get; set; }

    public string PartName { get; set; } = null!;

    public string? Characteristics { get; set; }

    public string? Manufacturer { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<OrderPart> OrderParts { get; set; } = new List<OrderPart>();
}
