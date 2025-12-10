using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_CusLevelGEO
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public bool IsDeleted { get; set; }

    public long? DeleterUserId { get; set; }

    public DateTime? DeletionTime { get; set; }

    public int TenantId { get; set; }

    public string? SlsRegion_Level_8 { get; set; }

    public string? SlsRegion_Level_7 { get; set; }

    public string? SlsRegion_Level_6 { get; set; }

    public string? SlsRegion_Level_5 { get; set; }

    public string? SlsRegion_Level_4 { get; set; }

    public string? SlsRegion_Level_3 { get; set; }

    public string? SlsRegion_Level_2 { get; set; }

    public string? SlsRegion_Level_1 { get; set; }

    public string? Name_Level_8 { get; set; }

    public string? Name_Level_7 { get; set; }

    public string? Name_Level_6 { get; set; }

    public string? Name_Level_5 { get; set; }

    public string? Name_Level_4 { get; set; }

    public string? Name_Level_3 { get; set; }

    public string? Name_Level_2 { get; set; }

    public string? Name_Level_1 { get; set; }

    public string? CUST_CD { get; set; }
}
