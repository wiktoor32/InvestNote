using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class Transaction
{
    public int Id { get; set; }

    public int BrokerageAccountId { get; set; }

    public int InstrumentId { get; set; }

    public int TransactionTypeId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Fee { get; set; }

    public DateOnly TransactionDate { get; set; }

    public string? Note { get; set; }

    public virtual BrokerageAccount BrokerageAccount { get; set; } = null!;

    public virtual Instrument Instrument { get; set; } = null!;

    public virtual TransactionType TransactionType { get; set; } = null!;
}
