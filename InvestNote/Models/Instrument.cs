using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class Instrument
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Symbol { get; set; } = null!;

    public string Isin { get; set; } = null!;

    public int AssetTypeId { get; set; }

    public virtual AssetType AssetType { get; set; } = null!;

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
