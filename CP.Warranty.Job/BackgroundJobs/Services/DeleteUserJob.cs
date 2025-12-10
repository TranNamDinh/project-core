using CP.Warranty.Job.BackgroundJobs.Args;
using CP.Warranty.Job.Commons;
using CP.Warranty.Job.Dtos;
using CP.Warranty.Job.Interfaces;
using CP.Warranty.Job.Service;
using CP.Warranty.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Job.BackgroundJobs.Services
{
    public class DeleteUserJob : IBackgroundJob<DeleteUserArgs>
    {
        private readonly SysDbWriteContext _dbContextWrite;
        private readonly ISyncDeletedMembers _syncDeleteMember;
        private readonly ILogger<DeleteUserJob> _logger;
        private readonly SyncUserService _syncUserService;

        public DeleteUserJob(
            SysDbWriteContext dbContextWrite,
            ISyncDeletedMembers syncDeleteMember,
            ILogger<DeleteUserJob> logger,
            SyncUserService syncUserService
            )
        {
            _dbContextWrite = dbContextWrite;
            _syncDeleteMember = syncDeleteMember;
            _logger = logger;
            _syncUserService= syncUserService;
        }

        public async Task ExecuteAsync(DeleteUserArgs args, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Start delete user job for {MemberCode}", args.MemberCode);

            using var transaction = await _dbContextWrite.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var request = await _dbContextWrite.consumerdb_DeleteProfileRequests
                    .FirstOrDefaultAsync(s => s.Id == args.RequestId && s.MemberCode == args.MemberCode, cancellationToken);

                if (request == null)
                {
                    _logger.LogWarning("Request not found for {MemberCode}", args.MemberCode);
                    return;
                }

                var consumer = await _dbContextWrite.consumerdb_ConsumerProfiles
                    .FirstOrDefaultAsync(x => x.MemberCode == args.MemberCode, cancellationToken);

                if (consumer != null)
                {
                    _dbContextWrite.consumerdb_ConsumerProfiles.Remove(consumer);
                }

                var outlets = await _dbContextWrite.socialretailer_OutletInfos
                    .Where(s => s.MemberCode == args.MemberCode)
                    .ToListAsync(cancellationToken);

                _dbContextWrite.socialretailer_OutletInfos.RemoveRange(outlets);

                await _syncDeleteMember.SyncDeletedMember(args.MemberCode);

                request.Status = Common.DeleteProfileRequestStatus.Deleted;
                request.ApproveBy = args.ApproveBy;
                request.ApproveDate = args.ApproveDate;
                _dbContextWrite.consumerdb_DeleteProfileRequests.Update(request);

                var user = await _dbContextWrite.Users.FirstOrDefaultAsync(x => x.PhoneNumber == consumer.Phone, cancellationToken);

                if (user != null)
                {
                    user.LockoutEndDateUtc = DateTime.MaxValue;
                    user.IsActive = false;
                    user.IsLockoutEnabled = true;

                    await _syncUserService.SyncDataToNECNew(user, args.TenantId, 0, args.ApproveBy, UserActionConsts.Update);

                    //_dbContextWrite.Users.Remove(user);
                }

                var transactions = await _dbContextWrite.point_Transactions
                    .Where(s => s.MemberCode == args.MemberCode)
                    .ToListAsync(cancellationToken);

                foreach (var item in transactions)
                {
                    item.MemberCode = "Unknown";
                    item.Point = 0;
                    _dbContextWrite.point_Transactions.Update(item);
                }

                await _dbContextWrite.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("End delete user job for {MemberCode}", args.MemberCode);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Delete user job failed for {MemberCode}", args.MemberCode);
            }
        }
    }
}
