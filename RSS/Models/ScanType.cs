using System;
using System.Collections.Generic;

namespace RSS.Models;

public partial class ScanType
{
    public int ScanTypeId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Scan> Scans { get; set; } = new List<Scan>();
}
