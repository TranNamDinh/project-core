using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class surveys_SurveyQuestion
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

    public string? Code { get; set; }

    public string? ContentVN { get; set; }

    public string? SurveyCode { get; set; }

    public string? QuestionType { get; set; }

    public int? Ordering { get; set; }

    public string? ContentEN { get; set; }

    public bool AttachImage { get; set; }

    public string? ImageHaft_Link { get; set; }

    public string? ImageNone_Link { get; set; }

    public string? Image_Full_Link { get; set; }

    public float? Maxvalue { get; set; }

    public float? Minvalue { get; set; }

    public float? StepPass { get; set; }

    public bool Required { get; set; }
}
