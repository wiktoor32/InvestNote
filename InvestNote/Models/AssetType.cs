using System;
using System.Collections.Generic;

namespace InvestNote.Models;

public partial class AssetType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Instrument> Instruments { get; set; } = new List<Instrument>();
}
