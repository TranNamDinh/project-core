using CP.Warranty.Domain.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Persistence.Interceptors;

public sealed class UpdateAuditableEntitiesInterceptor
    : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IMessageContextFlag _contextFlag;

    public UpdateAuditableEntitiesInterceptor(IHttpContextAccessor httpContextAccessor, IMessageContextFlag contextFlag)
    {
        _httpContextAccessor = httpContextAccessor;
        _contextFlag = contextFlag;
    }
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        DbContext? dbContext = eventData.Context;

        if (dbContext is null)
        {
            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);
        }

        var entries = dbContext.ChangeTracker.Entries()
     .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);

        var currentUserId = GetCurrentUserId();
        var currentUsername = GetCurrentUsername();
        foreach (var entry in entries)
        {
            if (_contextFlag.IsManualAuditContext == true)
            {

            }

            // 🔹 Added
            if (entry.State == EntityState.Added)
            {
                SetProperty(entry, "IsActive", true);
                SetProperty(entry, "CreationTime", DateTime.Now);
                SetProperty(entry, "UserCreatedId", (int)currentUserId);
                SetProperty(entry, "RecordStatus", AuditStatus.Active); // 1 = Active
                SetProperty(entry, "CreatedDate", DateTime.Now); 
                SetProperty(entry, "TenantId", 1); // 1 = Default
                SetProperty(entry, "IsDeleted", false); // 0 = Default
                SetProperty(entry, "CreatorUserId", currentUserId);
                SetProperty(entry, "CreatorName", currentUsername);
            }

            // 🔹 Modified
            if (entry.State == EntityState.Modified)
            {
                SetProperty(entry, "LastModificationTime", DateTime.Now);
                SetProperty(entry, "LastModifierUserId", currentUserId);
            }

            // 🔹 Deleted => Soft Delete
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;

                SetProperty(entry, "LastModificationTime", DateTime.Now);
                SetProperty(entry, "LastModifierUserId", currentUserId);
                SetProperty(entry, "RecordStatus", AuditStatus.Deleted); // 0 = Deleted
            }
        }


        return base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }
    public long GetCurrentUserId()
    {
        var userIdString = _httpContextAccessor?.HttpContext?.Request?.Headers["olduserid"].ToString();
        return long.Parse(userIdString);
    }
    private string GetCurrentUsername()
    {
        var usernameClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name);
        if (usernameClaim != null)
        {
            return usernameClaim.Value;
        }
        return "";
    }

    private void SetProperty(EntityEntry entry, string propertyName, object? value)
    {
        var prop = entry.Metadata.FindProperty(propertyName);
        if (prop != null)
        {
            entry.Property(propertyName).CurrentValue = value;
        }
    }
}
