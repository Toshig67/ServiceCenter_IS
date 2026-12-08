using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public int AuthorizationId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsBlocked { get; set; }

    public virtual Authorization Authorization { get; set; } = null!;

    public virtual ICollection<Order> OrderClients { get; set; } = new List<Order>();

    public virtual ICollection<Order> OrderManagers { get; set; } = new List<Order>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<SupportMessage> SupportMessages { get; set; } = new List<SupportMessage>();
}
