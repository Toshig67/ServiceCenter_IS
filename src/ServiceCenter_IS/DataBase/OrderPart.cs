using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class OrderPart
{
    public int OrderId { get; set; }

    public int PartId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Part Part { get; set; } = null!;
}
