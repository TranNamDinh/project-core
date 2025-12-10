using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class Log_MT
{
    public DateTime CreationTime { get; set; }

    public string Serial { get; set; } = null!;

    public bool IsMT { get; set; }
}
