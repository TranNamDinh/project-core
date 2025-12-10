using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class SPParasLog
{
    public int parameter_id { get; set; }

    public string? store_procedure_name { get; set; }

    public string? store_procedure_parameter_log { get; set; }

    public DateTime? created_date_time { get; set; }
}
