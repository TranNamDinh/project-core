using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class communication_Communication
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

    public string? Channel { get; set; }

    public string? LanguageDefault { get; set; }

    public string? Name { get; set; }

    public string? Status { get; set; }

    public int? CommunicationTargetAudienceID { get; set; }

    public string? Cron { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string? Description { get; set; }

    public string? MessageType { get; set; }

    public string? MessageAction { get; set; }

    public string? ContentType { get; set; }

    public string? ContentVN { get; set; }

    public string? ContentEN { get; set; }

    public string? SubjectVN { get; set; }

    public string? SubjectEN { get; set; }

    public string? ImageURL { get; set; }

    public string? ExtraURL { get; set; }

    public string? NameUnsign { get; set; }

    public string? ExtraParam { get; set; }

    public string? TargetAudienceType { get; set; }

    public bool ImmediatelyOnEvent { get; set; }

    public string? EventType { get; set; }

    public string? BroadcastCategory { get; set; }

    public string? Actions { get; set; }

    public string? TargetScreen { get; set; }

    public virtual ICollection<EmailTemplate> EmailTemplates { get; set; } = new List<EmailTemplate>();
}
