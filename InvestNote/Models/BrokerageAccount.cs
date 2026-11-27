using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class BrokerageAccount
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int BrokerId { get; set; }

    public int CurrencyId { get; set; }

    public bool IsActive { get; set; }

    public virtual Broker Broker { get; set; } = null!;

    public virtual ICollection<CashOperation> CashOperations { get; set; } = new List<CashOperation>();

    public virtual Currency Currency { get; set; } = null!;

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
