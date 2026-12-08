using System;
using System.Collections.Generic;

namespace ServiceCenter_IS.DataBase;

public partial class SupportMessage
{
    public int MessageId { get; set; }

    public int SenderId { get; set; }

    public string MessageText { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public virtual User Sender { get; set; } = null!;
}
