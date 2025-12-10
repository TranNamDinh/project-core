using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class socialretailer_VisitPlanDetail
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    public string? DIST_CD { get; set; }

    public string? SLSMAN_CD { get; set; }

    public string? CYCLE_CD { get; set; }

    public DateTime? VISIT_DT { get; set; }

    public string? CUST_CD { get; set; }

    public int? VISIT_WEEK { get; set; }

    public string? DUPLICATE_IND { get; set; }

    public string? UPLDW_STATUS { get; set; }

    public DateTime? SVR_UPLDW_DT { get; set; }

    public int? VERSION { get; set; }

    public string? SYNCOPERATION { get; set; }

    public DateTime? SYNCVERSION { get; set; }

    public string? SYNCFLAG { get; set; }

    public int? ROUTE_CUST_SEQ { get; set; }

    public int? ACTUAL_SEQ { get; set; }

    public string? RS_IND { get; set; }
}
