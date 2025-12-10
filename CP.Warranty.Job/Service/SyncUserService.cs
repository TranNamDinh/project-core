using Casper.Library.RabbitMq;
using CP.Warranty.Job.Dtos;
using CP.Warranty.Persistence;
using Newtonsoft.Json;

namespace CP.Warranty.Job.Service;

public class SyncUserService
{
    private readonly IRabbitMqService _rabbitMqService;
    public SyncUserService(IRabbitMqService rabbitMqService)
    {
        _rabbitMqService = rabbitMqService;
    }
    public async Task SyncDataToNECNew(User user, int? tenantId, long? userId, string? userNameModify, UserActionConsts typeSync)
    {

        var userPublish = new UserPublishSync
        {
            TypeSync = typeSync,
            UserName = user.UserName,
            FullName = user.Name,
            PhoneNumber = user.PhoneNumber,
            Email = user.EmailAddress,
            Password = user.Password,
            IsTwoFactorEnabled = user.IsTwoFactorEnabled,
            ShouldChangePasswordOnNextLogin = user.ShouldChangePasswordOnNextLogin,
            RegionCode = user.RegionCode,
            Name = user.Name,
            Surname = user.Surname,
            AppFrom = "Sales",
            UserType = UserTypeConsts.Partner,
            RecordStatus = 1,
            IsActive = user.IsActive,
            CreatedOn = DateTime.Now,
            ModifiedOn = DateTime.Now,
            UserCreatedId = 0,
            UserModifiedId = 0
        };

        var eventData = new MigrateUserInfoEventData
        {
            TenantId = 1,
            UserName = userNameModify ?? "",
            UserId = userId.HasValue ? (int)userId.Value : 0,
            UserInfo = userPublish
        };

        // Publish message lên RabbitMQ queue
        await _rabbitMqService.PublishAsync(nameof(MigrateUserInfoEventData), JsonConvert.SerializeObject(eventData));
    }
}