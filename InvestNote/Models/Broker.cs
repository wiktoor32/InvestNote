using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class Broker
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public virtual ICollection<BrokerageAccount> BrokerageAccounts { get; set; } = new List<BrokerageAccount>();
}
