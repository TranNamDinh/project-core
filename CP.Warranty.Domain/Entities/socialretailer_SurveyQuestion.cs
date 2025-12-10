using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class socialretailer_SurveyQuestion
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

    public int SurveyId { get; set; }

    public string? Question { get; set; }

    public string? QuestionType { get; set; }

    public string? DefaultValue { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsRequired { get; set; }
}
