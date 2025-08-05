using System;
using System.Collections.Generic;

namespace RSS.Models;

public partial class Scan
{
    public int ScanId { get; set; }

    public DateTime? StartDatetime { get; set; }

    public DateTime? EndDatetime { get; set; }

    public string? Result { get; set; }

    public string? Summary { get; set; }

    public int? ScanTypeId { get; set; }

    public string? UsedCommand { get; set; }

    public int? ScannedFilesCount { get; set; }

    public int? VirusedFilesCount { get; set; }

    public virtual ScanType? ScanType { get; set; }
}
