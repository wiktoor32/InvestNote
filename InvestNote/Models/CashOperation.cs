using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class CashOperation
{
    public int Id { get; set; }

    public int BrokerageAccountId { get; set; }

    public int CashOperationTypeId { get; set; }

    public decimal Amount { get; set; }

    public DateOnly OperationDate { get; set; }

    public string? Note { get; set; }

    public virtual BrokerageAccount BrokerageAccount { get; set; } = null!;

    public virtual CashOperationType CashOperationType { get; set; } = null!;
}
