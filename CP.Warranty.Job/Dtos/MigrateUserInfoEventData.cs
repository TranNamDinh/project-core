using System.ComponentModel;

namespace CP.Warranty.Job.Dtos
{
    public class MigrateUserInfoEventData
    {
        public string? UserName { get; set; } //username modified
        public int TenantId { get; set; }
        public int UserId { get; set; }
        public UserPublishSync UserInfo { get; set; }
    }

    public class UserPublishSync
    {
        public UserActionConsts? TypeSync { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool? IsTwoFactorEnabled { get; set; }
        public bool? ShouldChangePasswordOnNextLogin { get; set; }
        public string RegionCode { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string AppFrom { get; set; }
        public UserTypeConsts? UserType { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int UserCreatedId { get; set; }
        public int? UserModifiedId { get; set; }
        public int? RecordStatus { get; set; } = 1;
        public bool IsActive { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
    public enum UserActionConsts
    {
        [Description("Tạo")]
        Create = 1,

        [Description("Cập nhật")]
        Update = 2,

        [Description("Đổi mật khẩu")]
        UpdatePassword = 3,

        [Description("Xóa")]
        Delete = 4,
    }

    public enum UserTypeConsts
    {
        [Description("Nhân sự")]
        Employee = 1,

        [Description("Đối tác")]
        Partner = 2,
    }
}
