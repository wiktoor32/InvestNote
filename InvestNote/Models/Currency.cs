using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class Currency
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<BrokerageAccount> BrokerageAccounts { get; set; } = new List<BrokerageAccount>();
}
