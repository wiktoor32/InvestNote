using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class CashOperationType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public short Direction { get; set; }

    public virtual ICollection<CashOperation> CashOperations { get; set; } = new List<CashOperation>();
}
