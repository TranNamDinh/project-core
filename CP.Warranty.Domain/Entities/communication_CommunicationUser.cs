using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class communication_CommunicationUser
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public int TenantId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? ZaloChatID { get; set; }

    public string? Email { get; set; }

    public string? FacebookID { get; set; }

    public string? MemberCode { get; set; }

    public string? CommunicationLanguage { get; set; }

    public int? TargetAudienceLinkID { get; set; }

    public int? CommunicationTargetAudienceID { get; set; }

    public string? CommunicationChannel { get; set; }

    public string? OutletCode { get; set; }

    public string? Param1 { get; set; }

    public string? Param2 { get; set; }

    public string? Param3 { get; set; }

    public string? Param4 { get; set; }

    public string? Param5 { get; set; }
}
