using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class Order
{
    public int OrderId { get; set; }

    public int ClientId { get; set; }

    public int? ManagerId { get; set; }

    public int ServiceId { get; set; }

    public int StatusId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public int Quantity { get; set; }

    public decimal Cost { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual User? Manager { get; set; }

    public virtual ICollection<OrderPart> OrderParts { get; set; } = new List<OrderPart>();

    public virtual Service Service { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;
}
