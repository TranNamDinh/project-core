using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class Serial
{
    public string Serial1 { get; set; } = null!;

    public string? ProductCode { get; set; }

    public string? ProductName1 { get; set; }

    public string? ProductName2 { get; set; }

    public string? HierarchyL1 { get; set; }

    public string? HierarchyL2 { get; set; }

    public string? HierarchyL3 { get; set; }

    public string? HierarchyL4 { get; set; }

    public string? HierarchyL5 { get; set; }
}
