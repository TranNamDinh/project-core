using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class Outlet
{
    public string? MemberCode { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? BankAccountNumber { get; set; }

    public string? BankAccountName { get; set; }

    public string? BankName { get; set; }

    public string? BossName { get; set; }

    public string? Address { get; set; }

    public string? OutletType { get; set; }

    public DateTime CreationTime { get; set; }

    public string? RegionCode { get; set; }

    public string? Region { get; set; }

    public string? AreaCode { get; set; }

    public string? Area { get; set; }

    public string? ProvinceCode { get; set; }

    public string? Province { get; set; }

    public string? DistrictCode { get; set; }

    public string? District { get; set; }
}
