using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class tbl_Basline_Sales_byCurrentYear
{
    public string? MemberCode { get; set; }

    public decimal? Point { get; set; }

    public decimal? Coin { get; set; }

    public string? DepartmentLevel1 { get; set; }

    public string? SaleType { get; set; }

    public int? RankId { get; set; }

    public int? YearTime { get; set; }
}
