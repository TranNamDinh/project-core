using CP.Warranty.Domain.Shared.Consts;
using CP.Warranty.Job.BackgroundJobs.Args;
using CP.Warranty.Persistence;
using CP.Warranty.Persistence.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Job.BackgroundJobs.Services
{
    public class RunSegmentSingleMemberJob : IBackgroundJob<SegmentationAgrs>
    {
        private readonly ILogger<RunSegmentSingleMemberJob> _logger;
        private readonly SysDbWriteContext _dbWrite;
        private readonly SysDbReadContext _dbRead;

        public RunSegmentSingleMemberJob(SysDbReadContext sysDbRead, SysDbWriteContext sysDbWrite, ILogger<RunSegmentSingleMemberJob> logger)
        {
            _dbRead = sysDbRead;
            _dbWrite = sysDbWrite;
            _logger = logger;
        }

        public async Task ExecuteAsync(SegmentationAgrs args, CancellationToken cancellationToken = default)
        {
            using var transaction = await _dbWrite.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                _logger.LogInformation("Segmentation Business Immediately Process with TenantId {TenantId}, UserID {UserId}, MemberCode {MemberCode}", 
                    args.TenantId, args.UserId, args.MemberCode);

                foreach (var targetAudienceHeaderId in args.TargetAudienceHeaderIds)
                {
                    _logger.LogInformation("Processing Target Audience ID: {TargetAudienceHeaderId}", targetAudienceHeaderId);

                    await RemoveExistingTargetUsers(targetAudienceHeaderId, args.MemberCode);
                    
                    var memberProfile = await GetUserForInsert(targetAudienceHeaderId, args.MemberCode);
                    if (memberProfile.Count > 0)
                    {
                        await _dbWrite.consumerdb_TargetAudienceUsers.AddRangeAsync(memberProfile, cancellationToken);
                    }
                }

                await _dbWrite.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("Segmentation Business Immediately Process Success. Processed {Count} target audiences", args.TargetAudienceHeaderIds.Count);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Segmentation Business Immediately Error");
                throw new Exception("Calculate Segment Fail", ex);
            }
        }

        private async Task RemoveExistingTargetUsers(int targetAudienceHeaderId, string memberCode)
        {
            var targetUsers = _dbWrite.consumerdb_TargetAudienceUsers
                .Where(s => s.TargetAudienceID == targetAudienceHeaderId && s.MemberCode == memberCode);
            _dbWrite.consumerdb_TargetAudienceUsers.RemoveRange(targetUsers);
        }

        private async Task<List<consumerdb_TargetAudienceUser>> GetUserForInsert(int targetAudienceHeaderId, string memberCode)
        {
            var queryContext = BuildQueryContext(targetAudienceHeaderId, memberCode);
            
            var salesInvoiceQuery = ApplyConditions(queryContext);
            var memberQuery = BuildMemberQuery(queryContext.ConsumerProfileQuery, salesInvoiceQuery, queryContext.FlagCondition);
            var selectTopQuery = await ApplyTopSorting(memberQuery, targetAudienceHeaderId);

            return MapToTargetAudienceUsers(selectTopQuery, targetAudienceHeaderId);
        }

        private QueryContext BuildQueryContext(int targetAudienceHeaderId, string memberCode)
        {
            var context = new QueryContext
            {
                ConsumerProfileQuery = BuildConsumerProfileQuery(memberCode),
                SalesInvoiceHeaderQuery = _dbRead.consumerdb_SalesInvoiceHeaders,
                SalesInvoiceDetailQuery = _dbRead.consumerdb_SalesInvoiceDetails,
                PaymentTransactionQuery = _dbRead.consumerdb_PaymentTransactions
                    .Select(s => new consumerdb_PaymentTransaction
                    {
                        PaymentMethod = s.PaymentMethod,
                        SalesInvoiceCode = s.SalesInvoiceCode
                    }),
                FlagCondition = new FlagCondition()
            };

            var conditions = _dbRead.consumerdb_TargetAudienceDetails
                .Where(s => s.TargetAudienceID == targetAudienceHeaderId)
                .Select(s => new consumerdb_TargetAudienceDetail
                {
                    ConditionName = s.ConditionName,
                    ValueFrom = s.ValueFrom,
                    ValueTo = s.ValueTo,
                    ValueFromDate = s.ValueFromDate,
                    ValueToDate = s.ValueToDate,
                    ValueFromNumber = s.ValueFromNumber,
                    ValueToNumber = s.ValueToNumber
                }).ToList();

            ApplyConditionsToQueries(context, conditions);

            return context;
        }

        private IQueryable<consumerdb_ConsumerProfile> BuildConsumerProfileQuery(string memberCodeFilter)
        {
            var query = _dbRead.consumerdb_ConsumerProfiles.Where(s => s.Status == "Active");

            if (!string.IsNullOrWhiteSpace(memberCodeFilter))
            {
                query = query.Where(s => s.MemberCode == memberCodeFilter);
            }

            return query.Select(s => new consumerdb_ConsumerProfile
            {
                MemberCode = s.MemberCode,
                RankCode = s.RankCode,
                Name = s.Name,
                NameUnSign = s.NameUnSign,
                RegistrationDate = s.RegistrationDate,
                Birthday = s.Birthday,
                CurrentPoint = s.CurrentPoint,
                Gender = s.Gender,
                Province = s.Province,
                District = s.District,
                Ward = s.Ward,
                Phone = s.Phone,
                Email = s.Email,
                CommunicationLanguage = s.CommunicationLanguage,
                LastPurchaseTime = s.LastPurchaseTime,
                TenantId = s.TenantId,
                MetaData = s.MetaData,
                RegionCode = s.RegionCode,
                ConsumerType = s.ConsumerType
            });
        }

        private void ApplyConditionsToQueries(QueryContext context, List<consumerdb_TargetAudienceDetail> conditions)
        {
            foreach (var condition in conditions)
            {
                context.ConsumerProfileQuery = ApplyMemberCondition(context.ConsumerProfileQuery, condition);
                ApplyPurchaseCondition(context, condition);
                context.SalesInvoiceDetailQuery = ApplyProductHierarchyCondition(context.SalesInvoiceDetailQuery, condition, context.FlagCondition);
            }
        }

        private IQueryable<consumerdb_SalesInvoiceHeader> ApplyConditions(QueryContext context)
        {
            var query = context.SalesInvoiceHeaderQuery;

            if (context.FlagCondition.HasPaymentMethodQuery)
            {
                context.FlagCondition.HasPurechaseCondition = true;
                query = query.Join(context.PaymentTransactionQuery,
                    s => s.SalesInvoiceCode,
                    p => p.SalesInvoiceCode,
                    (s, p) => s);
            }

            if (context.FlagCondition.HasProductHierarchyQuery)
            {
                context.FlagCondition.HasPurechaseCondition = true;
                var detailQuery = context.SalesInvoiceDetailQuery
                    .GroupBy(f => f.SalesInvoiceCode)
                    .Select(s => new consumerdb_SalesInvoiceDetail { SalesInvoiceCode = s.Key });

                query = query.Join(detailQuery,
                    s => s.SalesInvoiceCode,
                    d => d.SalesInvoiceCode,
                    (s, d) => s);
            }

            return ApplyExceptionConditions(context.PurchaseConditionExceptions, query);
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyMemberCondition(
            IQueryable<consumerdb_ConsumerProfile> query, 
            consumerdb_TargetAudienceDetail condition)
        {
            return condition.ConditionName switch
            {
                ConditionNameConsts.CurrentRank => query.Where(s => s.RankCode == condition.ValueFrom),
                ConditionNameConsts.Gender => query.Where(s => s.Gender == condition.ValueFrom),
                ConditionNameConsts.City => query.Where(s => s.Province == condition.ValueFrom),
                ConditionNameConsts.District => query.Where(s => s.District == condition.ValueFrom),
                ConditionNameConsts.Ward => query.Where(s => s.Ward == condition.ValueFrom),
                
                ConditionNameConsts.SalesRegion => query.Where(s => 
                    !string.IsNullOrEmpty(s.MetaData) && 
                    EF.Functions.Like(JsonDbFunctionsExtensions.JsonExtract(s.MetaData, "$." + MetadataKey.GEO), "%" + condition.ValueFrom + "%")),
                
                ConditionNameConsts.Age => ApplyAgeCondition(query, condition),
                ConditionNameConsts.Birthday => ApplyBirthdayCondition(query, condition),
                ConditionNameConsts.MemberCode => ApplyMemberCodeRangeCondition(query, condition),
                ConditionNameConsts.CurrentCoin => ApplyCurrentCoinCondition(query, condition),
                ConditionNameConsts.LastPurchaseDate => ApplyLastPurchaseDateCondition(query, condition),
                ConditionNameConsts.RegisterDate => ApplyRegistrationDateCondition(query, condition),
                ConditionNameConsts.SalesManagerCode or ConditionNameConsts.SalesRepCode => ApplySalesPersonCondition(query, condition),
                ConditionNameConsts.LandCode or ConditionNameConsts.RegionCode => ApplyRegionCondition(query, condition),
                ConditionNameConsts.ConsumerType => ApplyConsumerTypeCondition(query, condition),
                
                _ => query
            };
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyAgeCondition(
            IQueryable<consumerdb_ConsumerProfile> query, 
            consumerdb_TargetAudienceDetail condition)
        {
            var currentYear = DateTime.Now.Year;
            
            if (condition.ValueFromNumber.HasValue)
            {
                var fromDate = long.Parse($"{currentYear - (int)condition.ValueFromNumber}0101");
                query = query.Where(s => s.Birthday.HasValue && fromDate >= s.Birthday);
            }
            
            if (condition.ValueToNumber.HasValue)
            {
                var toDate = long.Parse($"{currentYear - (int)condition.ValueToNumber}1231");
                query = query.Where(s => s.Birthday.HasValue && s.Birthday.Value >= toDate);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyBirthdayCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            if (condition.ValueFromNumber.HasValue)
            {
                query = query.Where(s => s.Birthday.HasValue && condition.ValueFromNumber <= s.Birthday);
            }
            
            if (condition.ValueToNumber.HasValue)
            {
                query = query.Where(s => s.Birthday.HasValue && s.Birthday <= condition.ValueToNumber);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyMemberCodeRangeCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            if (condition.ValueFromNumber.HasValue)
            {
                query = query.Where(s => condition.ValueFromNumber.Value <= Convert.ToDecimal(s.MemberCode));
            }
            
            if (condition.ValueToNumber.HasValue)
            {
                query = query.Where(s => Convert.ToDecimal(s.MemberCode) <= condition.ValueToNumber);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyCurrentCoinCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            if (condition.ValueFromNumber.HasValue)
            {
                query = query.Where(s => s.MetaData != null && s.MetaData != "" && 
                    Convert.ToDecimal(JsonDbFunctionsExtensions.JsonExtract(s.MetaData, "$.Coin")) >= condition.ValueFromNumber.Value);
            }
            
            if (condition.ValueToNumber.HasValue)
            {
                query = query.Where(s => s.MetaData != null && s.MetaData != "" && 
                    Convert.ToDecimal(JsonDbFunctionsExtensions.JsonExtract(s.MetaData, "$.Coin")) <= condition.ValueToNumber.Value);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyLastPurchaseDateCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            if (condition.ValueFromDate.HasValue)
            {
                query = query.Where(s => condition.ValueFromDate <= s.LastPurchaseTime);
            }
            
            if (condition.ValueToDate.HasValue)
            {
                query = query.Where(s => s.LastPurchaseTime <= condition.ValueToDate);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyDateRangeCondition<T>(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition,
            System.Linq.Expressions.Expression<Func<consumerdb_ConsumerProfile, DateTime?>> dateSelector)
        {
            if (condition.ValueFromDate.HasValue)
            {
                query = query.Where(s => condition.ValueFromDate <= EF.Property<DateTime?>(s, ((System.Linq.Expressions.MemberExpression)dateSelector.Body).Member.Name));
            }
            
            if (condition.ValueToDate.HasValue)
            {
                query = query.Where(s => EF.Property<DateTime?>(s, ((System.Linq.Expressions.MemberExpression)dateSelector.Body).Member.Name) <= condition.ValueToDate);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyRegistrationDateCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            if (condition.ValueFromNumber.HasValue)
            {
                query = query.Where(s => s.RegistrationDate.HasValue && condition.ValueFromNumber <= s.RegistrationDate);
            }
            
            if (condition.ValueToNumber.HasValue)
            {
                query = query.Where(s => s.RegistrationDate.HasValue && s.RegistrationDate <= condition.ValueToNumber);
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplySalesPersonCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            if (int.TryParse(condition.ValueFrom, out int salesPersonId))
            {
                var memberCodes = _dbRead.socialretailer_Salesmen
                    .Where(x => !x.IsDeleted && x.ManagerId == salesPersonId)
                    .Select(s => s.MemberCode)
                    .ToList();

                query = query.Where(s => memberCodes.Contains(s.MemberCode));
            }
            
            return query;
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyRegionCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            var regionMasterDetails = _dbRead.consumerdb_MasterDetails
                .Where(x => x.Level == 5 && x.NodePath.Contains(condition.ValueFrom));
            
            return query.Where(s => s.RegionCode != null && regionMasterDetails.Any(x => x.DetailCode.Contains(s.RegionCode)));
        }

        private IQueryable<consumerdb_ConsumerProfile> ApplyConsumerTypeCondition(
            IQueryable<consumerdb_ConsumerProfile> query,
            consumerdb_TargetAudienceDetail condition)
        {
            var consumerTypes = condition.ValueFrom.Split(',', StringSplitOptions.RemoveEmptyEntries);
            return query.Where(s => consumerTypes.Contains(s.ConsumerType));
        }

        private void ApplyPurchaseCondition(QueryContext context, consumerdb_TargetAudienceDetail condition)
        {
            switch (condition.ConditionName)
            {
                case ConditionNameConsts.PurchasePeriod:
                    if (condition.ValueFromDate.HasValue)
                        context.SalesInvoiceHeaderQuery = context.SalesInvoiceHeaderQuery.Where(s => condition.ValueFromDate <= s.PostingDate);
                    if (condition.ValueToDate.HasValue)
                        context.SalesInvoiceHeaderQuery = context.SalesInvoiceHeaderQuery.Where(s => s.PostingDate <= condition.ValueToDate);
                    context.FlagCondition.HasPurechaseCondition = true;
                    break;

                case ConditionNameConsts.PurchaseAmountPerReceipt:
                    if (condition.ValueFromNumber.HasValue)
                        context.SalesInvoiceHeaderQuery = context.SalesInvoiceHeaderQuery.Where(s => condition.ValueFromNumber <= s.TotalAmount);
                    if (condition.ValueToNumber.HasValue)
                        context.SalesInvoiceHeaderQuery = context.SalesInvoiceHeaderQuery.Where(s => s.TotalAmount <= condition.ValueToNumber);
                    context.FlagCondition.HasPurechaseCondition = true;
                    break;

                case ConditionNameConsts.TotalAmount:
                    context.PurchaseConditionExceptions.Add(condition);
                    context.FlagCondition.HasPurechaseCondition = true;
                    break;

                case ConditionNameConsts.PaymentMethod:
                    var paymentMethodCondition = $",{condition.ValueFrom},";
                    context.PaymentTransactionQuery = context.PaymentTransactionQuery
                        .Where(s => paymentMethodCondition.Contains($",{s.PaymentMethod},"))
                        .GroupBy(s => s.SalesInvoiceCode)
                        .Select(s => new consumerdb_PaymentTransaction { SalesInvoiceCode = s.Key });
                    context.FlagCondition.HasPaymentMethodQuery = true;
                    break;
            }
        }

        private IQueryable<consumerdb_SalesInvoiceDetail> ApplyProductHierarchyCondition(
            IQueryable<consumerdb_SalesInvoiceDetail> query,
            consumerdb_TargetAudienceDetail condition,
            FlagCondition flagCondition)
        {
            var result = condition.ConditionName switch
            {
                ConditionNameConsts.Division => query.Where(s => $",{condition.ValueFrom},".Contains($",{s.DivCode},")),
                ConditionNameConsts.Department => query.Where(s => $",{condition.ValueFrom},".Contains($",{s.DeptCode},")),
                ConditionNameConsts.Class => query.Where(s => $",{condition.ValueFrom},".Contains($",{s.CategoryCode},")),
                ConditionNameConsts.Brand => query.Where(s => $",{condition.ValueFrom},".Contains($",{s.BrandCode},")),
                _ => query
            };

            if (result != query)
            {
                flagCondition.HasProductHierarchyQuery = true;
            }

            return result;
        }

        private IQueryable<consumerdb_SalesInvoiceHeader> ApplyExceptionConditions(
            List<consumerdb_TargetAudienceDetail> exceptions,
            IQueryable<consumerdb_SalesInvoiceHeader> query)
        {
            if (exceptions.Count == 0) return query;

            query = query.GroupBy(s => s.MemberCode)
                .Select(s => new consumerdb_SalesInvoiceHeader
                {
                    MemberCode = s.Key,
                    TotalAmount = s.Sum(d => d.TotalAmount)
                });

            foreach (var condition in exceptions.Where(c => c.ConditionName == ConditionNameConsts.TotalAmount))
            {
                if (condition.ValueFromNumber.HasValue)
                    query = query.Where(s => s.TotalAmount >= condition.ValueFromNumber);
                if (condition.ValueToNumber.HasValue)
                    query = query.Where(s => s.TotalAmount <= condition.ValueToNumber);
            }

            return query;
        }

        private IQueryable<ConsumerProfileBusinessDto> BuildMemberQuery(
            IQueryable<consumerdb_ConsumerProfile> consumerQuery,
            IQueryable<consumerdb_SalesInvoiceHeader> salesQuery,
            FlagCondition flagCondition)
        {
            if (flagCondition.HasPurechaseCondition)
            {
                return consumerQuery.Join(salesQuery,
                    cp => cp.MemberCode,
                    si => si.MemberCode,
                    (cp, si) => new ConsumerProfileBusinessDto
                    {
                        ConsumerProfile = cp,
                        TotalAmount = si.TotalAmount
                    });
            }

            return consumerQuery.Select(s => new ConsumerProfileBusinessDto
            {
                ConsumerProfile = s,
                TotalAmount = 0
            });
        }

        private async Task<IQueryable<ConsumerProfileBusinessDto>> ApplyTopSorting(
            IQueryable<ConsumerProfileBusinessDto> query,
            int targetAudienceHeaderId)
        {
            var header = await _dbRead.consumerdb_TargetAudienceHeaders.FindAsync(targetAudienceHeaderId);
            if (header?.QuantityTOPGroup == null) return query;

            var topCount = (int)header.QuantityTOPGroup.Value;

            return header.ConditionTOPSorting switch
            {
                ConditionTOPSortingConsts.TotalPurchaseAmount => 
                    query.OrderByDescending(s => s.TotalAmount).Take(topCount),
                
                ConditionTOPSortingConsts.CurrentPoint => 
                    query.OrderByDescending(s => s.ConsumerProfile.CurrentPoint).Take(topCount),
                
                ConditionTOPSortingConsts.CurrentCoin => 
                    query.OrderByDescending(s => string.IsNullOrEmpty(s.ConsumerProfile.MetaData) 
                        ? 0 
                        : Convert.ToDecimal(JsonDbFunctionsExtensions.JsonExtract(s.ConsumerProfile.MetaData, "$.Coin")))
                    .Take(topCount),
                
                _ => query
            };
        }

        private List<consumerdb_TargetAudienceUser> MapToTargetAudienceUsers(
            IQueryable<ConsumerProfileBusinessDto> query,
            int targetAudienceHeaderId)
        {
            return query.AsEnumerable().Select(r => new consumerdb_TargetAudienceUser
            {
                Name = r.ConsumerProfile.Name,
                NameUnSign = r.ConsumerProfile.NameUnSign,
                Phone = r.ConsumerProfile.Phone,
                Email = r.ConsumerProfile.Email,
                MemberCode = r.ConsumerProfile.MemberCode,
                CommunicationLanguage = r.ConsumerProfile.CommunicationLanguage,
                TenantId = r.ConsumerProfile.TenantId,
                TargetAudienceID = targetAudienceHeaderId
            }).ToList();
        }
    }

    internal class QueryContext
    {
        public IQueryable<consumerdb_ConsumerProfile> ConsumerProfileQuery { get; set; }
        public IQueryable<consumerdb_SalesInvoiceHeader> SalesInvoiceHeaderQuery { get; set; }
        public IQueryable<consumerdb_SalesInvoiceDetail> SalesInvoiceDetailQuery { get; set; }
        public IQueryable<consumerdb_PaymentTransaction> PaymentTransactionQuery { get; set; }
        public FlagCondition FlagCondition { get; set; }
        public List<consumerdb_TargetAudienceDetail> PurchaseConditionExceptions { get; set; } = new();
    }

    internal class ConsumerProfileBusinessDto
    {
        public consumerdb_ConsumerProfile ConsumerProfile { get; set; }
        public decimal? TotalAmount { get; set; }
    }

    internal class FlagCondition
    {
        public bool HasProductHierarchyQuery { get; set; }
        public bool HasPurechaseCondition { get; set; }
        public bool HasPaymentMethodQuery { get; set; }
    }
}
