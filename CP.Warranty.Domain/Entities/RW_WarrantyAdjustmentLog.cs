using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class RW_WarrantyAdjustmentLog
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

    public string? Approver { get; set; }

    public string? Serial { get; set; }

    public DateTime? Old_InternalExpiredDate_MainDevice { get; set; }

    public DateTime? Old_PublicExpiredDate_MainDevice { get; set; }

    public DateTime? Old_InternalExpiredDate_Accessory { get; set; }

    public DateTime? Old_PublicExpiredDate_Accessory { get; set; }

    public DateTime? New_InternalExpiredDate_MainDevice { get; set; }

    public DateTime? New_PublicExpiredDate_MainDevice { get; set; }

    public DateTime? New_InternalExpiredDate_Accessory { get; set; }

    public DateTime? New_PublicExpiredDate_Accessory { get; set; }

    public DateTime? BusinessDate { get; set; }

    public string? Description { get; set; }

    public string? Source { get; set; }

    public string? New_Address { get; set; }

    public string? New_CustomerName { get; set; }

    public string? New_DistrictCode { get; set; }

    public string? New_DistrictName { get; set; }

    public string? New_Email { get; set; }

    public string? New_Phone { get; set; }

    public string? New_ProvinceCode { get; set; }

    public string? New_ProvinceName { get; set; }

    public string? Old_Address { get; set; }

    public string? Old_CustomerName { get; set; }

    public string? Old_DistrictCode { get; set; }

    public string? Old_DistrictName { get; set; }

    public string? Old_Email { get; set; }

    public string? Old_Phone { get; set; }

    public string? Old_ProvinceCode { get; set; }

    public string? Old_ProvinceName { get; set; }

    public int New_EffectRegistration { get; set; }

    public int Old_EffectRegistration { get; set; }
}
