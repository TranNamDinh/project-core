using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_MemberLoyaltyInfo
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public bool IsDeleted { get; set; }

    public long? DeleterUserId { get; set; }

    public DateTime? DeletionTime { get; set; }

    public int? TenantId { get; set; }

    public string MemberCode { get; set; } = null!;

    public decimal Point { get; set; }

    public decimal Coin { get; set; }

    public int? TempRankId { get; set; }

    public int? RankId { get; set; }

    public DateTime RankValidTo { get; set; }

    public string? Source { get; set; }

    public decimal? ExpiringCoin { get; set; }

    public decimal? PointToNextTempRank { get; set; }

    public decimal? PointToKeepRank { get; set; }

    public int? LastRank { get; set; }

    public decimal? TempPoint { get; set; }

    public string? DepartmentLevel1 { get; set; }

    public string SaleType { get; set; } = null!;

    public int? RankTypeId { get; set; }

    public virtual point_Rank? Rank { get; set; }

    public virtual point_Rank? TempRank { get; set; }

    public virtual ICollection<point_Member> point_Members { get; set; } = new List<point_Member>();
}
