using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class Authorization
{
    public int AuthorizationId { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual User? User { get; set; }
}
