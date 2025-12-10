using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class consumerdb_TargetAudienceUser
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

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? ZaloChatID { get; set; }

    public string? Email { get; set; }

    public string? FacebookID { get; set; }

    public string? MemberCode { get; set; }

    public string? CommunicationLanguage { get; set; }

    public string? NameUnSign { get; set; }

    public int? TargetAudienceID { get; set; }
}
