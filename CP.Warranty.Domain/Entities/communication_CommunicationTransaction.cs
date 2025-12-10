using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class communication_CommunicationTransaction
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public int TenantId { get; set; }

    public string? CommunicationID { get; set; }

    public string? Channel { get; set; }

    public string? MemberName { get; set; }

    public string? Phone { get; set; }

    public string? ZaloChatID { get; set; }

    public string? Email { get; set; }

    public string? FacebookID { get; set; }

    public string? MemberCode { get; set; }

    public string? Content { get; set; }

    public string? Subject { get; set; }

    public string? OutletCode { get; set; }
}
