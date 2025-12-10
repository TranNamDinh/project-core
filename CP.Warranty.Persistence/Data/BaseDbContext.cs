using Microsoft.EntityFrameworkCore;

namespace CP.Warranty.Persistence.Data;

public partial class BaseDbContext : DbContext
{
    public BaseDbContext()
    {
    }

    public BaseDbContext(DbContextOptions<BaseDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppBinaryObject> AppBinaryObjects { get; set; }

    public virtual DbSet<AppChatMessage> AppChatMessages { get; set; }

    public virtual DbSet<AppFileStorage> AppFileStorages { get; set; }

    public virtual DbSet<AppFriendship> AppFriendships { get; set; }

    public virtual DbSet<AppInvoice> AppInvoices { get; set; }

    public virtual DbSet<AppSubscriptionPayment> AppSubscriptionPayments { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<BackgroundJob> BackgroundJobs { get; set; }

    public virtual DbSet<CodeGenerator_GeneratorDetail> CodeGenerator_GeneratorDetails { get; set; }

    public virtual DbSet<CodeGenerator_GeneratorHeader> CodeGenerator_GeneratorHeaders { get; set; }

    public virtual DbSet<Customer_> Customer_s { get; set; }

    public virtual DbSet<Edition> Editions { get; set; }

    public virtual DbSet<EmailLog> EmailLogs { get; set; }

    public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }

    public virtual DbSet<EntityChange> EntityChanges { get; set; }

    public virtual DbSet<EntityChangeSet> EntityChangeSets { get; set; }

    public virtual DbSet<EntityPropertyChange> EntityPropertyChanges { get; set; }

    public virtual DbSet<ExtendActiveSerial> ExtendActiveSerials { get; set; }

    public virtual DbSet<Feature> Features { get; set; }

    public virtual DbSet<GlobalConfig> GlobalConfigs { get; set; }

    public virtual DbSet<L2_Tracer> L2_Tracers { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LanguageText> LanguageTexts { get; set; }

    public virtual DbSet<Log_MT> Log_MTs { get; set; }

    public virtual DbSet<MemberWarehouseValidateLog> MemberWarehouseValidateLogs { get; set; }

    public virtual DbSet<MigrationSerial> MigrationSerials { get; set; }

    public virtual DbSet<NV_> NV_s { get; set; }

    public virtual DbSet<NewCustomer2_> NewCustomer2_s { get; set; }

    public virtual DbSet<Newcusomer_> Newcusomer_s { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationSubscription> NotificationSubscriptions { get; set; }

    public virtual DbSet<OneTimePassword> OneTimePasswords { get; set; }

    public virtual DbSet<OrganizationUnit> OrganizationUnits { get; set; }

    public virtual DbSet<Outlet> Outlets { get; set; }

    public virtual DbSet<OutletDepartment> OutletDepartments { get; set; }

    public virtual DbSet<PaymentHistoryLog> PaymentHistoryLogs { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PersistedGrant> PersistedGrants { get; set; }

    public virtual DbSet<PosmResult> PosmResults { get; set; }

    public virtual DbSet<PublishEventLog> PublishEventLogs { get; set; }

    public virtual DbSet<QuartzHistory> QuartzHistories { get; set; }

    public virtual DbSet<QuartzJob> QuartzJobs { get; set; }

    public virtual DbSet<RW_ActionLog> RW_ActionLogs { get; set; }

    public virtual DbSet<RW_ComboDepartment> RW_ComboDepartments { get; set; }

    public virtual DbSet<RW_ComboDetail> RW_ComboDetails { get; set; }

    public virtual DbSet<RW_ComboHeader> RW_ComboHeaders { get; set; }

    public virtual DbSet<RW_ComboProduct> RW_ComboProducts { get; set; }

    public virtual DbSet<RW_FormulaDetail> RW_FormulaDetails { get; set; }

    public virtual DbSet<RW_FormulaHeader> RW_FormulaHeaders { get; set; }

    public virtual DbSet<RW_WarrantyAdjustmentFileStatus> RW_WarrantyAdjustmentFileStatuses { get; set; }

    public virtual DbSet<RW_WarrantyAdjustmentLog> RW_WarrantyAdjustmentLogs { get; set; }

    public virtual DbSet<RW_WarrantySerial> RW_WarrantySerials { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleClaim> RoleClaims { get; set; }

    public virtual DbSet<SPParasLog> SPParasLogs { get; set; }

    public virtual DbSet<ScanSerialRequestTransaction> ScanSerialRequestTransactions { get; set; }

    public virtual DbSet<SellIn1221> SellIn1221s { get; set; }

    public virtual DbSet<Sellout1221> Sellout1221s { get; set; }

    public virtual DbSet<Sellout3112> Sellout3112s { get; set; }

    public virtual DbSet<SelltoDistributor> SelltoDistributors { get; set; }

    public virtual DbSet<Serial> Serials { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<TaskAnswer> TaskAnswers { get; set; }

    public virtual DbSet<TaskInfo> TaskInfos { get; set; }

    public virtual DbSet<TaskQuestion> TaskQuestions { get; set; }

    public virtual DbSet<TaskResult> TaskResults { get; set; }

    public virtual DbSet<TaskResultDetail> TaskResultDetails { get; set; }

    public virtual DbSet<TaskTargetaudience> TaskTargetaudiences { get; set; }

    public virtual DbSet<TaskTargetaudienceDetail> TaskTargetaudienceDetails { get; set; }

    public virtual DbSet<Tenant> Tenants { get; set; }

    public virtual DbSet<TenantNotification> TenantNotifications { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    public virtual DbSet<UserClaim> UserClaims { get; set; }

    public virtual DbSet<UserLogin> UserLogins { get; set; }

    public virtual DbSet<UserLoginAttempt> UserLoginAttempts { get; set; }

    public virtual DbSet<UserNotification> UserNotifications { get; set; }

    public virtual DbSet<UserOrganizationUnit> UserOrganizationUnits { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserToken> UserTokens { get; set; }

    public virtual DbSet<Users_000290> Users_000290s { get; set; }

    public virtual DbSet<Users_arch> Users_arches { get; set; }

    public virtual DbSet<Ward> Wards { get; set; }

    public virtual DbSet<WebHookNotificationInfo> WebHookNotificationInfos { get; set; }

    public virtual DbSet<WebHookSubscriptionInfo> WebHookSubscriptionInfos { get; set; }

    public virtual DbSet<_seria1111__> _seria1111__s { get; set; }

    public virtual DbSet<campaignmanagement_CampaignCondition> campaignmanagement_CampaignConditions { get; set; }

    public virtual DbSet<campaignmanagement_CampaignInfo> campaignmanagement_CampaignInfos { get; set; }

    public virtual DbSet<campaignmanagement_CampaignWorkshiftInfo> campaignmanagement_CampaignWorkshiftInfos { get; set; }

    public virtual DbSet<cms_Album> cms_Albums { get; set; }

    public virtual DbSet<cms_Article> cms_Articles { get; set; }

    public virtual DbSet<cms_ArticleTargetAudience> cms_ArticleTargetAudiences { get; set; }

    public virtual DbSet<cms_ArticleTargetAudienceDetail> cms_ArticleTargetAudienceDetails { get; set; }

    public virtual DbSet<cms_ArticleTranslation> cms_ArticleTranslations { get; set; }

    public virtual DbSet<cms_ArticleUser> cms_ArticleUsers { get; set; }

    public virtual DbSet<cms_Category> cms_Categories { get; set; }

    public virtual DbSet<cms_CategoryDetail> cms_CategoryDetails { get; set; }

    public virtual DbSet<cms_FAQ> cms_FAQs { get; set; }

    public virtual DbSet<cms_FAQTranslation> cms_FAQTranslations { get; set; }

    public virtual DbSet<cms_ImageLink> cms_ImageLinks { get; set; }

    public virtual DbSet<cms_Video> cms_Videos { get; set; }

    public virtual DbSet<communication_Communication> communication_Communications { get; set; }

    public virtual DbSet<communication_CommunicationTargetAudience> communication_CommunicationTargetAudiences { get; set; }

    public virtual DbSet<communication_CommunicationTransaction> communication_CommunicationTransactions { get; set; }

    public virtual DbSet<communication_CommunicationUser> communication_CommunicationUsers { get; set; }

    public virtual DbSet<consumerdb_AppBehaviorLog> consumerdb_AppBehaviorLogs { get; set; }

    public virtual DbSet<consumerdb_CompanyInfo> consumerdb_CompanyInfos { get; set; }

    public virtual DbSet<consumerdb_ConsumerActivity> consumerdb_ConsumerActivities { get; set; }

    public virtual DbSet<consumerdb_ConsumerLogin> consumerdb_ConsumerLogins { get; set; }

    public virtual DbSet<consumerdb_ConsumerProfile> consumerdb_ConsumerProfiles { get; set; }

    public virtual DbSet<consumerdb_ConsumerProfile_arch> consumerdb_ConsumerProfile_arches { get; set; }

    public virtual DbSet<consumerdb_DeleteProfileRequest> consumerdb_DeleteProfileRequests { get; set; }

    public virtual DbSet<consumerdb_MasterDetail> consumerdb_MasterDetails { get; set; }

    public virtual DbSet<consumerdb_MasterDetail_20230622> consumerdb_MasterDetail_20230622s { get; set; }

    public virtual DbSet<consumerdb_MasterHeader> consumerdb_MasterHeaders { get; set; }

    public virtual DbSet<consumerdb_PaymentTransaction> consumerdb_PaymentTransactions { get; set; }

    public virtual DbSet<consumerdb_Product> consumerdb_Products { get; set; }

    public virtual DbSet<consumerdb_QATicket> consumerdb_QATickets { get; set; }

    public virtual DbSet<consumerdb_RatingTicket> consumerdb_RatingTickets { get; set; }

    public virtual DbSet<consumerdb_RelatedProduct> consumerdb_RelatedProducts { get; set; }

    public virtual DbSet<consumerdb_SalesInvoiceDetail> consumerdb_SalesInvoiceDetails { get; set; }

    public virtual DbSet<consumerdb_SalesInvoiceHeader> consumerdb_SalesInvoiceHeaders { get; set; }

    public virtual DbSet<consumerdb_SurveySetting> consumerdb_SurveySettings { get; set; }

    public virtual DbSet<consumerdb_SurveyTicketDetail> consumerdb_SurveyTicketDetails { get; set; }

    public virtual DbSet<consumerdb_SurveyTicketHeader> consumerdb_SurveyTicketHeaders { get; set; }

    public virtual DbSet<consumerdb_TargetAudienceDetail> consumerdb_TargetAudienceDetails { get; set; }

    public virtual DbSet<consumerdb_TargetAudienceHeader> consumerdb_TargetAudienceHeaders { get; set; }

    public virtual DbSet<consumerdb_TargetAudienceUser> consumerdb_TargetAudienceUsers { get; set; }

    public virtual DbSet<consumerdb_UserLogin> consumerdb_UserLogins { get; set; }

    public virtual DbSet<gamification_ClaimMission> gamification_ClaimMissions { get; set; }

    public virtual DbSet<gamification_EgiftGame> gamification_EgiftGames { get; set; }

    public virtual DbSet<gamification_GameInfo> gamification_GameInfos { get; set; }

    public virtual DbSet<gamification_GamePlayHistory> gamification_GamePlayHistories { get; set; }

    public virtual DbSet<gamification_GameReward> gamification_GameRewards { get; set; }

    public virtual DbSet<gamification_GameTargetAudience> gamification_GameTargetAudiences { get; set; }

    public virtual DbSet<gamification_GameTargetAudienceDetail> gamification_GameTargetAudienceDetails { get; set; }

    public virtual DbSet<gamification_JoinQuest> gamification_JoinQuests { get; set; }

    public virtual DbSet<gamification_Mission> gamification_Missions { get; set; }

    public virtual DbSet<gamification_PlayerTicket> gamification_PlayerTickets { get; set; }

    public virtual DbSet<gamification_Quest> gamification_Quests { get; set; }

    public virtual DbSet<gamification_QuestGroup> gamification_QuestGroups { get; set; }

    public virtual DbSet<gamification_QuestGroupDetail> gamification_QuestGroupDetails { get; set; }

    public virtual DbSet<gamification_TransferTransaction> gamification_TransferTransactions { get; set; }

    public virtual DbSet<gift_GiftCampaign> gift_GiftCampaigns { get; set; }

    public virtual DbSet<gift_GiftCampaignTargetAudience> gift_GiftCampaignTargetAudiences { get; set; }

    public virtual DbSet<gift_GiftCampaignTargetAudienceDetail> gift_GiftCampaignTargetAudienceDetails { get; set; }

    public virtual DbSet<gift_GiftMaster> gift_GiftMasters { get; set; }

    public virtual DbSet<gift_GiftTransaction> gift_GiftTransactions { get; set; }

    public virtual DbSet<gift_UnavailableGift> gift_UnavailableGifts { get; set; }

    public virtual DbSet<log_sp_GetFileExcelSummaryProduct_Export> log_sp_GetFileExcelSummaryProduct_Exports { get; set; }

    public virtual DbSet<notification_AppPushTransaction> notification_AppPushTransactions { get; set; }

    public virtual DbSet<notification_Channel> notification_Channels { get; set; }

    public virtual DbSet<notification_ChannelConfig> notification_ChannelConfigs { get; set; }

    public virtual DbSet<notification_Log> notification_Logs { get; set; }

    public virtual DbSet<notification_NotificationUser> notification_NotificationUsers { get; set; }

    public virtual DbSet<notification_Template> notification_Templates { get; set; }

    public virtual DbSet<point_Action> point_Actions { get; set; }

    public virtual DbSet<point_ActionRuleSetting> point_ActionRuleSettings { get; set; }

    public virtual DbSet<point_ActionTransaction> point_ActionTransactions { get; set; }

    public virtual DbSet<point_ActiveMemberByMonth> point_ActiveMemberByMonths { get; set; }

    public virtual DbSet<point_ActiveMemberYearToDate> point_ActiveMemberYearToDates { get; set; }

    public virtual DbSet<point_AdjustmentFileStatus> point_AdjustmentFileStatuses { get; set; }

    public virtual DbSet<point_BaseSetting> point_BaseSettings { get; set; }

    public virtual DbSet<point_ButtonInteractionOverview> point_ButtonInteractionOverviews { get; set; }

    public virtual DbSet<point_Campaign> point_Campaigns { get; set; }

    public virtual DbSet<point_CampaignOverview> point_CampaignOverviews { get; set; }

    public virtual DbSet<point_CampaignPerformanceOverview> point_CampaignPerformanceOverviews { get; set; }

    public virtual DbSet<point_ChannelType> point_ChannelTypes { get; set; }

    public virtual DbSet<point_Class> point_Classes { get; set; }

    public virtual DbSet<point_CoinBaseline> point_CoinBaselines { get; set; }

    public virtual DbSet<point_CoinExpirationSetting> point_CoinExpirationSettings { get; set; }

    public virtual DbSet<point_CoinOverview> point_CoinOverviews { get; set; }

    public virtual DbSet<point_CoinUsageHistory> point_CoinUsageHistories { get; set; }

    public virtual DbSet<point_Cost> point_Costs { get; set; }

    public virtual DbSet<point_CusLevelGEO> point_CusLevelGEOs { get; set; }

    public virtual DbSet<point_Deparment> point_Deparments { get; set; }

    public virtual DbSet<point_Distributor> point_Distributors { get; set; }

    public virtual DbSet<point_EGift> point_EGifts { get; set; }

    public virtual DbSet<point_EventSetting> point_EventSettings { get; set; }

    public virtual DbSet<point_EventSettingAmount> point_EventSettingAmounts { get; set; }

    public virtual DbSet<point_EventSubscriptionDetail> point_EventSubscriptionDetails { get; set; }

    public virtual DbSet<point_EventSubscriptionHeader> point_EventSubscriptionHeaders { get; set; }

    public virtual DbSet<point_FormulaSetting> point_FormulaSettings { get; set; }

    public virtual DbSet<point_Gift> point_Gifts { get; set; }

    public virtual DbSet<point_GiftCategory> point_GiftCategories { get; set; }

    public virtual DbSet<point_GiftGroup> point_GiftGroups { get; set; }

    public virtual DbSet<point_GiftGroupDetail> point_GiftGroupDetails { get; set; }

    public virtual DbSet<point_GiftRedeemLog> point_GiftRedeemLogs { get; set; }

    public virtual DbSet<point_GiftRedeemTransaction> point_GiftRedeemTransactions { get; set; }

    public virtual DbSet<point_GiftTargetAudience> point_GiftTargetAudiences { get; set; }

    public virtual DbSet<point_GiftTargetAudienceDetail> point_GiftTargetAudienceDetails { get; set; }

    public virtual DbSet<point_ImageLink> point_ImageLinks { get; set; }

    public virtual DbSet<point_InteractiveTimeRange> point_InteractiveTimeRanges { get; set; }

    public virtual DbSet<point_Member> point_Members { get; set; }

    public virtual DbSet<point_MemberActivityRule> point_MemberActivityRules { get; set; }

    public virtual DbSet<point_MemberLoyaltyInfo> point_MemberLoyaltyInfos { get; set; }

    public virtual DbSet<point_MemberRankOverview> point_MemberRankOverviews { get; set; }

    public virtual DbSet<point_MemberType> point_MemberTypes { get; set; }

    public virtual DbSet<point_Member_arch> point_Member_arches { get; set; }

    public virtual DbSet<point_NonPurchaseSetting> point_NonPurchaseSettings { get; set; }

    public virtual DbSet<point_NumberRoundingSetting> point_NumberRoundingSettings { get; set; }

    public virtual DbSet<point_OrderMappingSM> point_OrderMappingSMs { get; set; }

    public virtual DbSet<point_PeriodHistory> point_PeriodHistories { get; set; }

    public virtual DbSet<point_Product> point_Products { get; set; }

    public virtual DbSet<point_ProductCategorySetting> point_ProductCategorySettings { get; set; }

    public virtual DbSet<point_ProductCategorySettingDetail> point_ProductCategorySettingDetails { get; set; }

    public virtual DbSet<point_ProductSetting> point_ProductSettings { get; set; }

    public virtual DbSet<point_ProductSettingDetail> point_ProductSettingDetails { get; set; }

    public virtual DbSet<point_ProductSettingDetailByRank> point_ProductSettingDetailByRanks { get; set; }

    public virtual DbSet<point_ProductUOMMapping> point_ProductUOMMappings { get; set; }

    public virtual DbSet<point_Rank> point_Ranks { get; set; }

    public virtual DbSet<point_RankCalculationSetting> point_RankCalculationSettings { get; set; }

    public virtual DbSet<point_RankHistory> point_RankHistories { get; set; }

    public virtual DbSet<point_RankSetting> point_RankSettings { get; set; }

    public virtual DbSet<point_RankTarget> point_RankTargets { get; set; }

    public virtual DbSet<point_RankType> point_RankTypes { get; set; }

    public virtual DbSet<point_Reason> point_Reasons { get; set; }

    public virtual DbSet<point_RedemptionOverview> point_RedemptionOverviews { get; set; }

    public virtual DbSet<point_ReferralSetting> point_ReferralSettings { get; set; }

    public virtual DbSet<point_ReferralTransaction> point_ReferralTransactions { get; set; }

    public virtual DbSet<point_Region> point_Regions { get; set; }

    public virtual DbSet<point_Region_20230224> point_Region_20230224s { get; set; }

    public virtual DbSet<point_ReportSetting> point_ReportSettings { get; set; }

    public virtual DbSet<point_Revenue> point_Revenues { get; set; }

    public virtual DbSet<point_SalesRegion> point_SalesRegions { get; set; }

    public virtual DbSet<point_SenioritySetting> point_SenioritySettings { get; set; }

    public virtual DbSet<point_SenioritySettingHistory> point_SenioritySettingHistories { get; set; }

    public virtual DbSet<point_SenioritySettingMilestone> point_SenioritySettingMilestones { get; set; }

    public virtual DbSet<point_SpecialSettingHistory> point_SpecialSettingHistories { get; set; }

    public virtual DbSet<point_SuspendTransaction> point_SuspendTransactions { get; set; }

    public virtual DbSet<point_Tag> point_Tags { get; set; }

    public virtual DbSet<point_TargetAudience> point_TargetAudiences { get; set; }

    public virtual DbSet<point_TargetAudienceDetail> point_TargetAudienceDetails { get; set; }

    public virtual DbSet<point_TempCoinBaseline> point_TempCoinBaselines { get; set; }

    public virtual DbSet<point_TempInvoiceTransaction> point_TempInvoiceTransactions { get; set; }

    public virtual DbSet<point_TempMappingGEO> point_TempMappingGEOs { get; set; }

    public virtual DbSet<point_Transaction> point_Transactions { get; set; }

    public virtual DbSet<point_TransactionCoinBaseLine> point_TransactionCoinBaseLines { get; set; }

    public virtual DbSet<point_TransactionDetail> point_TransactionDetails { get; set; }

    public virtual DbSet<point_TransactionPointBaseLine> point_TransactionPointBaseLines { get; set; }

    public virtual DbSet<point_VendorSetting> point_VendorSettings { get; set; }

    public virtual DbSet<promo_Campaign> promo_Campaigns { get; set; }

    public virtual DbSet<promo_CampaignMemberPoint> promo_CampaignMemberPoints { get; set; }

    public virtual DbSet<promo_CampaignReward> promo_CampaignRewards { get; set; }

    public virtual DbSet<promo_RewardItem> promo_RewardItems { get; set; }

    public virtual DbSet<promo_RewardRedemptionItem> promo_RewardRedemptionItems { get; set; }

    public virtual DbSet<promo_RewardRedemptionRequest> promo_RewardRedemptionRequests { get; set; }

    public virtual DbSet<promo_RewardUsedTransaction> promo_RewardUsedTransactions { get; set; }

    public virtual DbSet<rewards_GameInfor> rewards_GameInfors { get; set; }

    public virtual DbSet<rewards_GeneratedVoucher> rewards_GeneratedVouchers { get; set; }

    public virtual DbSet<rewards_PublisherMaster> rewards_PublisherMasters { get; set; }

    public virtual DbSet<rewards_ReferralTransaction> rewards_ReferralTransactions { get; set; }

    public virtual DbSet<rewards_RewardTargetAudience> rewards_RewardTargetAudiences { get; set; }

    public virtual DbSet<rewards_SalesInvoiceBaseline> rewards_SalesInvoiceBaselines { get; set; }

    public virtual DbSet<rewards_TerminalMaster> rewards_TerminalMasters { get; set; }

    public virtual DbSet<rewards_UnavailableVoucher> rewards_UnavailableVouchers { get; set; }

    public virtual DbSet<rewards_UserSessionTracking> rewards_UserSessionTrackings { get; set; }

    public virtual DbSet<rewards_VoucherBudget> rewards_VoucherBudgets { get; set; }

    public virtual DbSet<rewards_VoucherGroup> rewards_VoucherGroups { get; set; }

    public virtual DbSet<rewards_VoucherPattern> rewards_VoucherPatterns { get; set; }

    public virtual DbSet<rewards_VoucherTransaction> rewards_VoucherTransactions { get; set; }

    public virtual DbSet<rewards_VoucherTransactionLog> rewards_VoucherTransactionLogs { get; set; }

    public virtual DbSet<rewards_VoucherUser> rewards_VoucherUsers { get; set; }

    public virtual DbSet<sellinfull> sellinfulls { get; set; }

    public virtual DbSet<selloutfull> selloutfulls { get; set; }

    public virtual DbSet<socialretailer_ActivationCode> socialretailer_ActivationCodes { get; set; }

    public virtual DbSet<socialretailer_ActivationCode_20230530> socialretailer_ActivationCode_20230530s { get; set; }

    public virtual DbSet<socialretailer_ActivationCode_delete_25042023> socialretailer_ActivationCode_delete_25042023s { get; set; }

    public virtual DbSet<socialretailer_ActivationCode_deleted> socialretailer_ActivationCode_deleteds { get; set; }

    public virtual DbSet<socialretailer_Aging> socialretailer_Agings { get; set; }

    public virtual DbSet<socialretailer_AutoReplySetting> socialretailer_AutoReplySettings { get; set; }

    public virtual DbSet<socialretailer_BeatPlanDetail> socialretailer_BeatPlanDetails { get; set; }

    public virtual DbSet<socialretailer_BeatPlanHeader> socialretailer_BeatPlanHeaders { get; set; }

    public virtual DbSet<socialretailer_BeatPlanResult> socialretailer_BeatPlanResults { get; set; }

    public virtual DbSet<socialretailer_ChallengeFollow> socialretailer_ChallengeFollows { get; set; }

    public virtual DbSet<socialretailer_ChallengeHeader> socialretailer_ChallengeHeaders { get; set; }

    public virtual DbSet<socialretailer_ChallengePhotoDetail> socialretailer_ChallengePhotoDetails { get; set; }

    public virtual DbSet<socialretailer_ChallengeResult> socialretailer_ChallengeResults { get; set; }

    public virtual DbSet<socialretailer_ChallengeResult_bk20221011> socialretailer_ChallengeResult_bk20221011s { get; set; }

    public virtual DbSet<socialretailer_ChallengeTargetAudience> socialretailer_ChallengeTargetAudiences { get; set; }

    public virtual DbSet<socialretailer_ChallengeTargetAudienceDetail> socialretailer_ChallengeTargetAudienceDetails { get; set; }

    public virtual DbSet<socialretailer_ComponentRuler> socialretailer_ComponentRulers { get; set; }

    public virtual DbSet<socialretailer_ConsentReport> socialretailer_ConsentReports { get; set; }

    public virtual DbSet<socialretailer_ConversationStatus> socialretailer_ConversationStatuses { get; set; }

    public virtual DbSet<socialretailer_ExtendActiveSerial> socialretailer_ExtendActiveSerials { get; set; }

    public virtual DbSet<socialretailer_GameSetting> socialretailer_GameSettings { get; set; }

    public virtual DbSet<socialretailer_MemberWareHouse> socialretailer_MemberWareHouses { get; set; }

    public virtual DbSet<socialretailer_Order> socialretailer_Orders { get; set; }

    public virtual DbSet<socialretailer_OrderItem> socialretailer_OrderItems { get; set; }

    public virtual DbSet<socialretailer_OutletCheckHistory> socialretailer_OutletCheckHistories { get; set; }

    public virtual DbSet<socialretailer_OutletInfo> socialretailer_OutletInfos { get; set; }

    public virtual DbSet<socialretailer_OutletInfoDetail> socialretailer_OutletInfoDetails { get; set; }

    public virtual DbSet<socialretailer_OutletInfoUpdateHistory> socialretailer_OutletInfoUpdateHistories { get; set; }

    public virtual DbSet<socialretailer_OutletInfo_arch> socialretailer_OutletInfo_arches { get; set; }

    public virtual DbSet<socialretailer_OutletRevenueBaseline> socialretailer_OutletRevenueBaselines { get; set; }

    public virtual DbSet<socialretailer_OutletUpdateHistory> socialretailer_OutletUpdateHistories { get; set; }

    public virtual DbSet<socialretailer_PayBonu> socialretailer_PayBonus { get; set; }

    public virtual DbSet<socialretailer_Posm> socialretailer_Posms { get; set; }

    public virtual DbSet<socialretailer_Publisher> socialretailer_Publishers { get; set; }

    public virtual DbSet<socialretailer_Request> socialretailer_Requests { get; set; }

    public virtual DbSet<socialretailer_RequestAssign> socialretailer_RequestAssigns { get; set; }

    public virtual DbSet<socialretailer_RequestAssignConfig> socialretailer_RequestAssignConfigs { get; set; }

    public virtual DbSet<socialretailer_RequestComment> socialretailer_RequestComments { get; set; }

    public virtual DbSet<socialretailer_RuleGenerator> socialretailer_RuleGenerators { get; set; }

    public virtual DbSet<socialretailer_SAPProduct> socialretailer_SAPProducts { get; set; }

    public virtual DbSet<socialretailer_SAPSerial> socialretailer_SAPSerials { get; set; }

    public virtual DbSet<socialretailer_SAPSerial_BK> socialretailer_SAPSerial_BKs { get; set; }

    public virtual DbSet<socialretailer_Sale> socialretailer_Sales { get; set; }

    public virtual DbSet<socialretailer_SaleHistory> socialretailer_SaleHistories { get; set; }

    public virtual DbSet<socialretailer_SaleOrder> socialretailer_SaleOrders { get; set; }

    public virtual DbSet<socialretailer_SaleOrderDetail> socialretailer_SaleOrderDetails { get; set; }

    public virtual DbSet<socialretailer_SalesDataBaseline> socialretailer_SalesDataBaselines { get; set; }

    public virtual DbSet<socialretailer_SalesDatum> socialretailer_SalesData { get; set; }

    public virtual DbSet<socialretailer_Salesman> socialretailer_Salesmen { get; set; }

    public virtual DbSet<socialretailer_SerialOutSAP> socialretailer_SerialOutSAPs { get; set; }

    public virtual DbSet<socialretailer_SerialOutSAPHistory> socialretailer_SerialOutSAPHistories { get; set; }

    public virtual DbSet<socialretailer_SerialProducer> socialretailer_SerialProducers { get; set; }

    public virtual DbSet<socialretailer_SerialProducer2> socialretailer_SerialProducer2s { get; set; }

    public virtual DbSet<socialretailer_SerialProducerScanLog> socialretailer_SerialProducerScanLogs { get; set; }

    public virtual DbSet<socialretailer_SerialTypeChangeHistory> socialretailer_SerialTypeChangeHistories { get; set; }

    public virtual DbSet<socialretailer_SocialMessage> socialretailer_SocialMessages { get; set; }

    public virtual DbSet<socialretailer_Survey> socialretailer_Surveys { get; set; }

    public virtual DbSet<socialretailer_SurveyQuestion> socialretailer_SurveyQuestions { get; set; }

    public virtual DbSet<socialretailer_SurveyResult> socialretailer_SurveyResults { get; set; }

    public virtual DbSet<socialretailer_SurveyResultDetail> socialretailer_SurveyResultDetails { get; set; }

    public virtual DbSet<socialretailer_UpdateProfileRequestHistory> socialretailer_UpdateProfileRequestHistories { get; set; }

    public virtual DbSet<socialretailer_UserImporting> socialretailer_UserImportings { get; set; }

    public virtual DbSet<socialretailer_VisitPlanDetail> socialretailer_VisitPlanDetails { get; set; }

    public virtual DbSet<socialshopper_ShopperInfo> socialshopper_ShopperInfos { get; set; }

    public virtual DbSet<socialshopper_SubmittedSO> socialshopper_SubmittedSOs { get; set; }

    public virtual DbSet<socialshopper_UploadedInvoice> socialshopper_UploadedInvoices { get; set; }

    public virtual DbSet<surveys_SurveyAnswer> surveys_SurveyAnswers { get; set; }

    public virtual DbSet<surveys_SurveyInfo> surveys_SurveyInfos { get; set; }

    public virtual DbSet<surveys_SurveyQuestion> surveys_SurveyQuestions { get; set; }

    public virtual DbSet<surveys_SurveyResponse> surveys_SurveyResponses { get; set; }

    public virtual DbSet<surveys_SurveyTargetAudience> surveys_SurveyTargetAudiences { get; set; }

    public virtual DbSet<surveys_SurveyTargetAudienceDetail> surveys_SurveyTargetAudienceDetails { get; set; }

    public virtual DbSet<tbl_Basline_Sales_byCurrentYear> tbl_Basline_Sales_byCurrentYears { get; set; }

    public virtual DbSet<test> tests { get; set; }

    public virtual DbSet<tmp_activecode> tmp_activecodes { get; set; }

    public virtual DbSet<tmpdi022022> tmpdi022022s { get; set; }

    public virtual DbSet<tmpdis02202202> tmpdis02202202s { get; set; }

    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //        => optionsBuilder.UseSqlServer("Server=10.1.2.173; Database=cp-sales; Uid=sa; Password=KhNsCD5vwhhkakF0;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppBinaryObject>(entity =>
        {
            entity.HasIndex(e => e.TenantId, "IX_AppBinaryObjects_TenantId");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<AppChatMessage>(entity =>
        {
            entity.HasIndex(e => new { e.TargetTenantId, e.TargetUserId, e.ReadState }, "IX_AppChatMessages_TargetTenantId_TargetUserId_ReadState");

            entity.HasIndex(e => new { e.TargetTenantId, e.UserId, e.ReadState }, "IX_AppChatMessages_TargetTenantId_UserId_ReadState");

            entity.HasIndex(e => new { e.TenantId, e.TargetUserId, e.ReadState }, "IX_AppChatMessages_TenantId_TargetUserId_ReadState");

            entity.HasIndex(e => new { e.TenantId, e.UserId, e.ReadState }, "IX_AppChatMessages_TenantId_UserId_ReadState");
        });

        modelBuilder.Entity<AppFileStorage>(entity =>
        {
            entity.HasIndex(e => e.FileName, "IX_AppFileStorages_FileName");
        });

        modelBuilder.Entity<AppFriendship>(entity =>
        {
            entity.HasIndex(e => new { e.FriendTenantId, e.FriendUserId }, "IX_AppFriendships_FriendTenantId_FriendUserId");

            entity.HasIndex(e => new { e.FriendTenantId, e.UserId }, "IX_AppFriendships_FriendTenantId_UserId");

            entity.HasIndex(e => new { e.TenantId, e.FriendUserId }, "IX_AppFriendships_TenantId_FriendUserId");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_AppFriendships_TenantId_UserId");

            entity.Property(e => e.FriendUserName).HasMaxLength(256);
        });

        modelBuilder.Entity<AppSubscriptionPayment>(entity =>
        {
            entity.HasIndex(e => e.EditionId, "IX_AppSubscriptionPayments_EditionId");

            entity.HasIndex(e => new { e.PaymentId, e.Gateway }, "IX_AppSubscriptionPayments_PaymentId_Gateway");

            entity.HasIndex(e => new { e.Status, e.CreationTime }, "IX_AppSubscriptionPayments_Status_CreationTime");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Edition).WithMany(p => p.AppSubscriptionPayments).HasForeignKey(d => d.EditionId);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.ExecutionDuration }, "IX_AuditLogs_TenantId_ExecutionDuration");

            entity.HasIndex(e => new { e.TenantId, e.ExecutionTime }, "IX_AuditLogs_TenantId_ExecutionTime");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_AuditLogs_TenantId_UserId");

            entity.Property(e => e.BrowserInfo).HasMaxLength(512);
            entity.Property(e => e.ClientIpAddress).HasMaxLength(64);
            entity.Property(e => e.ClientName).HasMaxLength(128);
            entity.Property(e => e.CustomData).HasMaxLength(2000);
            entity.Property(e => e.Exception).HasMaxLength(2000);
            entity.Property(e => e.MethodName).HasMaxLength(256);
            entity.Property(e => e.Parameters).HasMaxLength(1024);
            entity.Property(e => e.ServiceName).HasMaxLength(256);
        });

        modelBuilder.Entity<BackgroundJob>(entity =>
        {
            entity.HasIndex(e => new { e.IsAbandoned, e.NextTryTime }, "IX_BackgroundJobs_IsAbandoned_NextTryTime");

            entity.Property(e => e.JobType).HasMaxLength(512);
        });

        modelBuilder.Entity<CodeGenerator_GeneratorDetail>(entity =>
        {
            entity.ToTable("CodeGenerator_GeneratorDetail");

            entity.HasIndex(e => e.TenantId, "IX_CodeGenerator_GeneratorDetail_TenantId");

            entity.Property(e => e.GeneratorCode).HasMaxLength(40);
            entity.Property(e => e.GeneratorDetailID).HasMaxLength(100);
            entity.Property(e => e.LastValue).HasMaxLength(255);
            entity.Property(e => e.ParameterValue1).HasMaxLength(80);
            entity.Property(e => e.ParameterValue2).HasMaxLength(80);
            entity.Property(e => e.SyntaxCode).HasMaxLength(40);
        });

        modelBuilder.Entity<CodeGenerator_GeneratorHeader>(entity =>
        {
            entity.ToTable("CodeGenerator_GeneratorHeader");

            entity.HasIndex(e => e.TenantId, "IX_CodeGenerator_GeneratorHeader_TenantId");

            entity.Property(e => e.Delimiter).HasMaxLength(5);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.GeneratorCode).HasMaxLength(40);
            entity.Property(e => e.GeneratorName).HasMaxLength(80);
        });

        modelBuilder.Entity<Customer_>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Customer$");

            entity.Property(e => e.Chi_nhánh_ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Chi nhánh ngân hàng");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.F27).HasMaxLength(255);
            entity.Property(e => e.Ghi_chú)
                .HasMaxLength(255)
                .HasColumnName("Ghi chú");
            entity.Property(e => e.Hệ_Thống)
                .HasMaxLength(255)
                .HasColumnName("Hệ Thống");
            entity.Property(e => e.Họ_và_tên_người_thụ_hưởng)
                .HasMaxLength(255)
                .HasColumnName("Họ và tên người thụ hưởng");
            entity.Property(e => e.Kênh).HasMaxLength(255);
            entity.Property(e => e.Loại).HasMaxLength(255);
            entity.Property(e => e.Loại_hình_kinh_doanh)
                .HasMaxLength(255)
                .HasColumnName("Loại hình kinh doanh");
            entity.Property(e => e.Mã_Membercode)
                .HasMaxLength(255)
                .HasColumnName("Mã Membercode");
            entity.Property(e => e.Mã_Membercode_cha)
                .HasMaxLength(255)
                .HasColumnName("Mã Membercode cha");
            entity.Property(e => e.Mã_cũ)
                .HasMaxLength(255)
                .HasColumnName("Mã cũ");
            entity.Property(e => e.Mã_số_thuế)
                .HasMaxLength(255)
                .HasColumnName("Mã số thuế");
            entity.Property(e => e.Mã_từ_SAP)
                .HasMaxLength(255)
                .HasColumnName("Mã từ SAP");
            entity.Property(e => e.Ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Ngân hàng");
            entity.Property(e => e.Phường__Xã)
                .HasMaxLength(255)
                .HasColumnName("Phường/ Xã");
            entity.Property(e => e.Quận__Huyện)
                .HasMaxLength(255)
                .HasColumnName("Quận/ Huyện");
            entity.Property(e => e.Số_nhà__tên_đường__xóm__ấp_)
                .HasMaxLength(255)
                .HasColumnName("Số nhà, tên đường, xóm, ấp…");
            entity.Property(e => e.Số_tài_khoản_ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Số tài khoản ngân hàng");
            entity.Property(e => e.Số_điện_thoại)
                .HasMaxLength(255)
                .HasColumnName("Số điện thoại");
            entity.Property(e => e.Trạng_thái_hoạt_động)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái hoạt động");
            entity.Property(e => e.Tên_chủ_cửa_hàng)
                .HasMaxLength(255)
                .HasColumnName("Tên chủ cửa hàng");
            entity.Property(e => e.Tên_cửa_hàng)
                .HasMaxLength(255)
                .HasColumnName("Tên cửa hàng");
            entity.Property(e => e.Tỉnh__Thành)
                .HasMaxLength(255)
                .HasColumnName("Tỉnh/ Thành");
            entity.Property(e => e.Vùng).HasMaxLength(255);
        });

        modelBuilder.Entity<Edition>(entity =>
        {
            entity.Property(e => e.AnnualPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.MonthlyPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(32);
        });

        modelBuilder.Entity<EmailLog>(entity =>
        {
            entity.ToTable("EmailLog");

            entity.Property(e => e.EmailCC).HasMaxLength(500);
            entity.Property(e => e.EmailFrom).HasMaxLength(250);
            entity.Property(e => e.EmailTo).HasMaxLength(250);
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.ObjectId).HasMaxLength(50);
            entity.Property(e => e.ObjectType).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(500);
        });

        modelBuilder.Entity<EmailTemplate>(entity =>
        {
            entity.HasIndex(e => e.CommunicationID, "IX_EmailTemplates_CommunicationID");

            entity.HasIndex(e => e.TenantId, "IX_EmailTemplates_TenantId");

            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.Communication).WithMany(p => p.EmailTemplates).HasForeignKey(d => d.CommunicationID);
        });

        modelBuilder.Entity<EntityChange>(entity =>
        {
            entity.HasIndex(e => e.EntityChangeSetId, "IX_EntityChanges_EntityChangeSetId");

            entity.HasIndex(e => new { e.EntityTypeFullName, e.EntityId }, "IX_EntityChanges_EntityTypeFullName_EntityId");

            entity.Property(e => e.EntityId).HasMaxLength(48);
            entity.Property(e => e.EntityTypeFullName).HasMaxLength(192);

            entity.HasOne(d => d.EntityChangeSet).WithMany(p => p.EntityChanges).HasForeignKey(d => d.EntityChangeSetId);
        });

        modelBuilder.Entity<EntityChangeSet>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.CreationTime }, "IX_EntityChangeSets_TenantId_CreationTime");

            entity.HasIndex(e => new { e.TenantId, e.Reason }, "IX_EntityChangeSets_TenantId_Reason");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_EntityChangeSets_TenantId_UserId");

            entity.Property(e => e.BrowserInfo).HasMaxLength(512);
            entity.Property(e => e.ClientIpAddress).HasMaxLength(64);
            entity.Property(e => e.ClientName).HasMaxLength(128);
            entity.Property(e => e.Reason).HasMaxLength(256);
        });

        modelBuilder.Entity<EntityPropertyChange>(entity =>
        {
            entity.HasIndex(e => e.EntityChangeId, "IX_EntityPropertyChanges_EntityChangeId");

            entity.Property(e => e.NewValue).HasMaxLength(512);
            entity.Property(e => e.OriginalValue).HasMaxLength(512);
            entity.Property(e => e.PropertyName).HasMaxLength(96);
            entity.Property(e => e.PropertyTypeFullName).HasMaxLength(192);

            entity.HasOne(d => d.EntityChange).WithMany(p => p.EntityPropertyChanges).HasForeignKey(d => d.EntityChangeId);
        });

        modelBuilder.Entity<Feature>(entity =>
        {
            entity.HasIndex(e => new { e.EditionId, e.Name }, "IX_Features_EditionId_Name");

            entity.HasIndex(e => new { e.TenantId, e.Name }, "IX_Features_TenantId_Name");

            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.Value).HasMaxLength(2000);

            entity.HasOne(d => d.Edition).WithMany(p => p.Features)
                .HasForeignKey(d => d.EditionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GlobalConfig>(entity =>
        {
            entity.ToTable("GlobalConfig");

            entity.HasIndex(e => e.Key, "IX_GlobalConfig_Key").IsUnique();

            entity.Property(e => e.Key).HasMaxLength(100);
        });

        modelBuilder.Entity<L2_Tracer>(entity =>
        {
            entity.HasKey(e => e.RowNumber).HasName("PK__L2_Trace__AAAC09D8FD6ADDCF");

            entity.ToTable("L2_Tracer");

            entity.Property(e => e.ApplicationName).HasMaxLength(128);
            entity.Property(e => e.BinaryData).HasColumnType("image");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.LoginName).HasMaxLength(128);
            entity.Property(e => e.NTUserName).HasMaxLength(128);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.TextData).HasColumnType("ntext");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.Name }, "IX_Languages_TenantId_Name");

            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.Icon).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(10);
        });

        modelBuilder.Entity<LanguageText>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.Source, e.LanguageName, e.Key }, "IX_LanguageTexts_TenantId_Source_LanguageName_Key");

            entity.Property(e => e.Key).HasMaxLength(256);
            entity.Property(e => e.LanguageName).HasMaxLength(10);
            entity.Property(e => e.Source).HasMaxLength(128);
        });

        modelBuilder.Entity<Log_MT>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Log_MT");

            entity.Property(e => e.Serial).HasMaxLength(100);
        });

        modelBuilder.Entity<MemberWarehouseValidateLog>(entity =>
        {
            entity.ToTable("MemberWarehouseValidateLog");

            entity.Property(e => e.CompareLAT).HasMaxLength(40);
            entity.Property(e => e.CompareLNG).HasMaxLength(40);
            entity.Property(e => e.CurrentLAT).HasMaxLength(40);
            entity.Property(e => e.CurrentLNG).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(64);
            entity.Property(e => e.MemberWarehouseName).HasMaxLength(255);
            entity.Property(e => e.Message).HasMaxLength(1000);
        });

        modelBuilder.Entity<MigrationSerial>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MigrationSerial");

            entity.Property(e => e.Productcode).HasMaxLength(255);
            entity.Property(e => e.Serial).HasMaxLength(255);
        });

        modelBuilder.Entity<NV_>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NV$");

            entity.Property(e => e.Chức_danh)
                .HasMaxLength(255)
                .HasColumnName("Chức danh");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Mật_khẩu)
                .HasMaxLength(255)
                .HasColumnName("Mật khẩu");
            entity.Property(e => e.Nhân_sự_quản_lý)
                .HasMaxLength(255)
                .HasColumnName("Nhân sự quản lý");
            entity.Property(e => e.Phạm_vi_phụ_trách)
                .HasMaxLength(255)
                .HasColumnName("Phạm vi phụ trách");
            entity.Property(e => e.Số_điện_thoại)
                .HasMaxLength(255)
                .HasColumnName("Số điện thoại");
            entity.Property(e => e.Trạng_thái)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái");
            entity.Property(e => e.Tên_nhân_viên)
                .HasMaxLength(255)
                .HasColumnName("Tên nhân viên");
            entity.Property(e => e.Xác_thực_Office_365)
                .HasMaxLength(255)
                .HasColumnName("Xác thực Office 365");
        });

        modelBuilder.Entity<NewCustomer2_>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NewCustomer2$");

            entity.Property(e => e.Chi_nhánh_ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Chi nhánh ngân hàng");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.F27).HasMaxLength(255);
            entity.Property(e => e.Ghi_chú)
                .HasMaxLength(255)
                .HasColumnName("Ghi chú");
            entity.Property(e => e.Hệ_Thống)
                .HasMaxLength(255)
                .HasColumnName("Hệ Thống");
            entity.Property(e => e.Họ_và_tên_người_thụ_hưởng)
                .HasMaxLength(255)
                .HasColumnName("Họ và tên người thụ hưởng");
            entity.Property(e => e.Kênh).HasMaxLength(255);
            entity.Property(e => e.Loại).HasMaxLength(255);
            entity.Property(e => e.Loại_hình_kinh_doanh)
                .HasMaxLength(255)
                .HasColumnName("Loại hình kinh doanh");
            entity.Property(e => e.Mã_Membercode)
                .HasMaxLength(255)
                .HasColumnName("Mã Membercode");
            entity.Property(e => e.Mã_Membercode_cha)
                .HasMaxLength(255)
                .HasColumnName("Mã Membercode cha");
            entity.Property(e => e.Mã_cũ)
                .HasMaxLength(255)
                .HasColumnName("Mã cũ");
            entity.Property(e => e.Mã_số_thuế)
                .HasMaxLength(255)
                .HasColumnName("Mã số thuế");
            entity.Property(e => e.Mã_từ_SAP)
                .HasMaxLength(255)
                .HasColumnName("Mã từ SAP");
            entity.Property(e => e.Ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Ngân hàng");
            entity.Property(e => e.Phường__Xã)
                .HasMaxLength(255)
                .HasColumnName("Phường/ Xã");
            entity.Property(e => e.Quận__Huyện)
                .HasMaxLength(255)
                .HasColumnName("Quận/ Huyện");
            entity.Property(e => e.Số_nhà__tên_đường__xóm__ấp_)
                .HasMaxLength(255)
                .HasColumnName("Số nhà, tên đường, xóm, ấp…");
            entity.Property(e => e.Số_tài_khoản_ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Số tài khoản ngân hàng");
            entity.Property(e => e.Số_điện_thoại)
                .HasMaxLength(255)
                .HasColumnName("Số điện thoại");
            entity.Property(e => e.Trạng_thái_hoạt_động)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái hoạt động");
            entity.Property(e => e.Tên_chủ_cửa_hàng)
                .HasMaxLength(255)
                .HasColumnName("Tên chủ cửa hàng");
            entity.Property(e => e.Tên_cửa_hàng)
                .HasMaxLength(255)
                .HasColumnName("Tên cửa hàng");
            entity.Property(e => e.Tỉnh__Thành)
                .HasMaxLength(255)
                .HasColumnName("Tỉnh/ Thành");
            entity.Property(e => e.Vùng).HasMaxLength(255);
        });

        modelBuilder.Entity<Newcusomer_>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Newcusomer$");

            entity.Property(e => e.Chi_nhánh_ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Chi nhánh ngân hàng");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.F27).HasMaxLength(255);
            entity.Property(e => e.Ghi_chú)
                .HasMaxLength(255)
                .HasColumnName("Ghi chú");
            entity.Property(e => e.Hệ_Thống)
                .HasMaxLength(255)
                .HasColumnName("Hệ Thống");
            entity.Property(e => e.Họ_và_tên_người_thụ_hưởng)
                .HasMaxLength(255)
                .HasColumnName("Họ và tên người thụ hưởng");
            entity.Property(e => e.Kênh).HasMaxLength(255);
            entity.Property(e => e.Loại).HasMaxLength(255);
            entity.Property(e => e.Loại_hình_kinh_doanh)
                .HasMaxLength(255)
                .HasColumnName("Loại hình kinh doanh");
            entity.Property(e => e.Mã_Membercode)
                .HasMaxLength(255)
                .HasColumnName("Mã Membercode");
            entity.Property(e => e.Mã_Membercode_cha)
                .HasMaxLength(255)
                .HasColumnName("Mã Membercode cha");
            entity.Property(e => e.Mã_cũ)
                .HasMaxLength(255)
                .HasColumnName("Mã cũ");
            entity.Property(e => e.Mã_số_thuế)
                .HasMaxLength(255)
                .HasColumnName("Mã số thuế");
            entity.Property(e => e.Mã_từ_SAP)
                .HasMaxLength(255)
                .HasColumnName("Mã từ SAP");
            entity.Property(e => e.Ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Ngân hàng");
            entity.Property(e => e.Phường__Xã)
                .HasMaxLength(255)
                .HasColumnName("Phường/ Xã");
            entity.Property(e => e.Quận__Huyện)
                .HasMaxLength(255)
                .HasColumnName("Quận/ Huyện");
            entity.Property(e => e.Số_nhà__tên_đường__xóm__ấp_)
                .HasMaxLength(255)
                .HasColumnName("Số nhà, tên đường, xóm, ấp…");
            entity.Property(e => e.Số_tài_khoản_ngân_hàng)
                .HasMaxLength(255)
                .HasColumnName("Số tài khoản ngân hàng");
            entity.Property(e => e.Số_điện_thoại)
                .HasMaxLength(255)
                .HasColumnName("Số điện thoại");
            entity.Property(e => e.Trạng_thái_hoạt_động)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái hoạt động");
            entity.Property(e => e.Tên_chủ_cửa_hàng)
                .HasMaxLength(255)
                .HasColumnName("Tên chủ cửa hàng");
            entity.Property(e => e.Tên_cửa_hàng)
                .HasMaxLength(255)
                .HasColumnName("Tên cửa hàng");
            entity.Property(e => e.Tỉnh__Thành)
                .HasMaxLength(255)
                .HasColumnName("Tỉnh/ Thành");
            entity.Property(e => e.Vùng).HasMaxLength(255);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DataTypeName).HasMaxLength(512);
            entity.Property(e => e.EntityId).HasMaxLength(96);
            entity.Property(e => e.EntityTypeAssemblyQualifiedName).HasMaxLength(512);
            entity.Property(e => e.EntityTypeName).HasMaxLength(250);
            entity.Property(e => e.NotificationName).HasMaxLength(96);
        });

        modelBuilder.Entity<NotificationSubscription>(entity =>
        {
            entity.HasIndex(e => new { e.NotificationName, e.EntityTypeName, e.EntityId, e.UserId }, "IX_NotificationSubscriptions_NotificationName_EntityTypeName_EntityId_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EntityId).HasMaxLength(96);
            entity.Property(e => e.EntityTypeAssemblyQualifiedName).HasMaxLength(512);
            entity.Property(e => e.EntityTypeName).HasMaxLength(250);
            entity.Property(e => e.NotificationName).HasMaxLength(96);
        });

        modelBuilder.Entity<OneTimePassword>(entity =>
        {
            entity.ToTable("OneTimePassword");

            entity.HasIndex(e => new { e.PhoneNumer, e.Type, e.CreationTime }, "missing_index_77");

            entity.HasIndex(e => new { e.OTP, e.PhoneNumer, e.Type }, "missing_index_90");

            entity.Property(e => e.OTP).HasMaxLength(8);
            entity.Property(e => e.PhoneNumer).HasMaxLength(40);
            entity.Property(e => e.Type).HasMaxLength(40);
        });

        modelBuilder.Entity<OrganizationUnit>(entity =>
        {
            entity.HasIndex(e => e.ParentId, "IX_OrganizationUnits_ParentId");

            entity.HasIndex(e => new { e.TenantId, e.Code }, "IX_OrganizationUnits_TenantId_Code");

            entity.Property(e => e.Code).HasMaxLength(95);
            entity.Property(e => e.DisplayName).HasMaxLength(128);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);
        });

        modelBuilder.Entity<Outlet>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Outlet");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Area).HasMaxLength(255);
            entity.Property(e => e.AreaCode).HasMaxLength(40);
            entity.Property(e => e.BankAccountName).HasMaxLength(255);
            entity.Property(e => e.BankAccountNumber).HasMaxLength(40);
            entity.Property(e => e.BankName).HasMaxLength(255);
            entity.Property(e => e.BossName).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(255);
            entity.Property(e => e.DistrictCode).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletType).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.Province).HasMaxLength(255);
            entity.Property(e => e.ProvinceCode).HasMaxLength(40);
            entity.Property(e => e.Region).HasMaxLength(255);
            entity.Property(e => e.RegionCode).HasMaxLength(40);
        });

        modelBuilder.Entity<OutletDepartment>(entity =>
        {
            entity.HasIndex(e => e.MemberCode, "IX_OutletDepartments_MemberCode");

            entity.HasIndex(e => e.TenantId, "IX_OutletDepartments_TenantId");

            entity.Property(e => e.DeptCode).HasMaxLength(200);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
        });

        modelBuilder.Entity<PaymentHistoryLog>(entity =>
        {
            entity.HasIndex(e => e.SaleID, "IX_PaymentHistoryLogs_SaleID");

            entity.Property(e => e.PaymentNotes).HasMaxLength(512);
            entity.Property(e => e.SystemCoin).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_Permissions_RoleId");

            entity.HasIndex(e => new { e.TenantId, e.Name }, "IX_Permissions_TenantId_Name");

            entity.HasIndex(e => e.UserId, "IX_Permissions_UserId");

            entity.HasIndex(e => e.RoleId, "missing_index_31");

            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.Role).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.User).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PersistedGrant>(entity =>
        {
            entity.HasIndex(e => new { e.SubjectId, e.ClientId, e.Type }, "IX_PersistedGrants_SubjectId_ClientId_Type");

            entity.Property(e => e.Id).HasMaxLength(200);
            entity.Property(e => e.ClientId).HasMaxLength(200);
            entity.Property(e => e.SubjectId).HasMaxLength(200);
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<PosmResult>(entity =>
        {
            entity.ToTable("PosmResult");

            entity.HasIndex(e => e.CreationTime, "missing_index_37");

            entity.Property(e => e.CheckInDistance).HasMaxLength(40);
            entity.Property(e => e.CheckInImageLink).HasMaxLength(512);
            entity.Property(e => e.CheckInLatitude).HasMaxLength(40);
            entity.Property(e => e.CheckInLongitude).HasMaxLength(40);
            entity.Property(e => e.CheckOutDistance).HasMaxLength(40);
            entity.Property(e => e.CheckOutImageLink).HasMaxLength(512);
            entity.Property(e => e.CheckOutLatitude).HasMaxLength(40);
            entity.Property(e => e.CheckOutLongitude).HasMaxLength(40);
            entity.Property(e => e.CreatorName).HasMaxLength(64);
            entity.Property(e => e.LastModifierName).HasMaxLength(64);
            entity.Property(e => e.OutletCode).HasMaxLength(64);
            entity.Property(e => e.SalemanCode).HasMaxLength(64);
        });

        modelBuilder.Entity<PublishEventLog>(entity =>
        {
            entity.HasIndex(e => e.CreationTime, "IX_PublishEventLogs_CreationTime");

            entity.HasIndex(e => e.EventDataKey, "IX_PublishEventLogs_EventDataKey");

            entity.Property(e => e.EventDataKey).HasMaxLength(64);
            entity.Property(e => e.EventName).HasMaxLength(64);
            entity.Property(e => e.Status).HasMaxLength(64);
        });

        modelBuilder.Entity<QuartzHistory>(entity =>
        {
            entity.ToTable("QuartzHistory");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.FireInstanceId).HasMaxLength(100);
            entity.Property(e => e.Group).HasMaxLength(250);
            entity.Property(e => e.JobName).HasMaxLength(250);
        });

        modelBuilder.Entity<QuartzJob>(entity =>
        {
            entity.ToTable("QuartzJob");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Group).HasMaxLength(250);
            entity.Property(e => e.JobInfo).HasMaxLength(500);
            entity.Property(e => e.JobName).HasMaxLength(250);
        });

        modelBuilder.Entity<RW_ActionLog>(entity =>
        {
            entity.ToTable("RW_ActionLog");

            entity.HasIndex(e => e.ActionDate, "IX_RW_ActionLog_ActionDate");

            entity.HasIndex(e => e.TableName, "IX_RW_ActionLog_TableName");

            entity.Property(e => e.ActionType).HasMaxLength(20);
            entity.Property(e => e.ColumnName).HasMaxLength(100);
            entity.Property(e => e.NewValue).HasMaxLength(500);
            entity.Property(e => e.OldValue).HasMaxLength(500);
            entity.Property(e => e.TableName).HasMaxLength(100);
        });

        modelBuilder.Entity<RW_ComboDepartment>(entity =>
        {
            entity.ToTable("RW_ComboDepartment");

            entity.Property(e => e.ComboDepartmentCode).HasMaxLength(40);
            entity.Property(e => e.ComboHeaderCode).HasMaxLength(40);
            entity.Property(e => e.FullDeptCode).HasMaxLength(100);
        });

        modelBuilder.Entity<RW_ComboDetail>(entity =>
        {
            entity.ToTable("RW_ComboDetail");

            entity.HasIndex(e => e.ComboHeaderCode, "IX_RW_ComboDetail_ComboHeaderCode");

            entity.Property(e => e.AccessoryName).HasMaxLength(255);
            entity.Property(e => e.ColdDeviceName).HasMaxLength(255);
            entity.Property(e => e.ComboDetailCode).HasMaxLength(40);
            entity.Property(e => e.ComboHeaderCode).HasMaxLength(40);
            entity.Property(e => e.ComboType).HasMaxLength(40);
            entity.Property(e => e.HotDeviceName).HasMaxLength(255);
            entity.Property(e => e.MainDeviceName).HasMaxLength(255);
        });

        modelBuilder.Entity<RW_ComboHeader>(entity =>
        {
            entity.ToTable("RW_ComboHeader");

            entity.HasIndex(e => e.ComboHeaderCode, "IX_RW_ComboHeader_ComboHeaderCode");

            entity.Property(e => e.ComboHeaderCode).HasMaxLength(40);
            entity.Property(e => e.ComboHeaderName).HasMaxLength(255);
            entity.Property(e => e.FormulaHeaderCode).HasMaxLength(40);
        });

        modelBuilder.Entity<RW_ComboProduct>(entity =>
        {
            entity.ToTable("RW_ComboProduct");

            entity.HasIndex(e => e.ComboHeaderCode, "IX_RW_ComboProduct_ComboHeaderCode");

            entity.HasIndex(e => e.ProductCode, "IX_RW_ComboProduct_ProductCode");

            entity.Property(e => e.ComboDepartmentCode).HasMaxLength(40);
            entity.Property(e => e.ComboHeaderCode).HasMaxLength(40);
            entity.Property(e => e.ProductCode).HasMaxLength(100);
        });

        modelBuilder.Entity<RW_FormulaDetail>(entity =>
        {
            entity.ToTable("RW_FormulaDetail");

            entity.HasIndex(e => e.FormulaDetailCode, "IX_RW_FormulaDetail_FormulaDetailCode");

            entity.HasIndex(e => e.FormulaHeaderCode, "IX_RW_FormulaDetail_FormulaHeaderCode");

            entity.Property(e => e.FormulaDetailCode).HasMaxLength(40);
            entity.Property(e => e.FormulaDetailName).HasMaxLength(255);
            entity.Property(e => e.FormulaHeaderCode).HasMaxLength(40);
        });

        modelBuilder.Entity<RW_FormulaHeader>(entity =>
        {
            entity.ToTable("RW_FormulaHeader");

            entity.HasIndex(e => e.ComboHeaderCode, "IX_RW_FormulaHeader_ComboHeaderCode");

            entity.HasIndex(e => e.FormulaHeaderCode, "IX_RW_FormulaHeader_FormulaHeaderCode");

            entity.Property(e => e.ComboHeaderCode).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.FormulaHeaderCode).HasMaxLength(40);
            entity.Property(e => e.FormulaHeaderName).HasMaxLength(255);
        });

        modelBuilder.Entity<RW_WarrantyAdjustmentFileStatus>(entity =>
        {
            entity.ToTable("RW_WarrantyAdjustmentFileStatus");

            entity.HasIndex(e => e.Code, "IX_RW_WarrantyAdjustmentFileStatus_Code");

            entity.HasIndex(e => e.FileName, "IX_RW_WarrantyAdjustmentFileStatus_FileName");

            entity.HasIndex(e => e.TenantId, "IX_RW_WarrantyAdjustmentFileStatus_TenantId");

            entity.Property(e => e.Reason).HasMaxLength(100);
        });

        modelBuilder.Entity<RW_WarrantyAdjustmentLog>(entity =>
        {
            entity.ToTable("RW_WarrantyAdjustmentLog");

            entity.HasIndex(e => e.Serial, "IX_RW_WarrantyAdjustmentLog_Serial");

            entity.HasIndex(e => e.TenantId, "IX_RW_WarrantyAdjustmentLog_TenantId");

            entity.Property(e => e.Approver).HasMaxLength(100);
            entity.Property(e => e.New_Address).HasMaxLength(255);
            entity.Property(e => e.New_CustomerName).HasMaxLength(255);
            entity.Property(e => e.New_DistrictCode).HasMaxLength(40);
            entity.Property(e => e.New_DistrictName).HasMaxLength(255);
            entity.Property(e => e.New_Email).HasMaxLength(100);
            entity.Property(e => e.New_Phone).HasMaxLength(40);
            entity.Property(e => e.New_ProvinceCode).HasMaxLength(40);
            entity.Property(e => e.New_ProvinceName).HasMaxLength(255);
            entity.Property(e => e.Old_Address).HasMaxLength(255);
            entity.Property(e => e.Old_CustomerName).HasMaxLength(255);
            entity.Property(e => e.Old_DistrictCode).HasMaxLength(40);
            entity.Property(e => e.Old_DistrictName).HasMaxLength(255);
            entity.Property(e => e.Old_Email).HasMaxLength(100);
            entity.Property(e => e.Old_Phone).HasMaxLength(40);
            entity.Property(e => e.Old_ProvinceCode).HasMaxLength(40);
            entity.Property(e => e.Old_ProvinceName).HasMaxLength(255);
            entity.Property(e => e.Serial).HasMaxLength(100);
            entity.Property(e => e.Source).HasMaxLength(100);
        });

        modelBuilder.Entity<RW_WarrantySerial>(entity =>
        {
            entity.ToTable("RW_WarrantySerial");

            entity.HasIndex(e => e.CustomerName, "IX_RW_WarrantySerial_CustomerName");

            entity.HasIndex(e => e.Email, "IX_RW_WarrantySerial_Email");

            entity.HasIndex(e => e.RegisterDate, "IX_RW_WarrantySerial_RegisterDate");

            entity.HasIndex(e => e.Serial, "IX_RW_WarrantySerial_Serial");

            entity.HasIndex(e => e.SerialRefCode, "IX_RW_WarrantySerial_SerialRefCode");

            entity.Property(e => e.AccessoryName).HasMaxLength(255);
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.BaseSerial).HasMaxLength(100);
            entity.Property(e => e.ComboHeaderCode).HasMaxLength(40);
            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.DistrictCode).HasMaxLength(40);
            entity.Property(e => e.DistrictName).HasMaxLength(255);
            entity.Property(e => e.EffectRegistration).HasDefaultValue(12);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FormulaHeaderCode).HasMaxLength(40);
            entity.Property(e => e.FullDeptCode).HasMaxLength(100);
            entity.Property(e => e.FullDeptName).HasMaxLength(255);
            entity.Property(e => e.MainDeviceName).HasMaxLength(255);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.ProductCode).HasMaxLength(100);
            entity.Property(e => e.ProductName).HasMaxLength(255);
            entity.Property(e => e.ProvinceCode).HasMaxLength(40);
            entity.Property(e => e.ProvinceName).HasMaxLength(255);
            entity.Property(e => e.PurchaseInvoice).HasMaxLength(64);
            entity.Property(e => e.Serial).HasMaxLength(100);
            entity.Property(e => e.SerialRefCode).HasMaxLength(100);
            entity.Property(e => e.SerialType).HasMaxLength(30);
            entity.Property(e => e.WardCode).HasMaxLength(40);
            entity.Property(e => e.WardName).HasMaxLength(255);
            entity.Property(e => e.WarrantyCode).HasMaxLength(50);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.CreatorUserId, "IX_Roles_CreatorUserId");

            entity.HasIndex(e => e.DeleterUserId, "IX_Roles_DeleterUserId");

            entity.HasIndex(e => e.LastModifierUserId, "IX_Roles_LastModifierUserId");

            entity.HasIndex(e => new { e.TenantId, e.NormalizedName }, "IX_Roles_TenantId_NormalizedName");

            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(128);
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.Name).HasMaxLength(32);
            entity.Property(e => e.NormalizedName).HasMaxLength(32);
            entity.Property(e => e.OrganazationUnitDefault).HasMaxLength(95);
        });

        modelBuilder.Entity<RoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_RoleClaims_RoleId");

            entity.HasIndex(e => new { e.TenantId, e.ClaimType }, "IX_RoleClaims_TenantId_ClaimType");

            entity.Property(e => e.ClaimType).HasMaxLength(256);

            entity.HasOne(d => d.Role).WithMany(p => p.RoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<SPParasLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SPParasLog");

            entity.Property(e => e.created_date_time).HasColumnType("datetime");
            entity.Property(e => e.parameter_id).ValueGeneratedOnAdd();
            entity.Property(e => e.store_procedure_name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ScanSerialRequestTransaction>(entity =>
        {
            entity.HasIndex(e => e.Id, "IX_ScanSerialRequestTransactions_Id");

            entity.HasIndex(e => e.TenantId, "IX_ScanSerialRequestTransactions_TenantId");
        });

        modelBuilder.Entity<SellIn1221>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SellIn1221");

            entity.Property(e => e.Mã_NPP_nhập_sản_phẩm)
                .HasMaxLength(255)
                .HasColumnName("Mã NPP nhập sản phẩm");
            entity.Property(e => e.Mã_serial)
                .HasMaxLength(255)
                .HasColumnName("Mã serial");
            entity.Property(e => e.Mã_đại_lý)
                .HasMaxLength(255)
                .HasColumnName("Mã đại lý");
            entity.Property(e => e.Ngày_tích_điểm)
                .HasMaxLength(255)
                .HasColumnName("Ngày tích điểm");
            entity.Property(e => e.Số_điểm_đạt_được).HasColumnName("Số điểm đạt được");
            entity.Property(e => e.Trạng_thái_kích_hoạt)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái kích hoạt");
            entity.Property(e => e.Tên_thiết_bị)
                .HasMaxLength(255)
                .HasColumnName("Tên thiết bị");
            entity.Property(e => e.Tên_đại_lý)
                .HasMaxLength(255)
                .HasColumnName("Tên đại lý");
        });

        modelBuilder.Entity<Sellout1221>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sellout1221");

            entity.Property(e => e.Họtênkháchhàng).HasMaxLength(255);
            entity.Property(e => e.Mãkíchhoạt).HasMaxLength(255);
            entity.Property(e => e.Mãserial).HasMaxLength(255);
            entity.Property(e => e.Mãđạilý).HasMaxLength(255);
            entity.Property(e => e.Ngàykíchhoạt).HasMaxLength(255);
            entity.Property(e => e.Phường_xã)
                .HasMaxLength(255)
                .HasColumnName("Phường/xã");
            entity.Property(e => e.Quận_huyện)
                .HasMaxLength(255)
                .HasColumnName("Quận/huyện");
            entity.Property(e => e.Sốđiệnthoạidiđộng).HasMaxLength(255);
            entity.Property(e => e.Tênthiếtbị).HasMaxLength(255);
            entity.Property(e => e.Tênđạilý).HasMaxLength(255);
            entity.Property(e => e.Tỉnh_thànhphố)
                .HasMaxLength(255)
                .HasColumnName("Tỉnh/thànhphố");
            entity.Property(e => e.trạng_thái)
                .HasMaxLength(255)
                .HasColumnName("trạng thái");
            entity.Property(e => e.Địachỉ).HasMaxLength(255);
        });

        modelBuilder.Entity<Sellout3112>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sellout3112");

            entity.Property(e => e.Họtênkháchhàng).HasMaxLength(255);
            entity.Property(e => e.Mãkíchhoạt).HasMaxLength(255);
            entity.Property(e => e.Mãserial).HasMaxLength(255);
            entity.Property(e => e.Mãđạilý).HasMaxLength(255);
            entity.Property(e => e.Ngàykíchhoạt).HasMaxLength(255);
            entity.Property(e => e.Phường_xã)
                .HasMaxLength(255)
                .HasColumnName("Phường/xã");
            entity.Property(e => e.Quận_huyện)
                .HasMaxLength(255)
                .HasColumnName("Quận/huyện");
            entity.Property(e => e.Sốđiệnthoạidiđộng).HasMaxLength(255);
            entity.Property(e => e.Tênthiếtbị).HasMaxLength(255);
            entity.Property(e => e.Tênđạilý).HasMaxLength(255);
            entity.Property(e => e.Tỉnh_thànhphố)
                .HasMaxLength(255)
                .HasColumnName("Tỉnh/thànhphố");
            entity.Property(e => e.trạng_thái)
                .HasMaxLength(255)
                .HasColumnName("trạng thái");
            entity.Property(e => e.Địachỉ).HasMaxLength(255);
        });

        modelBuilder.Entity<SelltoDistributor>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SelltoDistributor");

            entity.Property(e => e.F7).HasMaxLength(255);
            entity.Property(e => e.ItemDetailCode).HasMaxLength(255);
            entity.Property(e => e.ItemSerialNo).HasMaxLength(255);
            entity.Property(e => e.NPP).HasMaxLength(255);
            entity.Property(e => e.Sold_to_party)
                .HasMaxLength(255)
                .HasColumnName("Sold to party");
            entity.Property(e => e.date).HasMaxLength(255);
            entity.Property(e => e.reformat).HasMaxLength(255);
        });

        modelBuilder.Entity<Serial>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Serial");

            entity.Property(e => e.HierarchyL1).HasMaxLength(40);
            entity.Property(e => e.HierarchyL2).HasMaxLength(40);
            entity.Property(e => e.HierarchyL3).HasMaxLength(40);
            entity.Property(e => e.HierarchyL4).HasMaxLength(40);
            entity.Property(e => e.HierarchyL5).HasMaxLength(40);
            entity.Property(e => e.ProductCode).HasMaxLength(40);
            entity.Property(e => e.ProductName1).HasMaxLength(255);
            entity.Property(e => e.ProductName2).HasMaxLength(255);
            entity.Property(e => e.Serial1)
                .HasMaxLength(100)
                .HasColumnName("Serial");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.Name }, "IX_Settings_TenantId_Name");

            entity.HasIndex(e => e.UserId, "IX_Settings_UserId");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.Value).HasMaxLength(2000);

            entity.HasOne(d => d.User).WithMany(p => p.Settings).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<TaskAnswer>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TaskAnswer");

            entity.Property(e => e.AnswerCode).HasMaxLength(40);
            entity.Property(e => e.ContentEN).HasMaxLength(1000);
            entity.Property(e => e.ContentVN).HasMaxLength(1000);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.QuestionCode).HasMaxLength(40);
            entity.Property(e => e.TaskCode).HasMaxLength(40);
        });

        modelBuilder.Entity<TaskInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TaskInfo");

            entity.Property(e => e.Channel).HasMaxLength(20);
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Cron).HasMaxLength(20);
            entity.Property(e => e.DescriptionEN).HasMaxLength(1000);
            entity.Property(e => e.DescriptionVN).HasMaxLength(1000);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OccurType).HasMaxLength(10);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
        });

        modelBuilder.Entity<TaskQuestion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TaskQuestion");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.ContentEN).HasMaxLength(4000);
            entity.Property(e => e.ContentVN).HasMaxLength(4000);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ImageHaft_Link).HasMaxLength(4000);
            entity.Property(e => e.ImageNone_Link).HasMaxLength(4000);
            entity.Property(e => e.Image_Full_Link).HasMaxLength(4000);
            entity.Property(e => e.QuestionType).HasMaxLength(20);
            entity.Property(e => e.TaskCode).HasMaxLength(40);
        });

        modelBuilder.Entity<TaskResult>(entity =>
        {
            entity.ToTable("TaskResult");

            entity.Property(e => e.AnswerCode).HasMaxLength(40);
            entity.Property(e => e.AnswerContent).HasMaxLength(1000);
            entity.Property(e => e.Channel).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.MessageID).HasMaxLength(50);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.QuestionCode).HasMaxLength(40);
            entity.Property(e => e.QuestionContent).HasMaxLength(4000);
            entity.Property(e => e.QuestionType).HasMaxLength(20);
            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.Property(e => e.TaskCode).HasMaxLength(40);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<TaskResultDetail>(entity =>
        {
            entity.ToTable("TaskResultDetail");

            entity.HasIndex(e => e.TaskResultId, "missing_index_35");

            entity.Property(e => e.AnswerCode).HasMaxLength(40);
            entity.Property(e => e.AnswerContent).HasMaxLength(4000);
            entity.Property(e => e.ImageHaft_Link).HasMaxLength(4000);
            entity.Property(e => e.ImageNone_Link).HasMaxLength(4000);
            entity.Property(e => e.Image_Full_Link).HasMaxLength(4000);
            entity.Property(e => e.QuestionCode).HasMaxLength(40);
            entity.Property(e => e.QuestionContent).HasMaxLength(4000);
            entity.Property(e => e.QuestionType).HasMaxLength(20);
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.ResultContent).HasMaxLength(4000);
            entity.Property(e => e.Status).HasMaxLength(40);
        });

        modelBuilder.Entity<TaskTargetaudience>(entity =>
        {
            entity.ToTable("TaskTargetaudience");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<TaskTargetaudienceDetail>(entity =>
        {
            entity.ToTable("TaskTargetaudienceDetail");

            entity.Property(e => e.CommunicationChannel).HasMaxLength(4000);
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasIndex(e => e.CreationTime, "IX_Tenants_CreationTime");

            entity.HasIndex(e => e.CreatorUserId, "IX_Tenants_CreatorUserId");

            entity.HasIndex(e => e.DeleterUserId, "IX_Tenants_DeleterUserId");

            entity.HasIndex(e => e.EditionId, "IX_Tenants_EditionId");

            entity.HasIndex(e => e.LastModifierUserId, "IX_Tenants_LastModifierUserId");

            entity.HasIndex(e => e.SubscriptionEndDateUtc, "IX_Tenants_SubscriptionEndDateUtc");

            entity.HasIndex(e => e.TenancyName, "IX_Tenants_TenancyName");

            entity.Property(e => e.ConnectionString).HasMaxLength(1024);
            entity.Property(e => e.LogoFileType).HasMaxLength(64);
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.TenancyName).HasMaxLength(64);

            entity.HasOne(d => d.CreatorUser).WithMany(p => p.TenantCreatorUsers).HasForeignKey(d => d.CreatorUserId);

            entity.HasOne(d => d.DeleterUser).WithMany(p => p.TenantDeleterUsers).HasForeignKey(d => d.DeleterUserId);

            entity.HasOne(d => d.Edition).WithMany(p => p.Tenants).HasForeignKey(d => d.EditionId);

            entity.HasOne(d => d.LastModifierUser).WithMany(p => p.TenantLastModifierUsers).HasForeignKey(d => d.LastModifierUserId);
        });

        modelBuilder.Entity<TenantNotification>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DataTypeName).HasMaxLength(512);
            entity.Property(e => e.EntityId).HasMaxLength(96);
            entity.Property(e => e.EntityTypeAssemblyQualifiedName).HasMaxLength(512);
            entity.Property(e => e.EntityTypeName).HasMaxLength(250);
            entity.Property(e => e.NotificationName).HasMaxLength(96);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.DeleterUserId, "IX_Users_DeleterUserId");

            entity.HasIndex(e => new { e.UserName, e.TenantId }, "missing_index_29");

            entity.HasIndex(e => e.NormalizedUserName, "missing_index_55");

            entity.HasIndex(e => e.NormalizedEmailAddress, "missing_index_57");

            entity.HasIndex(e => e.PhoneNumber, "missing_index_75");

            entity.Property(e => e.AuthenticationSource).HasMaxLength(64);
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(128);
            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.EmailConfirmationCode).HasMaxLength(328);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NormalizedEmailAddress).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.PasswordResetCode).HasMaxLength(328);
            entity.Property(e => e.PhoneNumber).HasMaxLength(32);
            entity.Property(e => e.SecurityStamp).HasMaxLength(128);
            entity.Property(e => e.Surname).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasOne(d => d.DeleterUser).WithMany(p => p.InverseDeleterUser).HasForeignKey(d => d.DeleterUserId);
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasIndex(e => e.EmailAddress, "IX_UserAccounts_EmailAddress");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_UserAccounts_TenantId_UserId");

            entity.HasIndex(e => e.UserName, "IX_UserAccounts_UserName");

            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);
        });

        modelBuilder.Entity<UserClaim>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.ClaimType }, "IX_UserClaims_TenantId_ClaimType");

            entity.HasIndex(e => e.UserId, "IX_UserClaims_UserId");

            entity.Property(e => e.ClaimType).HasMaxLength(256);

            entity.HasOne(d => d.User).WithMany(p => p.UserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserLogin>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.LoginProvider, e.ProviderKey }, "IX_UserLogins_TenantId_LoginProvider_ProviderKey");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_UserLogins_TenantId_UserId");

            entity.HasIndex(e => e.UserId, "IX_UserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(256);

            entity.HasOne(d => d.User).WithMany(p => p.UserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserLoginAttempt>(entity =>
        {
            entity.HasIndex(e => new { e.TenancyName, e.UserNameOrEmailAddress, e.Result }, "IX_UserLoginAttempts_TenancyName_UserNameOrEmailAddress_Result");

            entity.HasIndex(e => new { e.UserId, e.TenantId }, "IX_UserLoginAttempts_UserId_TenantId");

            entity.Property(e => e.BrowserInfo).HasMaxLength(512);
            entity.Property(e => e.ClientIpAddress).HasMaxLength(64);
            entity.Property(e => e.ClientName).HasMaxLength(128);
            entity.Property(e => e.TenancyName).HasMaxLength(64);
            entity.Property(e => e.UserNameOrEmailAddress).HasMaxLength(255);
        });

        modelBuilder.Entity<UserNotification>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.State, e.CreationTime }, "IX_UserNotifications_UserId_State_CreationTime");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<UserOrganizationUnit>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.OrganizationUnitId }, "IX_UserOrganizationUnits_TenantId_OrganizationUnitId");

            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_UserOrganizationUnits_TenantId_UserId");

            entity.HasIndex(e => e.UserId, "missing_index_106");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_UserRoles_UserId");

            entity.HasIndex(e => e.RoleId, "missing_index_67");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserToken>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.UserId }, "IX_UserTokens_TenantId_UserId");

            entity.HasIndex(e => e.UserId, "IX_UserTokens_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.Value).HasMaxLength(512);

            entity.HasOne(d => d.User).WithMany(p => p.UserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Users_000290>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Users_000290");

            entity.Property(e => e.AuthenticationSource).HasMaxLength(64);
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(128);
            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.EmailConfirmationCode).HasMaxLength(328);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NormalizedEmailAddress).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.PasswordResetCode).HasMaxLength(328);
            entity.Property(e => e.PhoneNumber).HasMaxLength(32);
            entity.Property(e => e.SecurityStamp).HasMaxLength(128);
            entity.Property(e => e.Surname).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(256);
        });

        modelBuilder.Entity<Users_arch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Users_arch");

            entity.Property(e => e.AuthenticationSource).HasMaxLength(64);
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(128);
            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.EmailConfirmationCode).HasMaxLength(328);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NormalizedEmailAddress).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.PasswordResetCode).HasMaxLength(328);
            entity.Property(e => e.PhoneNumber).HasMaxLength(32);
            entity.Property(e => e.SecurityStamp).HasMaxLength(128);
            entity.Property(e => e.Surname).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(256);
        });

        modelBuilder.Entity<Ward>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Ward");

            entity.Property(e => e.Area).HasMaxLength(255);
            entity.Property(e => e.AreaCode).HasMaxLength(40);
            entity.Property(e => e.District).HasMaxLength(255);
            entity.Property(e => e.DistrictCode).HasMaxLength(40);
            entity.Property(e => e.Province).HasMaxLength(255);
            entity.Property(e => e.ProvinceCode).HasMaxLength(40);
            entity.Property(e => e.Region).HasMaxLength(255);
            entity.Property(e => e.RegionCode).HasMaxLength(40);
            entity.Property(e => e.Ward1)
                .HasMaxLength(255)
                .HasColumnName("Ward");
            entity.Property(e => e.WardCode).HasMaxLength(40);
        });

        modelBuilder.Entity<WebHookNotificationInfo>(entity =>
        {
            entity.ToTable("WebHookNotificationInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DataTypeName).HasMaxLength(512);
            entity.Property(e => e.EventName).HasMaxLength(200);
            entity.Property(e => e.WebHookUri).HasMaxLength(1000);
        });

        modelBuilder.Entity<WebHookSubscriptionInfo>(entity =>
        {
            entity.ToTable("WebHookSubscriptionInfo");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Secret).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(10);
            entity.Property(e => e.WebHookUri).HasMaxLength(1000);
        });

        modelBuilder.Entity<_seria1111__>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("'seria1111$'");

            entity.Property(e => e.Mã_serial)
                .HasMaxLength(255)
                .HasColumnName("Mã serial");
            entity.Property(e => e.Mã_sản_phẩm)
                .HasMaxLength(255)
                .HasColumnName("Mã sản phẩm");
            entity.Property(e => e.Ngày_sell_in)
                .HasMaxLength(255)
                .HasColumnName("Ngày sell-in");
            entity.Property(e => e.Ngày_sell_out)
                .HasMaxLength(255)
                .HasColumnName("Ngày sell-out");
            entity.Property(e => e.Trạng_thái_sell_in)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái sell-in");
            entity.Property(e => e.Trạng_thái_sell_out)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái sell-out");
        });

        modelBuilder.Entity<campaignmanagement_CampaignCondition>(entity =>
        {
            entity.ToTable("campaignmanagement_CampaignCondition");

            entity.HasIndex(e => e.TenantId, "IX_campaignmanagement_CampaignCondition_TenantId");

            entity.Property(e => e.RequireAmo).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RequireQty).HasColumnType("decimal(12, 3)");
        });

        modelBuilder.Entity<campaignmanagement_CampaignInfo>(entity =>
        {
            entity.ToTable("campaignmanagement_CampaignInfo");

            entity.HasIndex(e => e.TenantId, "IX_campaignmanagement_CampaignInfo_TenantId");

            entity.Property(e => e.Address).HasMaxLength(4000);
            entity.Property(e => e.Budget).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CampaignCode).HasMaxLength(40);
            entity.Property(e => e.CampaignName).HasMaxLength(255);
            entity.Property(e => e.CampaignNameUnSign).HasMaxLength(255);
            entity.Property(e => e.CampaignType).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.LAT).HasMaxLength(40);
            entity.Property(e => e.LNG).HasMaxLength(40);
            entity.Property(e => e.NumberOfLead).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<campaignmanagement_CampaignWorkshiftInfo>(entity =>
        {
            entity.ToTable("campaignmanagement_CampaignWorkshiftInfo");

            entity.HasIndex(e => e.TenantId, "IX_campaignmanagement_CampaignWorkshiftInfo_TenantId");

            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.WorkshiftName).HasMaxLength(2000);
        });

        modelBuilder.Entity<cms_Album>(entity =>
        {
            entity.ToTable("cms_Album");

            entity.HasIndex(e => e.TenantId, "IX_cms_Album_TenantId");

            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<cms_Article>(entity =>
        {
            entity.ToTable("cms_Article");

            entity.HasIndex(e => e.ToDate, "IX_cms_Article_ToDate");

            entity.Property(e => e.Avatar).HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(80);
            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
        });

        modelBuilder.Entity<cms_ArticleTargetAudience>(entity =>
        {
            entity.ToTable("cms_ArticleTargetAudience");

            entity.HasIndex(e => e.Status, "IX_cms_ArticleTargetAudience_Status");

            entity.HasIndex(e => e.TenantId, "IX_cms_ArticleTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<cms_ArticleTargetAudienceDetail>(entity =>
        {
            entity.ToTable("cms_ArticleTargetAudienceDetail");

            entity.HasIndex(e => e.ArticleTargetAudienceID, "IX_cms_ArticleTargetAudienceDetail_ArticleTargetAudienceID");

            entity.HasIndex(e => e.MemberCode, "IX_cms_ArticleTargetAudienceDetail_MemberCode");

            entity.HasIndex(e => e.TenantId, "IX_cms_ArticleTargetAudienceDetail_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<cms_ArticleTranslation>(entity =>
        {
            entity.ToTable("cms_ArticleTranslation");

            entity.HasIndex(e => e.CoreId, "IX_cms_ArticleTranslation_CoreId");

            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<cms_ArticleUser>(entity =>
        {
            entity.ToTable("cms_ArticleUser");

            entity.HasIndex(e => e.TenantId, "IX_cms_ArticleUser_TenantId");

            entity.Property(e => e.ArticleCode).HasMaxLength(80);
            entity.Property(e => e.CategoryCode).HasMaxLength(80);
            entity.Property(e => e.MemberCode).HasMaxLength(80);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<cms_Category>(entity =>
        {
            entity.ToTable("cms_Category");

            entity.HasIndex(e => e.Code, "IX_cms_Category_Code");

            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Name).HasMaxLength(510);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Type).HasMaxLength(40);
        });

        modelBuilder.Entity<cms_CategoryDetail>(entity =>
        {
            entity.ToTable("cms_CategoryDetail");

            entity.Property(e => e.CategoryCode).HasMaxLength(80);
        });

        modelBuilder.Entity<cms_FAQ>(entity =>
        {
            entity.ToTable("cms_FAQ");

            entity.HasIndex(e => e.TenantId, "IX_cms_FAQ_TenantId");

            entity.Property(e => e.Code).HasMaxLength(80);
        });

        modelBuilder.Entity<cms_FAQTranslation>(entity =>
        {
            entity.ToTable("cms_FAQTranslation");

            entity.HasIndex(e => e.CoreId, "IX_cms_FAQTranslation_CoreId");

            entity.HasIndex(e => e.TenantId, "IX_cms_FAQTranslation_TenantId");

            entity.Property(e => e.Language).HasMaxLength(40);

            entity.HasOne(d => d.Core).WithMany(p => p.cms_FAQTranslations).HasForeignKey(d => d.CoreId);
        });

        modelBuilder.Entity<cms_ImageLink>(entity =>
        {
            entity.ToTable("cms_ImageLink");

            entity.HasIndex(e => new { e.Code, e.Type, e.Status }, "missing_index_1292");

            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Link).HasMaxLength(512);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Type).HasMaxLength(40);
        });

        modelBuilder.Entity<cms_Video>(entity =>
        {
            entity.ToTable("cms_Video");

            entity.HasIndex(e => e.TenantId, "IX_cms_Video_TenantId");

            entity.Property(e => e.Avatar).HasMaxLength(1000);
            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.NameEN).HasMaxLength(255);
            entity.Property(e => e.NameVN).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<communication_Communication>(entity =>
        {
            entity.ToTable("communication_Communication");

            entity.Property(e => e.BroadcastCategory).HasMaxLength(40);
            entity.Property(e => e.Channel).HasMaxLength(40);
            entity.Property(e => e.ContentType).HasMaxLength(20);
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EventType).HasMaxLength(40);
            entity.Property(e => e.ExtraURL).HasMaxLength(2000);
            entity.Property(e => e.ImageURL).HasMaxLength(2000);
            entity.Property(e => e.LanguageDefault).HasMaxLength(40);
            entity.Property(e => e.MessageAction).HasMaxLength(20);
            entity.Property(e => e.MessageType).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnsign).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.SubjectEN).HasMaxLength(255);
            entity.Property(e => e.SubjectVN).HasMaxLength(255);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
            entity.Property(e => e.TargetScreen).HasMaxLength(40);
        });

        modelBuilder.Entity<communication_CommunicationTargetAudience>(entity =>
        {
            entity.ToTable("communication_CommunicationTargetAudience");

            entity.HasIndex(e => e.TenantId, "IX_communication_CommunicationTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<communication_CommunicationTransaction>(entity =>
        {
            entity.ToTable("communication_CommunicationTransaction");

            entity.Property(e => e.Channel).HasMaxLength(40);
            entity.Property(e => e.CommunicationID).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<communication_CommunicationUser>(entity =>
        {
            entity.ToTable("communication_CommunicationUser");

            entity.HasIndex(e => e.TenantId, "IX_communication_CommunicationUser_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Param1).HasMaxLength(255);
            entity.Property(e => e.Param2).HasMaxLength(255);
            entity.Property(e => e.Param3).HasMaxLength(255);
            entity.Property(e => e.Param4).HasMaxLength(255);
            entity.Property(e => e.Param5).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<consumerdb_AppBehaviorLog>(entity =>
        {
            entity.ToTable("consumerdb_AppBehaviorLog");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_AppBehaviorLog_TenantId");

            entity.Property(e => e.ActionName).HasMaxLength(50);
            entity.Property(e => e.AppArea).HasMaxLength(50);
            entity.Property(e => e.AppName).HasMaxLength(40);
            entity.Property(e => e.AppVersion).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.DeviceImei).HasMaxLength(40);
            entity.Property(e => e.DeviceManufacturer).HasMaxLength(50);
            entity.Property(e => e.DeviceName).HasMaxLength(50);
            entity.Property(e => e.DeviceOS).HasMaxLength(50);
            entity.Property(e => e.DeviceOSVersion).HasMaxLength(20);
            entity.Property(e => e.DeviceSerial).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_CompanyInfo>(entity =>
        {
            entity.ToTable("consumerdb_CompanyInfo");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_CompanyInfo_TenantId");

            entity.Property(e => e.Type).HasMaxLength(80);
        });

        modelBuilder.Entity<consumerdb_ConsumerActivity>(entity =>
        {
            entity.ToTable("consumerdb_ConsumerActivity");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_ConsumerActivity_TenantId");

            entity.Property(e => e.ActivityType).HasMaxLength(40);
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.ReferrenceCode).HasMaxLength(255);
        });

        modelBuilder.Entity<consumerdb_ConsumerLogin>(entity =>
        {
            entity.ToTable("consumerdb_ConsumerLogin");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_ConsumerLogin_TenantId");

            entity.Property(e => e.DeviceID).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.GoogleID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_ConsumerProfile>(entity =>
        {
            entity.ToTable("consumerdb_ConsumerProfile");

            entity.HasIndex(e => e.MemberCode, "IX_consumerdb_ConsumerProfile_MemberCode");

            entity.HasIndex(e => new { e.Province, e.Status }, "IX_dea92_consumerdb_ConsumerProfile_Province_Status");

            entity.HasIndex(e => new { e.Province, e.Status }, "missing_index_659");

            entity.Property(e => e.AccumulationPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ActualRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(2000);
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CurrentPoint).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.DistributorCode).HasMaxLength(40);
            entity.Property(e => e.DistributorName).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.InterestOf).HasMaxLength(255);
            entity.Property(e => e.MemberCard).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MissingRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.NationalityCode).HasMaxLength(40);
            entity.Property(e => e.Note1).HasMaxLength(255);
            entity.Property(e => e.Note2).HasMaxLength(255);
            entity.Property(e => e.Note3).HasMaxLength(255);
            entity.Property(e => e.Note4).HasMaxLength(255);
            entity.Property(e => e.Note5).HasMaxLength(255);
            entity.Property(e => e.OccupationCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.PID).HasMaxLength(20);
            entity.Property(e => e.PINCode).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RankCode).HasMaxLength(40);
            entity.Property(e => e.RankPropose).HasMaxLength(40);
            entity.Property(e => e.ReferralCode).HasMaxLength(40);
            entity.Property(e => e.RegionCode).HasMaxLength(40);
            entity.Property(e => e.SalesManCode).HasMaxLength(40);
            entity.Property(e => e.SourceID).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Ward).HasMaxLength(50);
            entity.Property(e => e.ZaloName).HasMaxLength(255);
        });

        modelBuilder.Entity<consumerdb_ConsumerProfile_arch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("consumerdb_ConsumerProfile_arch");

            entity.Property(e => e.AccumulationPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ActualRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(2000);
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CurrentPoint).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.DistributorCode).HasMaxLength(40);
            entity.Property(e => e.DistributorName).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.InterestOf).HasMaxLength(255);
            entity.Property(e => e.MemberCard).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MissingRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.NationalityCode).HasMaxLength(40);
            entity.Property(e => e.Note1).HasMaxLength(255);
            entity.Property(e => e.Note2).HasMaxLength(255);
            entity.Property(e => e.Note3).HasMaxLength(255);
            entity.Property(e => e.Note4).HasMaxLength(255);
            entity.Property(e => e.Note5).HasMaxLength(255);
            entity.Property(e => e.OccupationCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.PID).HasMaxLength(20);
            entity.Property(e => e.PINCode).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RankCode).HasMaxLength(40);
            entity.Property(e => e.RankPropose).HasMaxLength(40);
            entity.Property(e => e.ReferralCode).HasMaxLength(40);
            entity.Property(e => e.RegionCode).HasMaxLength(40);
            entity.Property(e => e.SalesManCode).HasMaxLength(40);
            entity.Property(e => e.SourceID).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Ward).HasMaxLength(50);
            entity.Property(e => e.ZaloName).HasMaxLength(255);
        });

        modelBuilder.Entity<consumerdb_DeleteProfileRequest>(entity =>
        {
            entity.ToTable("consumerdb_DeleteProfileRequest");

            entity.Property(e => e.ApproveBy).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.ReasonCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<consumerdb_MasterDetail>(entity =>
        {
            entity.ToTable("consumerdb_MasterDetail", tb => tb.HasTrigger("tg_change_ProductHierarchy"));

            entity.HasIndex(e => e.DetailCode, "IX_consumerdb_MasterDetail_DetailCode");

            entity.HasIndex(e => new { e.Level, e.MasterCode, e.DetailCode }, "IX_consumerdb_MasterDetail_Level_MasterCode_DetailCode");

            entity.HasIndex(e => e.MasterCode, "IX_consumerdb_MasterDetail_MasterCode");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_MasterDetail_TenantId");

            entity.HasIndex(e => new { e.MasterCode, e.Level }, "missing_index_250");

            entity.HasIndex(e => new { e.MasterCode, e.Level }, "missing_index_41");

            entity.HasIndex(e => e.Level, "missing_index_5");

            entity.HasIndex(e => new { e.IsDeleted, e.MasterCode, e.Level }, "missing_index_75");

            entity.HasIndex(e => e.Level, "missing_index_912");

            entity.Property(e => e.DetailCode).HasMaxLength(40);
            entity.Property(e => e.DetailValue).HasMaxLength(255);
            entity.Property(e => e.DetailValueNumber).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.DetailValueUnSign).HasMaxLength(255);
            entity.Property(e => e.MasterCode).HasMaxLength(40);
            entity.Property(e => e.NodePath).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<consumerdb_MasterDetail_20230622>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("consumerdb_MasterDetail_20230622");

            entity.Property(e => e.DetailCodeL1).HasMaxLength(40);
            entity.Property(e => e.DetailCodeL2).HasMaxLength(40);
            entity.Property(e => e.DetailCodeL3).HasMaxLength(40);
            entity.Property(e => e.DetailCodeL4).HasMaxLength(40);
            entity.Property(e => e.DetailCodeL5).HasMaxLength(40);
            entity.Property(e => e.DetailValueL1).HasMaxLength(255);
            entity.Property(e => e.DetailValueL2).HasMaxLength(255);
            entity.Property(e => e.DetailValueL3).HasMaxLength(255);
            entity.Property(e => e.DetailValueL4).HasMaxLength(255);
            entity.Property(e => e.DetailValueL5).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<consumerdb_MasterHeader>(entity =>
        {
            entity.ToTable("consumerdb_MasterHeader");

            entity.Property(e => e.MasterCode).HasMaxLength(40);
            entity.Property(e => e.MasterName).HasMaxLength(255);
            entity.Property(e => e.MasterNameUnSign).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Type).HasMaxLength(10);
        });

        modelBuilder.Entity<consumerdb_PaymentTransaction>(entity =>
        {
            entity.ToTable("consumerdb_PaymentTransaction");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_PaymentTransaction_TenantId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PaymentMethod).HasMaxLength(10);
            entity.Property(e => e.SalesInvoiceCode).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_Product>(entity =>
        {
            entity.ToTable("consumerdb_Product");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_Product_TenantId");

            entity.HasIndex(e => e.ProductCode, "missing_index_25");

            entity.HasIndex(e => new { e.IsNew, e.IsFeature }, "missing_index_33");

            entity.HasIndex(e => e.IsDeleted, "missing_index_430");

            entity.Property(e => e.BackupProductName1).HasMaxLength(250);
            entity.Property(e => e.BackupProductName1UnSign).HasMaxLength(250);
            entity.Property(e => e.HierarchyL1).HasMaxLength(40);
            entity.Property(e => e.HierarchyL2).HasMaxLength(40);
            entity.Property(e => e.HierarchyL3).HasMaxLength(40);
            entity.Property(e => e.HierarchyL4).HasMaxLength(40);
            entity.Property(e => e.HierarchyL5).HasMaxLength(40);
            entity.Property(e => e.NewPrice).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.OldPrice).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.ProductCode).HasMaxLength(40);
            entity.Property(e => e.ProductName1).HasMaxLength(255);
            entity.Property(e => e.ProductName1UnSign).HasMaxLength(255);
            entity.Property(e => e.ProductName2).HasMaxLength(255);
            entity.Property(e => e.ProductName2UnSign).HasMaxLength(255);
            entity.Property(e => e.ReferenceCode).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Tag).HasMaxLength(255);
            entity.Property(e => e.UOMCode).HasMaxLength(255);
        });

        modelBuilder.Entity<consumerdb_QATicket>(entity =>
        {
            entity.ToTable("consumerdb_QATicket");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_QATicket_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.MemberNameUnsign).HasMaxLength(255);
            entity.Property(e => e.TicketCode).HasMaxLength(40);
            entity.Property(e => e.Type).HasMaxLength(20);
        });

        modelBuilder.Entity<consumerdb_RatingTicket>(entity =>
        {
            entity.ToTable("consumerdb_RatingTicket");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_RatingTicket_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberMobileNumber).HasMaxLength(20);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.OrderAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.OrderCode).HasMaxLength(40);
            entity.Property(e => e.Point).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Rating).HasColumnType("decimal(2, 1)");
            entity.Property(e => e.TicketCode).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_RelatedProduct>(entity =>
        {
            entity.ToTable("consumerdb_RelatedProduct");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_RelatedProduct_TenantId");
        });

        modelBuilder.Entity<consumerdb_SalesInvoiceDetail>(entity =>
        {
            entity.ToTable("consumerdb_SalesInvoiceDetail");

            entity.HasIndex(e => e.MemberCode, "IX_consumerdb_SalesInvoiceDetail_MemberCode");

            entity.HasIndex(e => e.SalesInvoiceCode, "IX_consumerdb_SalesInvoiceDetail_SalesInvoiceCode");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_SalesInvoiceDetail_TenantId");

            entity.Property(e => e.Amount).HasColumnType("decimal(21, 3)");
            entity.Property(e => e.BrandCode).HasMaxLength(40);
            entity.Property(e => e.CategoryCode).HasMaxLength(40);
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.DeptCode).HasMaxLength(40);
            entity.Property(e => e.Discount).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.DivCode).HasMaxLength(40);
            entity.Property(e => e.ItemCode).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Quantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.SalesInvoiceCode).HasMaxLength(40);
            entity.Property(e => e.Sellingprice).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.TerminalNo).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_SalesInvoiceHeader>(entity =>
        {
            entity.ToTable("consumerdb_SalesInvoiceHeader");

            entity.HasIndex(e => e.MemberCode, "IX_consumerdb_SalesInvoiceHeader_MemberCode");

            entity.HasIndex(e => e.SalesInvoiceCode, "IX_consumerdb_SalesInvoiceHeader_SalesInvoiceCode");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_SalesInvoiceHeader_TenantId");

            entity.Property(e => e.Allowance).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Point).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.SalesInvoiceCode).HasMaxLength(40);
            entity.Property(e => e.TerminalNo).HasMaxLength(40);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.TransactionType).HasMaxLength(50);
        });

        modelBuilder.Entity<consumerdb_SurveySetting>(entity =>
        {
            entity.ToTable("consumerdb_SurveySetting");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_SurveySetting_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.SurveyMonkeyCode).HasMaxLength(50);
            entity.Property(e => e.SurveyName).HasMaxLength(255);
            entity.Property(e => e.SurveyNameUnsign).HasMaxLength(255);
        });

        modelBuilder.Entity<consumerdb_SurveyTicketDetail>(entity =>
        {
            entity.ToTable("consumerdb_SurveyTicketDetail");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_SurveyTicketDetail_TenantId");

            entity.Property(e => e.AnswerID).HasMaxLength(40);
            entity.Property(e => e.QuestionCode).HasMaxLength(40);
            entity.Property(e => e.SurveyTransactionCode).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_SurveyTicketHeader>(entity =>
        {
            entity.ToTable("consumerdb_SurveyTicketHeader");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_SurveyTicketHeader_TenantId");

            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.SurveyMonkeyCode).HasMaxLength(255);
            entity.Property(e => e.SurveyTransactionCode).HasMaxLength(40);
            entity.Property(e => e.SurveyUser).HasMaxLength(40);
        });

        modelBuilder.Entity<consumerdb_TargetAudienceDetail>(entity =>
        {
            entity.ToTable("consumerdb_TargetAudienceDetail");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_TargetAudienceDetail_TenantId");

            entity.Property(e => e.ConditionName).HasMaxLength(40);
            entity.Property(e => e.ConditionType).HasMaxLength(20);
            entity.Property(e => e.Operator).HasMaxLength(50);
            entity.Property(e => e.ValueFromNumber).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ValueToNumber).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<consumerdb_TargetAudienceHeader>(entity =>
        {
            entity.ToTable("consumerdb_TargetAudienceHeader");

            entity.Property(e => e.ConditionTOPSorting).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.NumberOfMember).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.QuantityTOPGroup).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ScheduleTime).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
            entity.Property(e => e.TargetAudienceNameUnsign).HasMaxLength(255);
        });

        modelBuilder.Entity<consumerdb_TargetAudienceUser>(entity =>
        {
            entity.ToTable("consumerdb_TargetAudienceUser");

            entity.HasIndex(e => e.MemberCode, "missing_index_5");

            entity.HasIndex(e => e.TargetAudienceID, "missing_index_910");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<consumerdb_UserLogin>(entity =>
        {
            entity.ToTable("consumerdb_UserLogin");

            entity.HasIndex(e => e.TenantId, "IX_consumerdb_UserLogin_TenantId");

            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.GoogleID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(40);
        });

        modelBuilder.Entity<gamification_ClaimMission>(entity =>
        {
            entity.HasKey(e => new { e.MemberCode, e.MissionCode });

            entity.ToTable("gamification_ClaimMission");

            entity.HasIndex(e => e.TenantId, "IX_gamification_ClaimMission_TenantId");

            entity.HasIndex(e => e.TransactionCode, "IX_gamification_ClaimMission_TransactionCode");
        });

        modelBuilder.Entity<gamification_EgiftGame>(entity =>
        {
            entity.ToTable("gamification_EgiftGame");

            entity.HasIndex(e => e.TenantId, "IX_gamification_EgiftGame_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.RewardCode).HasMaxLength(40);
            entity.Property(e => e.SerialCode).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UsedStatus).HasMaxLength(20);
        });

        modelBuilder.Entity<gamification_GameInfo>(entity =>
        {
            entity.ToTable("gamification_GameInfo");

            entity.HasIndex(e => e.TenantId, "IX_gamification_GameInfo_TenantId");

            entity.Property(e => e.ActionFilter).HasMaxLength(255);
            entity.Property(e => e.BackgroundImage).HasMaxLength(255);
            entity.Property(e => e.Event).HasMaxLength(40);
            entity.Property(e => e.GameCode).HasMaxLength(40);
            entity.Property(e => e.GameNameEN).HasMaxLength(255);
            entity.Property(e => e.GameNameVN).HasMaxLength(255);
            entity.Property(e => e.GameRuleImage).HasMaxLength(255);
            entity.Property(e => e.GameType).HasMaxLength(255);
            entity.Property(e => e.MaxRewardPerPlayer).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
            entity.Property(e => e.TimeToExpiredTicket).HasColumnType("decimal(12, 3)");
        });

        modelBuilder.Entity<gamification_GamePlayHistory>(entity =>
        {
            entity.ToTable("gamification_GamePlayHistory");

            entity.HasIndex(e => e.TenantId, "IX_gamification_GamePlayHistory_TenantId");

            entity.Property(e => e.GameCode).HasMaxLength(40);
            entity.Property(e => e.PlayerCode).HasMaxLength(40);
            entity.Property(e => e.RewardCode).HasMaxLength(40);
            entity.Property(e => e.RewardQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.TicketCode).HasMaxLength(40);
        });

        modelBuilder.Entity<gamification_GameReward>(entity =>
        {
            entity.ToTable("gamification_GameReward");

            entity.HasIndex(e => e.TenantId, "IX_gamification_GameReward_TenantId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Budget).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.GameCode).HasMaxLength(40);
            entity.Property(e => e.ImageLink).HasMaxLength(255);
            entity.Property(e => e.ItemCode).HasMaxLength(255);
            entity.Property(e => e.MaxPerPlayer).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Order).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RewardCode).HasMaxLength(40);
            entity.Property(e => e.RewardNameEN).HasMaxLength(255);
            entity.Property(e => e.RewardNameVN).HasMaxLength(255);
            entity.Property(e => e.RewardPartner).HasMaxLength(255);
            entity.Property(e => e.RewardType).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UsedBudget).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.VendorCode).HasMaxLength(40);
            entity.Property(e => e.WeightRatio).HasColumnType("decimal(12, 3)");
        });

        modelBuilder.Entity<gamification_GameTargetAudience>(entity =>
        {
            entity.ToTable("gamification_GameTargetAudience");

            entity.HasIndex(e => e.TenantId, "IX_gamification_GameTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<gamification_GameTargetAudienceDetail>(entity =>
        {
            entity.ToTable("gamification_GameTargetAudienceDetail");

            entity.HasIndex(e => e.TenantId, "IX_gamification_GameTargetAudienceDetail_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<gamification_JoinQuest>(entity =>
        {
            entity.HasKey(e => new { e.MemberCode, e.QuestCode });

            entity.ToTable("gamification_JoinQuest");

            entity.HasIndex(e => e.TenantId, "IX_gamification_JoinQuest_TenantId");
        });

        modelBuilder.Entity<gamification_Mission>(entity =>
        {
            entity.ToTable("gamification_Mission");

            entity.HasIndex(e => e.Code, "IX_gamification_Mission_Code");

            entity.HasIndex(e => e.QuestId, "IX_gamification_Mission_QuestId");

            entity.HasIndex(e => e.TenantId, "IX_gamification_Mission_TenantId");

            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.QuestCode).HasMaxLength(80);
            entity.Property(e => e.Status).HasMaxLength(2);
            entity.Property(e => e.Target).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Quest).WithMany(p => p.gamification_Missions).HasForeignKey(d => d.QuestId);
        });

        modelBuilder.Entity<gamification_PlayerTicket>(entity =>
        {
            entity.ToTable("gamification_PlayerTicket");

            entity.HasIndex(e => e.TenantId, "IX_gamification_PlayerTicket_TenantId");

            entity.Property(e => e.GameCode).HasMaxLength(255);
            entity.Property(e => e.PlayerCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<gamification_Quest>(entity =>
        {
            entity.ToTable("gamification_Quest");

            entity.HasIndex(e => e.Code, "IX_gamification_Quest_Code");

            entity.HasIndex(e => e.TenantId, "IX_gamification_Quest_TenantId");

            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Rewarding).HasMaxLength(80);
            entity.Property(e => e.Status).HasMaxLength(2);
            entity.Property(e => e.Tag).HasMaxLength(80);
        });

        modelBuilder.Entity<gamification_QuestGroup>(entity =>
        {
            entity.ToTable("gamification_QuestGroup");

            entity.HasIndex(e => e.Code, "IX_gamification_QuestGroup_Code");

            entity.HasIndex(e => e.TenantId, "IX_gamification_QuestGroup_TenantId");

            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(2);
        });

        modelBuilder.Entity<gamification_QuestGroupDetail>(entity =>
        {
            entity.HasKey(e => new { e.QuestGroupId, e.QuestId });

            entity.ToTable("gamification_QuestGroupDetail");

            entity.HasIndex(e => e.QuestId, "IX_gamification_QuestGroupDetail_QuestId");

            entity.HasIndex(e => e.TenantId, "IX_gamification_QuestGroupDetail_TenantId");

            entity.HasOne(d => d.QuestGroup).WithMany(p => p.gamification_QuestGroupDetails).HasForeignKey(d => d.QuestGroupId);

            entity.HasOne(d => d.Quest).WithMany(p => p.gamification_QuestGroupDetails).HasForeignKey(d => d.QuestId);
        });

        modelBuilder.Entity<gamification_TransferTransaction>(entity =>
        {
            entity.ToTable("gamification_TransferTransaction");

            entity.HasIndex(e => new { e.TenantId, e.FromMemberCode }, "IX_gamification_TransferTransaction_TenantId_FromMemberCode");

            entity.Property(e => e.Value).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<gift_GiftCampaign>(entity =>
        {
            entity.ToTable("gift_GiftCampaign");

            entity.HasIndex(e => e.TenantId, "IX_gift_GiftCampaign_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Cron).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.GiftMasterCode).HasMaxLength(40);
            entity.Property(e => e.GiftMasterName).HasMaxLength(50);
            entity.Property(e => e.GiftMasterValue).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.NameUnsign).HasMaxLength(50);
            entity.Property(e => e.PublisherCode).HasMaxLength(40);
            entity.Property(e => e.Quantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.QuantityAllocated).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RemainingQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
        });

        modelBuilder.Entity<gift_GiftCampaignTargetAudience>(entity =>
        {
            entity.ToTable("gift_GiftCampaignTargetAudience");

            entity.HasIndex(e => e.TenantId, "IX_gift_GiftCampaignTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<gift_GiftCampaignTargetAudienceDetail>(entity =>
        {
            entity.ToTable("gift_GiftCampaignTargetAudienceDetail");

            entity.HasIndex(e => e.TenantId, "IX_gift_GiftCampaignTargetAudienceDetail_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<gift_GiftMaster>(entity =>
        {
            entity.ToTable("gift_GiftMaster");

            entity.HasIndex(e => e.TenantId, "IX_gift_GiftMaster_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnsign).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ProductType).HasMaxLength(20);
            entity.Property(e => e.Publisher).HasMaxLength(20);
            entity.Property(e => e.Quantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<gift_GiftTransaction>(entity =>
        {
            entity.ToTable("gift_GiftTransaction");

            entity.HasIndex(e => e.TenantId, "IX_gift_GiftTransaction_TenantId");

            entity.Property(e => e.GiftCampaignCode).HasMaxLength(40);
            entity.Property(e => e.GiftCode).HasMaxLength(40);
            entity.Property(e => e.GiftMasterCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.OutletName).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TransactionID).HasMaxLength(40);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<gift_UnavailableGift>(entity =>
        {
            entity.ToTable("gift_UnavailableGift");

            entity.HasIndex(e => e.TenantId, "IX_gift_UnavailableGift_TenantId");

            entity.Property(e => e.GiftCampaignCode).HasMaxLength(40);
            entity.Property(e => e.GiftCode).HasMaxLength(40);
            entity.Property(e => e.GiftMasterCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.OutletName).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TransactionID).HasMaxLength(40);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<log_sp_GetFileExcelSummaryProduct_Export>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("log_sp_GetFileExcelSummaryProduct_Export");

            entity.Property(e => e.Params).HasMaxLength(255);
        });

        modelBuilder.Entity<notification_AppPushTransaction>(entity =>
        {
            entity.ToTable("notification_AppPushTransaction");

            entity.HasIndex(e => new { e.Receiver, e.Title, e.Status, e.CreationTime }, "missing_index_119");

            entity.HasIndex(e => new { e.Receiver, e.Status }, "missing_index_15");

            entity.HasIndex(e => e.Receiver, "missing_index_699");

            entity.Property(e => e.Receiver).HasMaxLength(40);
            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.Sender).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<notification_Channel>(entity =>
        {
            entity.ToTable("notification_Channel");

            entity.HasIndex(e => e.TenantId, "IX_notification_Channel_TenantId");

            entity.Property(e => e.ChannelCode).HasMaxLength(40);
            entity.Property(e => e.ChannelDescription).HasMaxLength(255);
            entity.Property(e => e.ChannelType).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<notification_ChannelConfig>(entity =>
        {
            entity.ToTable("notification_ChannelConfig");

            entity.HasIndex(e => e.ChannelId, "IX_notification_ChannelConfig_ChannelId");

            entity.HasIndex(e => e.TenantId, "IX_notification_ChannelConfig_TenantId");

            entity.Property(e => e.ChannelCode).HasMaxLength(40);
            entity.Property(e => e.ChannelType).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Channel).WithMany(p => p.notification_ChannelConfigs).HasForeignKey(d => d.ChannelId);
        });

        modelBuilder.Entity<notification_Log>(entity =>
        {
            entity.ToTable("notification_Log");

            entity.Property(e => e.ChannelCode).HasMaxLength(40);
            entity.Property(e => e.ChannelMemberID).HasMaxLength(1000);
            entity.Property(e => e.ChannelTransactionID).HasMaxLength(40);
            entity.Property(e => e.Receiver).HasMaxLength(40);
            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.Sender).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.TriggerBy).HasMaxLength(40);
            entity.Property(e => e.TriggerName).HasMaxLength(40);
            entity.Property(e => e.Type).HasMaxLength(10);
        });

        modelBuilder.Entity<notification_NotificationUser>(entity =>
        {
            entity.ToTable("notification_NotificationUser");

            entity.HasIndex(e => e.TenantId, "IX_notification_NotificationUser_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(10);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.MemberNameUnsign).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<notification_Template>(entity =>
        {
            entity.ToTable("notification_Template");

            entity.HasIndex(e => e.TenantId, "IX_notification_Template_TenantId");

            entity.Property(e => e.ChannelCode).HasMaxLength(40);
            entity.Property(e => e.Sender).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TemplateName).HasMaxLength(255);
            entity.Property(e => e.TemplateNameUnSign).HasMaxLength(255);
            entity.Property(e => e.TitleEN).HasMaxLength(255);
            entity.Property(e => e.TitleVN).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(10);
        });

        modelBuilder.Entity<point_Action>(entity =>
        {
            entity.ToTable("point_Action");

            entity.HasIndex(e => e.Code, "IX_point_Action_Code");

            entity.HasIndex(e => e.TenantId, "IX_point_Action_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_ActionRuleSetting>(entity =>
        {
            entity.ToTable("point_ActionRuleSetting");

            entity.HasIndex(e => e.ActionId, "IX_point_ActionRuleSetting_ActionId");

            entity.HasIndex(e => e.CampaignId, "IX_point_ActionRuleSetting_CampaignId");

            entity.HasIndex(e => e.Code, "IX_point_ActionRuleSetting_Code").IsUnique();

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_ActionRuleSetting_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_ActionRuleSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EndTime).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.StartTime).HasMaxLength(255);
            entity.Property(e => e.TimeZone).HasMaxLength(255);

            entity.HasOne(d => d.Action).WithMany(p => p.point_ActionRuleSettings).HasForeignKey(d => d.ActionId);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_ActionRuleSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_ActionRuleSettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_ActionTransaction>(entity =>
        {
            entity.ToTable("point_ActionTransaction");

            entity.HasIndex(e => e.ActionCode, "IX_point_ActionTransaction_ActionCode");

            entity.HasIndex(e => e.ActionId, "IX_point_ActionTransaction_ActionId");

            entity.HasIndex(e => e.MemberCode, "IX_point_ActionTransaction_MemberCode");

            entity.HasIndex(e => e.MemberId, "IX_point_ActionTransaction_MemberId");

            entity.HasIndex(e => e.TenantId, "IX_point_ActionTransaction_TenantId");

            entity.HasIndex(e => e.TransactionCode, "IX_point_ActionTransaction_TransactionCode");

            entity.HasIndex(e => e.TransactionId1, "IX_point_ActionTransaction_TransactionId1");

            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TransactionCode).HasMaxLength(255);

            entity.HasOne(d => d.Action).WithMany(p => p.point_ActionTransactions).HasForeignKey(d => d.ActionId);

            entity.HasOne(d => d.Member).WithMany(p => p.point_ActionTransactions).HasForeignKey(d => d.MemberId);

            entity.HasOne(d => d.TransactionId1Navigation).WithMany(p => p.point_ActionTransactions).HasForeignKey(d => d.TransactionId1);
        });

        modelBuilder.Entity<point_ActiveMemberByMonth>(entity =>
        {
            entity.ToTable("point_ActiveMemberByMonth");

            entity.HasIndex(e => e.TenantId, "IX_point_ActiveMemberByMonth_TenantId");
        });

        modelBuilder.Entity<point_ActiveMemberYearToDate>(entity =>
        {
            entity.ToTable("point_ActiveMemberYearToDate");

            entity.HasIndex(e => e.TenantId, "IX_point_ActiveMemberYearToDate_TenantId");
        });

        modelBuilder.Entity<point_AdjustmentFileStatus>(entity =>
        {
            entity.ToTable("point_AdjustmentFileStatus");

            entity.HasIndex(e => e.TenantId, "IX_point_AdjustmentFileStatus_TenantId");

            entity.Property(e => e.Type).HasMaxLength(20);
        });

        modelBuilder.Entity<point_BaseSetting>(entity =>
        {
            entity.ToTable("point_BaseSetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_BaseSetting_CampaignId");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_BaseSetting_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_BaseSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_BaseSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_BaseSettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_ButtonInteractionOverview>(entity =>
        {
            entity.ToTable("point_ButtonInteractionOverview");

            entity.HasIndex(e => e.TenantId, "IX_point_ButtonInteractionOverview_TenantId");

            entity.Property(e => e.ButtonEvent).HasMaxLength(100);
            entity.Property(e => e.TotalCountInteraction).HasColumnType("decimal(10, 0)");
        });

        modelBuilder.Entity<point_Campaign>(entity =>
        {
            entity.ToTable("point_Campaign");

            entity.Property(e => e.CampaignType).HasMaxLength(40);
            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EstimatedBudget).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EstimatedMembers).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EstimatedRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_CampaignOverview>(entity =>
        {
            entity.ToTable("point_CampaignOverview");

            entity.HasIndex(e => e.TenantId, "IX_point_CampaignOverview_TenantId");

            entity.Property(e => e.Revenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalMember).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_CampaignPerformanceOverview>(entity =>
        {
            entity.ToTable("point_CampaignPerformanceOverview");

            entity.HasIndex(e => e.TenantId, "IX_point_CampaignPerformanceOverview_TenantId");

            entity.Property(e => e.NumberOfFail).HasColumnType("decimal(10, 0)");
            entity.Property(e => e.NumberOfReceived).HasColumnType("decimal(10, 0)");
            entity.Property(e => e.NumberOfSeen).HasColumnType("decimal(10, 0)");
            entity.Property(e => e.NumberOfSent).HasColumnType("decimal(10, 0)");
        });

        modelBuilder.Entity<point_ChannelType>(entity =>
        {
            entity.ToTable("point_ChannelType");

            entity.HasIndex(e => e.TenantId, "IX_point_ChannelType_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Class>(entity =>
        {
            entity.ToTable("point_Class");

            entity.HasIndex(e => e.TenantId, "IX_point_Class_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_CoinBaseline>(entity =>
        {
            entity.ToTable("point_CoinBaseline");

            entity.HasIndex(e => e.TenantId, "IX_point_CoinBaseline_TenantId");

            entity.Property(e => e.CoinAvailable).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CoinGranted).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CoinRedeemed).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MemberCode).HasMaxLength(255);
        });

        modelBuilder.Entity<point_CoinExpirationSetting>(entity =>
        {
            entity.ToTable("point_CoinExpirationSetting");

            entity.HasIndex(e => e.TenantId, "IX_point_CoinExpirationSetting_TenantId");

            entity.Property(e => e.CalculationType).HasMaxLength(20);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(10);
            entity.Property(e => e.ValidCoinType).HasMaxLength(20);
        });

        modelBuilder.Entity<point_CoinOverview>(entity =>
        {
            entity.ToTable("point_CoinOverview");

            entity.HasIndex(e => e.TenantId, "IX_point_CoinOverview_TenantId");

            entity.Property(e => e.CoinGrant).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CoinRedeem).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ExpiredCoin).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_CoinUsageHistory>(entity =>
        {
            entity.ToTable("point_CoinUsageHistory");

            entity.HasIndex(e => e.TenantId, "IX_point_CoinUsageHistory_TenantId");

            entity.Property(e => e.CoinUsed).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.LastCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TransactionCode).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Cost>(entity =>
        {
            entity.ToTable("point_Cost");

            entity.HasIndex(e => e.TenantId, "IX_point_Cost_TenantId");

            entity.Property(e => e.CoinAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EstimateCost).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_CusLevelGEO>(entity =>
        {
            entity.ToTable("point_CusLevelGEO");

            entity.HasIndex(e => e.CUST_CD, "IX_point_CusLevelGEO_CUST_CD");

            entity.HasIndex(e => e.TenantId, "IX_point_CusLevelGEO_TenantId");

            entity.Property(e => e.CUST_CD).HasMaxLength(255);
            entity.Property(e => e.Name_Level_1).HasMaxLength(255);
            entity.Property(e => e.Name_Level_2).HasMaxLength(255);
            entity.Property(e => e.Name_Level_3).HasMaxLength(255);
            entity.Property(e => e.Name_Level_4).HasMaxLength(255);
            entity.Property(e => e.Name_Level_5).HasMaxLength(255);
            entity.Property(e => e.Name_Level_6).HasMaxLength(255);
            entity.Property(e => e.Name_Level_7).HasMaxLength(255);
            entity.Property(e => e.Name_Level_8).HasMaxLength(255);
            entity.Property(e => e.SlsRegion_Level_1).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_2).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_3).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_4).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_5).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_6).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_7).HasMaxLength(50);
            entity.Property(e => e.SlsRegion_Level_8).HasMaxLength(50);
        });

        modelBuilder.Entity<point_Deparment>(entity =>
        {
            entity.ToTable("point_Deparment");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Distributor>(entity =>
        {
            entity.ToTable("point_Distributor");

            entity.HasIndex(e => e.TenantId, "IX_point_Distributor_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_EGift>(entity =>
        {
            entity.ToTable("point_EGift");

            entity.HasIndex(e => e.GiftId, "IX_point_EGift_GiftId");

            entity.HasIndex(e => e.TenantId, "IX_point_EGift_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.GiftCode).HasMaxLength(40);
            entity.Property(e => e.SerialCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);
            entity.Property(e => e.Type).HasMaxLength(40);
            entity.Property(e => e.UsedStatus).HasMaxLength(255);

            entity.HasOne(d => d.Gift).WithMany(p => p.point_EGifts).HasForeignKey(d => d.GiftId);
        });

        modelBuilder.Entity<point_EventSetting>(entity =>
        {
            entity.ToTable("point_EventSetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_EventSetting_CampaignId");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_EventSetting_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_EventSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TimeZone).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_EventSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_EventSettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_EventSettingAmount>(entity =>
        {
            entity.ToTable("point_EventSettingAmount");

            entity.HasIndex(e => e.EventSettingId, "IX_point_EventSettingAmount_EventSettingId");

            entity.HasIndex(e => e.TenantId, "IX_point_EventSettingAmount_TenantId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.EventSetting).WithMany(p => p.point_EventSettingAmounts).HasForeignKey(d => d.EventSettingId);
        });

        modelBuilder.Entity<point_EventSubscriptionDetail>(entity =>
        {
            entity.ToTable("point_EventSubscriptionDetail");

            entity.HasIndex(e => e.TenantId, "IX_point_EventSubscriptionDetail_TenantId");

            entity.Property(e => e.EventTemplateGroup).HasMaxLength(100);
            entity.Property(e => e.EventTemplateID).HasMaxLength(450);
        });

        modelBuilder.Entity<point_EventSubscriptionHeader>(entity =>
        {
            entity.ToTable("point_EventSubscriptionHeader");

            entity.HasIndex(e => e.SettingParamId, "IX_point_EventSubscriptionHeader_SettingParamId");

            entity.HasIndex(e => e.TenantId, "IX_point_EventSubscriptionHeader_TenantId")
                .IsUnique()
                .HasFilter("([TenantId] IS NOT NULL)");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.SecretKey).HasMaxLength(100);
            entity.Property(e => e.URL).HasMaxLength(255);

            entity.HasOne(d => d.SettingParam).WithMany(p => p.point_EventSubscriptionHeaders).HasForeignKey(d => d.SettingParamId);
        });

        modelBuilder.Entity<point_FormulaSetting>(entity =>
        {
            entity.ToTable("point_FormulaSetting");

            entity.HasIndex(e => e.TenantId, "IX_point_FormulaSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.DefaultBaseCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultBasePoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultEventCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultEventPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultProductCategoryCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultProductCategoryPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultProductCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultProductPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultRankCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultRankPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultReturnBaseCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultReturnBasePoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultSpecialCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultSpecialPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Gift>(entity =>
        {
            entity.ToTable("point_Gift");

            entity.HasIndex(e => e.GiftGroupId, "IX_point_Gift_GiftGroupId");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_Gift_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_Gift_TenantId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.FullGiftCategoryCode).HasMaxLength(512);
            entity.Property(e => e.GiftType).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Producer).HasMaxLength(255);
            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.RemainingQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RequiredCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(1);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
            entity.Property(e => e.TotalQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UsedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Vendor).HasMaxLength(255);

            entity.HasOne(d => d.GiftGroup).WithMany(p => p.point_Gifts).HasForeignKey(d => d.GiftGroupId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_Gifts).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_GiftCategory>(entity =>
        {
            entity.ToTable("point_GiftCategory");

            entity.HasIndex(e => e.ParentId, "IX_point_GiftCategory_ParentId");

            entity.HasIndex(e => e.TenantId, "IX_point_GiftCategory_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(40);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);
        });

        modelBuilder.Entity<point_GiftGroup>(entity =>
        {
            entity.ToTable("point_GiftGroup");

            entity.HasIndex(e => e.TenantId, "IX_point_GiftGroup_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);
        });

        modelBuilder.Entity<point_GiftGroupDetail>(entity =>
        {
            entity.ToTable("point_GiftGroupDetail");

            entity.HasIndex(e => e.GiftGroupId, "IX_point_GiftGroupDetail_GiftGroupId");

            entity.HasIndex(e => e.GiftId, "IX_point_GiftGroupDetail_GiftId");

            entity.HasIndex(e => e.TenantId, "IX_point_GiftGroupDetail_TenantId");

            entity.Property(e => e.GiftCode).HasMaxLength(40);
            entity.Property(e => e.GiftGroupCode).HasMaxLength(40);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);

            entity.HasOne(d => d.GiftGroup).WithMany(p => p.point_GiftGroupDetails).HasForeignKey(d => d.GiftGroupId);

            entity.HasOne(d => d.Gift).WithMany(p => p.point_GiftGroupDetails).HasForeignKey(d => d.GiftId);
        });

        modelBuilder.Entity<point_GiftRedeemLog>(entity =>
        {
            entity.ToTable("point_GiftRedeemLog");

            entity.Property(e => e.GiftCode).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.TransactionCode).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(255);
        });

        modelBuilder.Entity<point_GiftRedeemTransaction>(entity =>
        {
            entity.ToTable("point_GiftRedeemTransaction");

            entity.HasIndex(e => e.GiftId, "IX_point_GiftRedeemTransaction_GiftId");

            entity.HasIndex(e => e.MemberId, "IX_point_GiftRedeemTransaction_MemberId");

            entity.HasIndex(e => e.TenantId, "IX_point_GiftRedeemTransaction_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EGiftCode).HasMaxLength(1000);
            entity.Property(e => e.EGiftStatus).HasMaxLength(40);
            entity.Property(e => e.GiftCode).HasMaxLength(40);
            entity.Property(e => e.GiftName).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(40);

            entity.HasOne(d => d.Gift).WithMany(p => p.point_GiftRedeemTransactions).HasForeignKey(d => d.GiftId);

            entity.HasOne(d => d.Member).WithMany(p => p.point_GiftRedeemTransactions).HasForeignKey(d => d.MemberId);
        });

        modelBuilder.Entity<point_GiftTargetAudience>(entity =>
        {
            entity.ToTable("point_GiftTargetAudience");

            entity.HasIndex(e => e.TenantId, "IX_point_GiftTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<point_GiftTargetAudienceDetail>(entity =>
        {
            entity.ToTable("point_GiftTargetAudienceDetail");

            entity.HasIndex(e => e.TenantId, "IX_point_GiftTargetAudienceDetail_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<point_ImageLink>(entity =>
        {
            entity.ToTable("point_ImageLink");

            entity.HasIndex(e => e.TenantId, "IX_point_ImageLink_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.FullLink).HasMaxLength(512);
            entity.Property(e => e.Link).HasMaxLength(512);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(40);
        });

        modelBuilder.Entity<point_InteractiveTimeRange>(entity =>
        {
            entity.ToTable("point_InteractiveTimeRange");

            entity.HasIndex(e => e.TenantId, "IX_point_InteractiveTimeRange_TenantId");

            entity.Property(e => e.TimeRange).HasMaxLength(100);
            entity.Property(e => e.TotalCountInteraction).HasColumnType("decimal(10, 0)");
        });

        modelBuilder.Entity<point_Member>(entity =>
        {
            entity.ToTable("point_Member");

            entity.HasIndex(e => e.MemberCode, "IX_point_Member_MemberCode").IsUnique();

            entity.HasIndex(e => e.MemberLoyaltyInfoId, "IX_point_Member_MemberLoyaltyInfoId");

            entity.Property(e => e.Cards).HasMaxLength(255);
            entity.Property(e => e.ChannelType).HasMaxLength(255);
            entity.Property(e => e.ContractCode).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.FullChannelTypeCode).HasMaxLength(1000);
            entity.Property(e => e.FullMemberTypeCode).HasMaxLength(1000);
            entity.Property(e => e.FullRegionCode).HasMaxLength(1000);
            entity.Property(e => e.Gender).HasMaxLength(255);
            entity.Property(e => e.IdCard).HasMaxLength(30);
            entity.Property(e => e.LastName).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(500);
            entity.Property(e => e.MemberTypeCode).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(255);
            entity.Property(e => e.RankTypeCode).HasMaxLength(255);
            entity.Property(e => e.ReferenceInfo).HasMaxLength(2000);
            entity.Property(e => e.ReferralCode).HasMaxLength(500);
            entity.Property(e => e.RegionCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);

            entity.HasOne(d => d.MemberLoyaltyInfo).WithMany(p => p.point_Members).HasForeignKey(d => d.MemberLoyaltyInfoId);
        });

        modelBuilder.Entity<point_MemberActivityRule>(entity =>
        {
            entity.ToTable("point_MemberActivityRule");

            entity.HasIndex(e => new { e.MemberStatus, e.Type, e.TenantId }, "IX_point_MemberActivityRule_MemberStatus_Type_TenantId")
                .IsUnique()
                .HasFilter("([MemberStatus] IS NOT NULL AND [Type] IS NOT NULL AND [TenantId] IS NOT NULL)");

            entity.HasIndex(e => e.TenantId, "IX_point_MemberActivityRule_TenantId");

            entity.Property(e => e.MemberStatus).HasMaxLength(1);
            entity.Property(e => e.Type).HasMaxLength(255);
        });

        modelBuilder.Entity<point_MemberLoyaltyInfo>(entity =>
        {
            entity.ToTable("point_MemberLoyaltyInfo");

            entity.HasIndex(e => e.RankId, "IX_point_MemberLoyaltyInfo_RankId");

            entity.HasIndex(e => e.MemberCode, "missing_index_13");

            entity.HasIndex(e => new { e.MemberCode, e.DepartmentLevel1, e.SaleType }, "missing_index_23");

            entity.HasIndex(e => e.SaleType, "missing_index_381");

            entity.HasIndex(e => e.SaleType, "missing_index_384");

            entity.HasIndex(e => new { e.SaleType, e.DepartmentLevel1 }, "missing_index_386");

            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DepartmentLevel1).HasMaxLength(95);
            entity.Property(e => e.ExpiringCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointToKeepRank).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointToNextTempRank).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleType)
                .HasMaxLength(40)
                .HasDefaultValue("");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TempPoint).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Rank).WithMany(p => p.point_MemberLoyaltyInfoRanks).HasForeignKey(d => d.RankId);

            entity.HasOne(d => d.TempRank).WithMany(p => p.point_MemberLoyaltyInfoTempRanks).HasForeignKey(d => d.TempRankId);
        });

        modelBuilder.Entity<point_MemberRankOverview>(entity =>
        {
            entity.ToTable("point_MemberRankOverview");

            entity.HasIndex(e => e.TenantId, "IX_point_MemberRankOverview_TenantId");

            entity.Property(e => e.ExpiringCoin).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_MemberType>(entity =>
        {
            entity.ToTable("point_MemberType");

            entity.HasIndex(e => e.TenantId, "IX_point_MemberType_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Member_arch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("point_Member_arch");

            entity.Property(e => e.Cards).HasMaxLength(255);
            entity.Property(e => e.ChannelType).HasMaxLength(255);
            entity.Property(e => e.ContractCode).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.FullChannelTypeCode).HasMaxLength(1000);
            entity.Property(e => e.FullMemberTypeCode).HasMaxLength(1000);
            entity.Property(e => e.FullRegionCode).HasMaxLength(1000);
            entity.Property(e => e.Gender).HasMaxLength(255);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.IdCard).HasMaxLength(30);
            entity.Property(e => e.LastName).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(500);
            entity.Property(e => e.MemberTypeCode).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(255);
            entity.Property(e => e.RankTypeCode).HasMaxLength(255);
            entity.Property(e => e.ReferenceInfo).HasMaxLength(2000);
            entity.Property(e => e.ReferralCode).HasMaxLength(500);
            entity.Property(e => e.RegionCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);
        });

        modelBuilder.Entity<point_NonPurchaseSetting>(entity =>
        {
            entity.ToTable("point_NonPurchaseSetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_NonPurchaseSetting_CampaignId");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_NonPurchaseSetting_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_NonPurchaseSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TimeZone).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_NonPurchaseSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_NonPurchaseSettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_NumberRoundingSetting>(entity =>
        {
            entity.ToTable("point_NumberRoundingSetting");

            entity.HasIndex(e => e.TenantId, "IX_point_NumberRoundingSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_OrderMappingSM>(entity =>
        {
            entity.ToTable("point_OrderMappingSM");

            entity.HasIndex(e => new { e.OrderCode, e.SMCode }, "IX_point_OrderMappingSM_OrderCode_SMCode");

            entity.HasIndex(e => e.TenantId, "IX_point_OrderMappingSM_TenantId");

            entity.Property(e => e.OrderCode).HasMaxLength(255);
            entity.Property(e => e.SMCode).HasMaxLength(40);
        });

        modelBuilder.Entity<point_PeriodHistory>(entity =>
        {
            entity.ToTable("point_PeriodHistory");

            entity.HasIndex(e => e.TenantId, "IX_point_PeriodHistory_TenantId");

            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Product>(entity =>
        {
            entity.ToTable("point_Product");

            entity.HasIndex(e => e.Code, "IX_point_Product_Code");

            entity.HasIndex(e => e.TenantId, "IX_point_Product_TenantId");

            entity.HasIndex(e => e.IsActive, "missing_index_49");

            entity.Property(e => e.BackupDescription).HasMaxLength(250);
            entity.Property(e => e.BackupName).HasMaxLength(250);
            entity.Property(e => e.ClassCode).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.DeptCode).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.FullClassCode).HasMaxLength(1000);
            entity.Property(e => e.FullDeptCode).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_ProductCategorySetting>(entity =>
        {
            entity.ToTable("point_ProductCategorySetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_ProductCategorySetting_CampaignId");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_ProductCategorySetting_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_ProductCategorySetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_ProductCategorySettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_ProductCategorySettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_ProductCategorySettingDetail>(entity =>
        {
            entity.ToTable("point_ProductCategorySettingDetail");

            entity.HasIndex(e => e.ProductCategorySettingId, "IX_point_ProductCategorySettingDetail_ProductCategorySettingId");

            entity.HasIndex(e => e.TenantId, "IX_point_ProductCategorySettingDetail_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.ProductCategorySetting).WithMany(p => p.point_ProductCategorySettingDetails).HasForeignKey(d => d.ProductCategorySettingId);
        });

        modelBuilder.Entity<point_ProductSetting>(entity =>
        {
            entity.ToTable("point_ProductSetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_ProductSetting_CampaignId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TimeZone).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_ProductSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_ProductSettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_ProductSettingDetail>(entity =>
        {
            entity.ToTable("point_ProductSettingDetail");

            entity.HasIndex(e => e.ProductId, "IX_point_ProductSettingDetail_ProductId");

            entity.HasIndex(e => e.ProductSettingId, "IX_point_ProductSettingDetail_ProductSettingId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DepartmentCode).HasMaxLength(512);
            entity.Property(e => e.DetailType).HasMaxLength(40);
            entity.Property(e => e.MaxSet).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.Product).WithMany(p => p.point_ProductSettingDetails).HasForeignKey(d => d.ProductId);

            entity.HasOne(d => d.ProductSetting).WithMany(p => p.point_ProductSettingDetails).HasForeignKey(d => d.ProductSettingId);
        });

        modelBuilder.Entity<point_ProductSettingDetailByRank>(entity =>
        {
            entity.ToTable("point_ProductSettingDetailByRank");

            entity.HasIndex(e => e.ProductSettingDetailId, "IX_point_ProductSettingDetailByRank_ProductSettingDetailId");

            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FromQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.ToQuantity).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.ProductSettingDetail).WithMany(p => p.point_ProductSettingDetailByRanks).HasForeignKey(d => d.ProductSettingDetailId);
        });

        modelBuilder.Entity<point_ProductUOMMapping>(entity =>
        {
            entity.ToTable("point_ProductUOMMapping");

            entity.HasIndex(e => e.TenantId, "IX_point_ProductUOMMapping_TenantId");

            entity.Property(e => e.BASEUOM_CD).HasMaxLength(50);
            entity.Property(e => e.DIMENSION_UNIT).HasMaxLength(50);
            entity.Property(e => e.PRD_CD).HasMaxLength(50);
            entity.Property(e => e.UOM_CD).HasMaxLength(50);
            entity.Property(e => e.WEIGHT_UNIT).HasMaxLength(50);
        });

        modelBuilder.Entity<point_Rank>(entity =>
        {
            entity.ToTable("point_Rank");

            entity.HasIndex(e => e.TenantId, "IX_point_Rank_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_RankCalculationSetting>(entity =>
        {
            entity.ToTable("point_RankCalculationSetting");

            entity.HasIndex(e => e.TenantId, "IX_point_RankCalculationSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TimeZone).HasMaxLength(255);
        });

        modelBuilder.Entity<point_RankHistory>(entity =>
        {
            entity.ToTable("point_RankHistory");

            entity.HasIndex(e => e.TenantId, "IX_point_RankHistory_TenantId");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Reason).HasMaxLength(40);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_RankSetting>(entity =>
        {
            entity.ToTable("point_RankSetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_RankSetting_CampaignId");

            entity.HasIndex(e => e.RankId, "IX_point_RankSetting_RankId");

            entity.HasIndex(e => e.TenantId, "IX_point_RankSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_RankSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.Rank).WithMany(p => p.point_RankSettings).HasForeignKey(d => d.RankId);
        });

        modelBuilder.Entity<point_RankTarget>(entity =>
        {
            entity.ToTable("point_RankTarget");

            entity.HasIndex(e => e.RankId, "IX_point_RankTarget_RankId");

            entity.HasIndex(e => e.RankTypeId, "IX_point_RankTarget_RankTypeId");

            entity.HasIndex(e => e.TenantId, "IX_point_RankTarget_TenantId");

            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Target).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TargetToKeepRank).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_RankType>(entity =>
        {
            entity.ToTable("point_RankType");

            entity.HasIndex(e => e.TenantId, "IX_point_RankType_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.DepartmentLevel1).HasMaxLength(95);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.SaleType).HasMaxLength(95);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Reason>(entity =>
        {
            entity.ToTable("point_Reason");

            entity.HasIndex(e => e.TenantId, "IX_point_Reason_TenantId");

            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.DefaultCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefaultPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_RedemptionOverview>(entity =>
        {
            entity.ToTable("point_RedemptionOverview");

            entity.HasIndex(e => e.TenantId, "IX_point_RedemptionOverview_TenantId");

            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_ReferralSetting>(entity =>
        {
            entity.ToTable("point_ReferralSetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_ReferralSetting_CampaignId");

            entity.HasIndex(e => e.RefereeTargetAudienceId, "IX_point_ReferralSetting_RefereeTargetAudienceId");

            entity.HasIndex(e => e.ReferrerTargetAudienceId, "IX_point_ReferralSetting_ReferrerTargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_ReferralSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ExpiredDays).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaxSet).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OrderAmountRequired).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RefereeCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RefereePoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReferrerCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReferrerPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(1);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_ReferralSettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.RefereeTargetAudience).WithMany(p => p.point_ReferralSettingRefereeTargetAudiences).HasForeignKey(d => d.RefereeTargetAudienceId);

            entity.HasOne(d => d.ReferrerTargetAudience).WithMany(p => p.point_ReferralSettingReferrerTargetAudiences).HasForeignKey(d => d.ReferrerTargetAudienceId);
        });

        modelBuilder.Entity<point_ReferralTransaction>(entity =>
        {
            entity.ToTable("point_ReferralTransaction");

            entity.HasIndex(e => e.CampaignId, "IX_point_ReferralTransaction_CampaignId");

            entity.HasIndex(e => e.TenantId, "IX_point_ReferralTransaction_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.RefMemberCode).HasMaxLength(40);
            entity.Property(e => e.ReferralSettingCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TempCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TempPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Type).HasMaxLength(40);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_ReferralTransactions).HasForeignKey(d => d.CampaignId);
        });

        modelBuilder.Entity<point_Region>(entity =>
        {
            entity.ToTable("point_Region");

            entity.HasIndex(e => e.Code, "IX_point_Region_Code");

            entity.HasIndex(e => e.TenantId, "IX_point_Region_TenantId");

            entity.HasIndex(e => new { e.IsActive, e.Level }, "missing_index_44");

            entity.HasIndex(e => e.IsActive, "missing_index_57");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Region_20230224>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("point_Region_20230224");

            entity.Property(e => e.CodeL1).HasMaxLength(500);
            entity.Property(e => e.CodeL2).HasMaxLength(500);
            entity.Property(e => e.CodeL3).HasMaxLength(500);
            entity.Property(e => e.CodeL4).HasMaxLength(500);
            entity.Property(e => e.CodeL5).HasMaxLength(500);
            entity.Property(e => e.NameL1).HasMaxLength(255);
            entity.Property(e => e.NameL2).HasMaxLength(255);
            entity.Property(e => e.NameL3).HasMaxLength(255);
            entity.Property(e => e.NameL4).HasMaxLength(255);
            entity.Property(e => e.NameL5).HasMaxLength(255);
        });

        modelBuilder.Entity<point_ReportSetting>(entity =>
        {
            entity.ToTable("point_ReportSetting");

            entity.HasIndex(e => e.TenantId, "IX_point_ReportSetting_TenantId");

            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalEstimateCost).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_Revenue>(entity =>
        {
            entity.ToTable("point_Revenue");

            entity.HasIndex(e => e.TenantId, "IX_point_Revenue_TenantId");

            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_SalesRegion>(entity =>
        {
            entity.ToTable("point_SalesRegion");

            entity.HasIndex(e => e.Code, "IX_point_SalesRegion_Code");

            entity.HasIndex(e => e.TenantId, "IX_point_SalesRegion_TenantId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ParentCode).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_SenioritySetting>(entity =>
        {
            entity.ToTable("point_SenioritySetting");

            entity.HasIndex(e => e.CampaignId, "IX_point_SenioritySetting_CampaignId");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_SenioritySetting_TargetAudienceId");

            entity.HasIndex(e => e.TenantId, "IX_point_SenioritySetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(100);
            entity.Property(e => e.Cron).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.MinMonthRequired).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TimeZone).HasMaxLength(255);

            entity.HasOne(d => d.Campaign).WithMany(p => p.point_SenioritySettings).HasForeignKey(d => d.CampaignId);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_SenioritySettings).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_SenioritySettingHistory>(entity =>
        {
            entity.ToTable("point_SenioritySettingHistory");

            entity.HasIndex(e => e.TenantId, "IX_point_SenioritySettingHistory_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(500);
            entity.Property(e => e.SeniorityFrom).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SenioritySettingCode).HasMaxLength(500);
        });

        modelBuilder.Entity<point_SenioritySettingMilestone>(entity =>
        {
            entity.ToTable("point_SenioritySettingMilestone");

            entity.HasIndex(e => e.SenioritySettingId, "IX_point_SenioritySettingMilestone_SenioritySettingId");

            entity.HasIndex(e => e.TenantId, "IX_point_SenioritySettingMilestone_TenantId");

            entity.Property(e => e.Code).HasMaxLength(100);
            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SeniorityFrom).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SenioritySettingCode).HasMaxLength(100);
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.SenioritySetting).WithMany(p => p.point_SenioritySettingMilestones).HasForeignKey(d => d.SenioritySettingId);
        });

        modelBuilder.Entity<point_SpecialSettingHistory>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.SpecialSettingCode, e.Date });

            entity.ToTable("point_SpecialSettingHistory");

            entity.HasIndex(e => e.TenantId, "IX_point_SpecialSettingHistory_TenantId");

            entity.Property(e => e.CoinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PointValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.Member).WithMany(p => p.point_SpecialSettingHistories).HasForeignKey(d => d.MemberId);
        });

        modelBuilder.Entity<point_SuspendTransaction>(entity =>
        {
            entity.ToTable("point_SuspendTransaction");

            entity.HasIndex(e => e.TenantId, "IX_point_SuspendTransaction_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(500);
        });

        modelBuilder.Entity<point_Tag>(entity =>
        {
            entity.ToTable("point_Tag");

            entity.HasIndex(e => e.TenantId, "IX_point_Tag_TenantId");

            entity.Property(e => e.Value).HasMaxLength(40);
        });

        modelBuilder.Entity<point_TargetAudience>(entity =>
        {
            entity.ToTable("point_TargetAudience");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(255);
        });

        modelBuilder.Entity<point_TargetAudienceDetail>(entity =>
        {
            entity.ToTable("point_TargetAudienceDetail");

            entity.HasIndex(e => e.TargetAudienceId, "IX_point_TargetAudienceDetail_TargetAudienceId");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.Source).HasMaxLength(255);

            entity.HasOne(d => d.TargetAudience).WithMany(p => p.point_TargetAudienceDetails).HasForeignKey(d => d.TargetAudienceId);
        });

        modelBuilder.Entity<point_TempCoinBaseline>(entity =>
        {
            entity.ToTable("point_TempCoinBaseline");

            entity.HasIndex(e => e.BaselineData, "IX_point_TempCoinBaseline_BaselineData");

            entity.HasIndex(e => e.MemberCode, "IX_point_TempCoinBaseline_MemberCode");

            entity.HasIndex(e => e.TenantId, "IX_point_TempCoinBaseline_TenantId");

            entity.Property(e => e.BaselineData).HasMaxLength(255);
            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_TempInvoiceTransaction>(entity =>
        {
            entity.ToTable("point_TempInvoiceTransaction");

            entity.HasIndex(e => e.TenantId, "IX_point_TempInvoiceTransaction_TenantId");

            entity.Property(e => e.ADD_TAX_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ADD_TAX_AMT_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ADD_TAX_PERC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ADJ_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AGENT_CD).HasMaxLength(20);
            entity.Property(e => e.BILLTO_CD).HasMaxLength(20);
            entity.Property(e => e.BU_CD).HasMaxLength(20);
            entity.Property(e => e.CASH_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CASH_DISC_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CASH_DISC_PERC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CLAIM_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CP).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CREATED_BY).HasMaxLength(20);
            entity.Property(e => e.CUST_CD).HasMaxLength(20);
            entity.Property(e => e.CUST_DISC_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CUST_DISC_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CUST_DISC_PERC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CUST_GRP_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CUST_GRP_DISC_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CUST_MUNICIPALNO).HasMaxLength(30);
            entity.Property(e => e.CUST_TAXREGNO).HasMaxLength(50);
            entity.Property(e => e.CUST_TYPE).HasMaxLength(50);
            entity.Property(e => e.DEF_UOM_CD).HasMaxLength(20);
            entity.Property(e => e.DE_IND).HasMaxLength(50);
            entity.Property(e => e.DIST_CD).HasMaxLength(20);
            entity.Property(e => e.DIST_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DIST_DISC_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DIST_PROMO_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DIST_TAX_ID).HasMaxLength(50);
            entity.Property(e => e.EXT_IND).HasMaxLength(20);
            entity.Property(e => e.FULL_REVERSAL_IND).HasMaxLength(50);
            entity.Property(e => e.GROSS_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GROSS_TTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HQ_PROMO_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IND).HasMaxLength(5);
            entity.Property(e => e.IND_DTL).HasMaxLength(10);
            entity.Property(e => e.INVTERM_CD).HasMaxLength(20);
            entity.Property(e => e.INV_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.INV_DISC_TTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.INV_IND).HasMaxLength(50);
            entity.Property(e => e.INV_KEY).HasMaxLength(50);
            entity.Property(e => e.INV_NO).HasMaxLength(30);
            entity.Property(e => e.INV_STATUS).HasMaxLength(50);
            entity.Property(e => e.INV_TYPE).HasMaxLength(50);
            entity.Property(e => e.MRP).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MSL_IND).HasMaxLength(10);
            entity.Property(e => e.MY_TAX_CD).HasMaxLength(50);
            entity.Property(e => e.NET_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NET_AMT_FOC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NET_AMT_TAX).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NET_TTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NET_TTL_TAX).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NONTAXABLE_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PARENT_PRD).HasMaxLength(20);
            entity.Property(e => e.PARENT_UOM).HasMaxLength(20);
            entity.Property(e => e.PO_NO).HasMaxLength(50);
            entity.Property(e => e.PRC_TAX_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_AMT1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_AMT2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_AMT3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_IND).HasMaxLength(50);
            entity.Property(e => e.PRC_TAX_PERC1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_PERC2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_PERC3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_TTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_TTL1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_TTL2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRC_TAX_TTL3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_CD).HasMaxLength(20);
            entity.Property(e => e.PRD_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_DISC_TTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_LISTPRC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_QTY1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_QTY2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_QTY3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRD_SLSTYPE).HasMaxLength(50);
            entity.Property(e => e.PRICE_ERROR).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRN_DO_NO).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRN_NO).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PRN_NO_TAX).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PROMO_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PROMO_DISC_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PURCHASE_RATE).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.REF_NO).HasMaxLength(50);
            entity.Property(e => e.REMARK).HasMaxLength(50);
            entity.Property(e => e.SHIPTO_CD).HasMaxLength(20);
            entity.Property(e => e.SLSMAN_CD).HasMaxLength(20);
            entity.Property(e => e.SLS_DISC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SLS_DISC_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SO_KEY).HasMaxLength(50);
            entity.Property(e => e.SO_NO).HasMaxLength(30);
            entity.Property(e => e.SUBDIST_IND).HasMaxLength(30);
            entity.Property(e => e.SVR_CLIENT).HasMaxLength(50);
            entity.Property(e => e.TAXABLE_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAXABLE_AMT_FOC).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_AMT).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_AMT1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_AMT2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_AMT3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_INV_NO).HasMaxLength(30);
            entity.Property(e => e.TAX_PERC1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_PERC1_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_PERC2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_PERC2_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_PERC3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_PERC3_DTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_TTL).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_TTL1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_TTL2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TAX_TTL3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TINV_NO).HasMaxLength(30);
            entity.Property(e => e.UNIT_TAX).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UOM_CD1).HasMaxLength(20);
            entity.Property(e => e.UOM_CD2).HasMaxLength(20);
            entity.Property(e => e.UOM_CD3).HasMaxLength(20);
            entity.Property(e => e.UOM_CONV_FACTOR_SML1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UOM_CONV_FACTOR_SML2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UOM_CONV_FACTOR_SML3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UOM_LISTPRC1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UOM_LISTPRC2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UOM_LISTPRC3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UPLDW_STATUS).HasMaxLength(50);
            entity.Property(e => e.VERSION).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VISIT_KEY).HasMaxLength(50);
            entity.Property(e => e.WHS_CD).HasMaxLength(20);
        });

        modelBuilder.Entity<point_TempMappingGEO>(entity =>
        {
            entity.ToTable("point_TempMappingGEO");

            entity.HasIndex(e => e.NODE_ID, "IX_point_TempMappingGEO_NODE_ID");

            entity.HasIndex(e => e.POS_ID, "IX_point_TempMappingGEO_POS_ID");

            entity.HasIndex(e => e.TenantId, "IX_point_TempMappingGEO_TenantId");

            entity.Property(e => e.NODE_ID).HasMaxLength(255);
            entity.Property(e => e.Note1).HasMaxLength(255);
            entity.Property(e => e.Note2).HasMaxLength(255);
            entity.Property(e => e.POS_ID).HasMaxLength(255);
        });

        modelBuilder.Entity<point_Transaction>(entity =>
        {
            entity.ToTable("point_Transaction");

            entity.HasIndex(e => e.Code, "IX_point_Transaction_Code").IsUnique();

            entity.HasIndex(e => e.MemberCode, "IX_point_Transaction_MemberCode");

            entity.HasIndex(e => e.OriginalOrders, "IX_point_Transaction_OriginalOrders");

            entity.HasIndex(e => e.TenantId, "IX_point_Transaction_TenantId");

            entity.Property(e => e.ActionRuleCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ActionRulePoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Approver).HasMaxLength(255);
            entity.Property(e => e.BaseCoinRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BasePointRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BaseSettingCode).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.DistributorCode).HasMaxLength(255);
            entity.Property(e => e.EventCoinRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EventPointRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EventSettingCode).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.OriginalOrders).HasMaxLength(255);
            entity.Property(e => e.PlusCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PlusPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RankCoinRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RankPointRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RankSettingCode).HasMaxLength(255);
            entity.Property(e => e.RankTypeCode).HasMaxLength(255);
            entity.Property(e => e.RatioCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RatioPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReferralSettingCode).HasMaxLength(255);
            entity.Property(e => e.SenioritySettingCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.SpecialSettingCode).HasMaxLength(255);
            entity.Property(e => e.StandardMemberCode).HasMaxLength(255);
            entity.Property(e => e.TotalAmountBeforeTax).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmountIncludeTax).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmountIssueCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmountIssuePoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalCalcAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalTaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UsedCoin).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_TransactionCoinBaseLine>(entity =>
        {
            entity.ToTable("point_TransactionCoinBaseLine");

            entity.HasIndex(e => e.BaselineData, "IX_point_TransactionCoinBaseLine_BaselineData");

            entity.HasIndex(e => e.MemberCode, "IX_point_TransactionCoinBaseLine_MemberCode");

            entity.HasIndex(e => e.TenantId, "IX_point_TransactionCoinBaseLine_TenantId");

            entity.Property(e => e.BaselineData).HasMaxLength(255);
            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_TransactionDetail>(entity =>
        {
            entity.ToTable("point_TransactionDetail");

            entity.HasIndex(e => e.ProductCode, "IX_point_TransactionDetail_ProductCode");

            entity.HasIndex(e => e.TenantId, "IX_point_TransactionDetail_TenantId");

            entity.HasIndex(e => e.TransactionCode, "IX_point_TransactionDetail_TransactionCode");

            entity.Property(e => e.AmountBeforeTax).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AmountIncludeTax).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CalcAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Coin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCategorySettingCode).HasMaxLength(255);
            entity.Property(e => e.ProductCategorySettingCoinRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCategorySettingPointRatio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCode).HasMaxLength(255);
            entity.Property(e => e.ProductSettingCode).HasMaxLength(255);
            entity.Property(e => e.ProductSettingCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductSettingPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TransactionCode).HasMaxLength(255);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<point_TransactionPointBaseLine>(entity =>
        {
            entity.ToTable("point_TransactionPointBaseLine");

            entity.HasIndex(e => e.MemberCode, "IX_point_TransactionPointBaseLine_MemberCode");

            entity.HasIndex(e => e.Month, "IX_point_TransactionPointBaseLine_Month");

            entity.HasIndex(e => e.TenantId, "IX_point_TransactionPointBaseLine_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(255);
        });

        modelBuilder.Entity<point_VendorSetting>(entity =>
        {
            entity.ToTable("point_VendorSetting");

            entity.HasIndex(e => e.TenantId, "IX_point_VendorSetting_TenantId");

            entity.Property(e => e.APILink).HasMaxLength(2000);
            entity.Property(e => e.ApiVersion).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TokenKey).HasMaxLength(255);
            entity.Property(e => e.VendorType).HasMaxLength(40);
        });

        modelBuilder.Entity<promo_Campaign>(entity =>
        {
            entity.ToTable("promo_Campaign");

            entity.HasIndex(e => e.Code, "IX_promo_Campaign_Code");

            entity.HasIndex(e => new { e.FromDate, e.ToDate }, "IX_promo_Campaign_FromDate_ToDate");

            entity.HasIndex(e => e.IsActive, "IX_promo_Campaign_IsActive");

            entity.HasIndex(e => e.Name, "IX_promo_Campaign_Name");

            entity.HasIndex(e => e.TenantId, "IX_promo_Campaign_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.MemberSegment).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<promo_CampaignMemberPoint>(entity =>
        {
            entity.ToTable("promo_CampaignMemberPoint");

            entity.HasIndex(e => e.CampaignId, "IX_promo_CampaignMemberPoint_CampaignId");

            entity.HasIndex(e => e.ExpiredDate, "IX_promo_CampaignMemberPoint_ExpiredDate");

            entity.HasIndex(e => e.MemberCode, "IX_promo_CampaignMemberPoint_MemberCode");

            entity.HasIndex(e => e.TenantId, "IX_promo_CampaignMemberPoint_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.PointHold).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PointUsed).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TotalCoin).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TotalPoint).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<promo_CampaignReward>(entity =>
        {
            entity.ToTable("promo_CampaignReward");

            entity.HasIndex(e => e.CampaignId, "IX_promo_CampaignReward_CampaignId");

            entity.HasIndex(e => new { e.EffectFrom, e.EffectTo }, "IX_promo_CampaignReward_EffectFrom_EffectTo");

            entity.HasIndex(e => e.RewardId, "IX_promo_CampaignReward_RewardId");

            entity.HasIndex(e => e.TenantId, "IX_promo_CampaignReward_TenantId");
        });

        modelBuilder.Entity<promo_RewardItem>(entity =>
        {
            entity.ToTable("promo_RewardItem");

            entity.HasIndex(e => e.Code, "IX_promo_RewardItem_Code");

            entity.HasIndex(e => e.IsActive, "IX_promo_RewardItem_IsActive");

            entity.HasIndex(e => e.Name, "IX_promo_RewardItem_Name");

            entity.HasIndex(e => e.RewardType, "IX_promo_RewardItem_RewardType");

            entity.HasIndex(e => e.TenantId, "IX_promo_RewardItem_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.MonetaryValue).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PointCost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RewardType).HasMaxLength(30);
        });

        modelBuilder.Entity<promo_RewardRedemptionItem>(entity =>
        {
            entity.ToTable("promo_RewardRedemptionItem");

            entity.HasIndex(e => e.RedemptionRequestId, "IX_promo_RewardRedemptionItem_RedemptionRequestId");

            entity.HasIndex(e => e.RewardItemId, "IX_promo_RewardRedemptionItem_RewardItemId");

            entity.HasIndex(e => e.Status, "IX_promo_RewardRedemptionItem_Status");

            entity.HasIndex(e => e.TenantId, "IX_promo_RewardRedemptionItem_TenantId");

            entity.Property(e => e.RewardItemCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(40);
            entity.Property(e => e.UOM).HasMaxLength(40);
        });

        modelBuilder.Entity<promo_RewardRedemptionRequest>(entity =>
        {
            entity.ToTable("promo_RewardRedemptionRequest");

            entity.HasIndex(e => e.ApprovedDate, "IX_promo_RewardRedemptionRequest_ApprovedDate");

            entity.HasIndex(e => e.CampaignId, "IX_promo_RewardRedemptionRequest_CampaignId");

            entity.HasIndex(e => e.MemberCode, "IX_promo_RewardRedemptionRequest_MemberCode");

            entity.HasIndex(e => e.RequestDate, "IX_promo_RewardRedemptionRequest_RequestDate");

            entity.HasIndex(e => e.Status, "IX_promo_RewardRedemptionRequest_Status");

            entity.HasIndex(e => e.TenantId, "IX_promo_RewardRedemptionRequest_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(40);
            entity.Property(e => e.TotalPoint).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<promo_RewardUsedTransaction>(entity =>
        {
            entity.ToTable("promo_RewardUsedTransaction");

            entity.HasIndex(e => e.MemberCode, "IX_promo_RewardUsedTransaction_MemberCode");

            entity.HasIndex(e => e.RedemptionItemId, "IX_promo_RewardUsedTransaction_RedemptionItemId");

            entity.HasIndex(e => e.TenantId, "IX_promo_RewardUsedTransaction_TenantId");

            entity.HasIndex(e => e.UsedDate, "IX_promo_RewardUsedTransaction_UsedDate");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Note).HasMaxLength(500);
        });

        modelBuilder.Entity<rewards_GameInfor>(entity =>
        {
            entity.ToTable("rewards_GameInfor");

            entity.HasIndex(e => e.TenantId, "IX_rewards_GameInfor_TenantId");

            entity.Property(e => e.CampaignID).HasMaxLength(255);
            entity.Property(e => e.CampaignName).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Link).HasMaxLength(2000);
            entity.Property(e => e.MemberCode).HasMaxLength(20);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.PromotionCode).HasMaxLength(40);
            entity.Property(e => e.PromotionMasterCode).HasMaxLength(40);
            entity.Property(e => e.Quantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Remain).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Used).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<rewards_GeneratedVoucher>(entity =>
        {
            entity.ToTable("rewards_GeneratedVoucher");

            entity.HasIndex(e => e.TenantId, "IX_rewards_GeneratedVoucher_TenantId");

            entity.Property(e => e.PatternCode).HasMaxLength(40);
            entity.Property(e => e.VoucherCode).HasMaxLength(50);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
        });

        modelBuilder.Entity<rewards_PublisherMaster>(entity =>
        {
            entity.ToTable("rewards_PublisherMaster");

            entity.HasIndex(e => e.TenantId, "IX_rewards_PublisherMaster_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.PublisherCode).HasMaxLength(40);
            entity.Property(e => e.PublisherName).HasMaxLength(50);
            entity.Property(e => e.PulisherNameUnsign).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<rewards_ReferralTransaction>(entity =>
        {
            entity.ToTable("rewards_ReferralTransaction");

            entity.HasIndex(e => e.TenantId, "IX_rewards_ReferralTransaction_TenantId");

            entity.Property(e => e.ReferalCode).HasMaxLength(40);
            entity.Property(e => e.ReferralUser).HasMaxLength(40);
            entity.Property(e => e.TransactionCode).HasMaxLength(40);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
        });

        modelBuilder.Entity<rewards_RewardTargetAudience>(entity =>
        {
            entity.ToTable("rewards_RewardTargetAudience");

            entity.HasIndex(e => e.TenantId, "IX_rewards_RewardTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<rewards_SalesInvoiceBaseline>(entity =>
        {
            entity.ToTable("rewards_SalesInvoiceBaseline");

            entity.HasIndex(e => e.TenantId, "IX_rewards_SalesInvoiceBaseline_TenantId");

            entity.Property(e => e.Incremental).HasColumnType("decimal(27, 3)");
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.SalesInvoiceCode).HasMaxLength(40);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
        });

        modelBuilder.Entity<rewards_TerminalMaster>(entity =>
        {
            entity.ToTable("rewards_TerminalMaster");

            entity.HasIndex(e => e.TenantId, "IX_rewards_TerminalMaster_TenantId");

            entity.Property(e => e.Password).HasMaxLength(200);
            entity.Property(e => e.ProductHierarchyLV1).HasMaxLength(255);
            entity.Property(e => e.ProductHierarchyLV2).HasMaxLength(255);
            entity.Property(e => e.ReferenceCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TerminalCode).HasMaxLength(40);
            entity.Property(e => e.TerminalName).HasMaxLength(255);
            entity.Property(e => e.TerminalNameUnsign).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<rewards_UnavailableVoucher>(entity =>
        {
            entity.ToTable("rewards_UnavailableVoucher");

            entity.HasIndex(e => e.TenantId, "IX_rewards_UnavailableVoucher_TenantId");

            entity.Property(e => e.EventFilter).HasMaxLength(50);
            entity.Property(e => e.RedemptionUser).HasMaxLength(50);
            entity.Property(e => e.ReferenceCode).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TriggerEvent).HasMaxLength(40);
            entity.Property(e => e.VoucherCode).HasMaxLength(40);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
            entity.Property(e => e.VoucherUser).HasMaxLength(50);
        });

        modelBuilder.Entity<rewards_UserSessionTracking>(entity =>
        {
            entity.ToTable("rewards_UserSessionTracking");

            entity.HasIndex(e => e.TenantId, "IX_rewards_UserSessionTracking_TenantId");

            entity.Property(e => e.TerminalCode).HasMaxLength(40);
            entity.Property(e => e.TerminalName).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<rewards_VoucherBudget>(entity =>
        {
            entity.ToTable("rewards_VoucherBudget");

            entity.HasIndex(e => e.TenantId, "IX_rewards_VoucherBudget_TenantId");

            entity.Property(e => e.GrantedQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.MaxGrantQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.MaxRedeemQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RedeemedQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RemainGrantQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RemainRedeemQuantity).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
            entity.Property(e => e.VoucherGroupName).HasMaxLength(255);
        });

        modelBuilder.Entity<rewards_VoucherGroup>(entity =>
        {
            entity.ToTable("rewards_VoucherGroup");

            entity.HasIndex(e => e.TenantId, "IX_rewards_VoucherGroup_TenantId");

            entity.Property(e => e.AcceptedEvent).HasMaxLength(40);
            entity.Property(e => e.ApplyFor).HasMaxLength(20);
            entity.Property(e => e.BillCalculationType).HasMaxLength(50);
            entity.Property(e => e.BillTotal).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.Cron).HasMaxLength(20);
            entity.Property(e => e.CurrencyPrice).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DescriptionEN).HasMaxLength(1000);
            entity.Property(e => e.DescriptionVN).HasMaxLength(1000);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.DiscountRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EventFilter).HasMaxLength(50);
            entity.Property(e => e.GiftCode).HasMaxLength(40);
            entity.Property(e => e.GrantAppliedLocation).HasMaxLength(255);
            entity.Property(e => e.GrantAppliedProdLV1).HasMaxLength(255);
            entity.Property(e => e.GrantAppliedProdLV2).HasMaxLength(255);
            entity.Property(e => e.GrantAppliedStore).HasMaxLength(255);
            entity.Property(e => e.GrantMsgTemplateID).HasMaxLength(40);
            entity.Property(e => e.GrantMsgTemplateType).HasMaxLength(50);
            entity.Property(e => e.GrantNotificationChannel).HasMaxLength(40);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.MaxDiscountAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.MinBillAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.MinPurchaseAmount).HasColumnType("decimal(24, 3)");
            entity.Property(e => e.PointPrice).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.PublisherCode).HasMaxLength(40);
            entity.Property(e => e.QtyGrantPerPerson).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.QtyRedeemPerPerson).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.RedemptionAppliedProdLV1).HasMaxLength(255);
            entity.Property(e => e.RedemptionAppliedProdLV2).HasMaxLength(255);
            entity.Property(e => e.RedemptionApplyLocation).HasMaxLength(255);
            entity.Property(e => e.RedemptionApplyStore).HasMaxLength(255);
            entity.Property(e => e.RedemptionMsgTemplateID).HasMaxLength(40);
            entity.Property(e => e.RedemptionMsgTemplateType).HasMaxLength(50);
            entity.Property(e => e.RedemptionNotificationChannel).HasMaxLength(40);
            entity.Property(e => e.RedemptionType).HasMaxLength(50);
            entity.Property(e => e.ReferralRewardReceiver).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
            entity.Property(e => e.Template).HasMaxLength(2000);
            entity.Property(e => e.TitleEN).HasMaxLength(255);
            entity.Property(e => e.TitleVN).HasMaxLength(255);
            entity.Property(e => e.TriggerEvent).HasMaxLength(40);
            entity.Property(e => e.TriggerType).HasMaxLength(20);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
            entity.Property(e => e.VoucherGroupName).HasMaxLength(255);
            entity.Property(e => e.VoucherGroupNameUnsign).HasMaxLength(255);
        });

        modelBuilder.Entity<rewards_VoucherPattern>(entity =>
        {
            entity.ToTable("rewards_VoucherPattern");

            entity.HasIndex(e => e.TenantId, "IX_rewards_VoucherPattern_TenantId");

            entity.Property(e => e.CharSet).HasMaxLength(50);
            entity.Property(e => e.LengthAutoGenString).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.PatternCode).HasMaxLength(40);
            entity.Property(e => e.PatternName).HasMaxLength(255);
            entity.Property(e => e.PatternNameUnsign).HasMaxLength(255);
            entity.Property(e => e.Postfix).HasMaxLength(50);
            entity.Property(e => e.Prefix).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
        });

        modelBuilder.Entity<rewards_VoucherTransaction>(entity =>
        {
            entity.ToTable("rewards_VoucherTransaction");

            entity.HasIndex(e => e.TenantId, "IX_rewards_VoucherTransaction_TenantId");

            entity.Property(e => e.EventFilter).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(50);
            entity.Property(e => e.PatternCode).HasMaxLength(40);
            entity.Property(e => e.PublisherCode).HasMaxLength(40);
            entity.Property(e => e.ReferenceCode).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TriggerEvent).HasMaxLength(40);
            entity.Property(e => e.VoucherCode).HasMaxLength(40);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
            entity.Property(e => e.VoucherUser).HasMaxLength(50);
        });

        modelBuilder.Entity<rewards_VoucherTransactionLog>(entity =>
        {
            entity.ToTable("rewards_VoucherTransactionLog");

            entity.HasIndex(e => e.TenantId, "IX_rewards_VoucherTransactionLog_TenantId");

            entity.Property(e => e.EventFilter).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(50);
            entity.Property(e => e.PatternCode).HasMaxLength(40);
            entity.Property(e => e.PublisherCode).HasMaxLength(40);
            entity.Property(e => e.ReferenceCode).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TransactionStatus).HasMaxLength(20);
            entity.Property(e => e.TransactionType).HasMaxLength(20);
            entity.Property(e => e.TriggerEvent).HasMaxLength(40);
            entity.Property(e => e.VoucherCode).HasMaxLength(40);
            entity.Property(e => e.VoucherGroupCode).HasMaxLength(40);
            entity.Property(e => e.VoucherUser).HasMaxLength(50);
        });

        modelBuilder.Entity<rewards_VoucherUser>(entity =>
        {
            entity.ToTable("rewards_VoucherUser");

            entity.HasIndex(e => e.RewardTargetAudienceID, "IX_rewards_VoucherUser_RewardTargetAudienceID");

            entity.HasIndex(e => e.TenantId, "IX_rewards_VoucherUser_TenantId");

            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);

            entity.HasOne(d => d.RewardTargetAudience).WithMany(p => p.rewards_VoucherUsers).HasForeignKey(d => d.RewardTargetAudienceID);
        });

        modelBuilder.Entity<sellinfull>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("sellinfull");

            entity.Property(e => e.Membercode).HasMaxLength(255);
            entity.Property(e => e.Model).HasMaxLength(255);
            entity.Property(e => e.Mã_NPP_nhập_sản_phẩm)
                .HasMaxLength(255)
                .HasColumnName("Mã NPP nhập sản phẩm");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Ngày_tích_điểm)
                .HasMaxLength(255)
                .HasColumnName("Ngày tích điểm");
            entity.Property(e => e.Serial).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.Số_điểm_đạt_được).HasColumnName("Số điểm đạt được");
        });

        modelBuilder.Entity<selloutfull>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("selloutfull");

            entity.Property(e => e.Họ_tên_khách_hàng)
                .HasMaxLength(255)
                .HasColumnName("Họ tên khách hàng");
            entity.Property(e => e.Mã_kích_hoạt)
                .HasMaxLength(255)
                .HasColumnName("Mã kích hoạt");
            entity.Property(e => e.Mã_serial)
                .HasMaxLength(255)
                .HasColumnName("Mã serial");
            entity.Property(e => e.Mã_đại_lý)
                .HasMaxLength(255)
                .HasColumnName("Mã đại lý");
            entity.Property(e => e.Ngày_kích_hoạt)
                .HasMaxLength(255)
                .HasColumnName("Ngày kích hoạt");
            entity.Property(e => e.Phường__xã)
                .HasMaxLength(255)
                .HasColumnName("Phường/ xã");
            entity.Property(e => e.Quận__huyện)
                .HasMaxLength(255)
                .HasColumnName("Quận/ huyện");
            entity.Property(e => e.Số_điểm_đạt_được).HasColumnName("Số điểm đạt được");
            entity.Property(e => e.Số_điện_thoại_di_động)
                .HasMaxLength(255)
                .HasColumnName("Số điện thoại di động");
            entity.Property(e => e.Trạng_thái_thanh_toán)
                .HasMaxLength(255)
                .HasColumnName("Trạng thái thanh toán");
            entity.Property(e => e.Tên_thiết_bị)
                .HasMaxLength(255)
                .HasColumnName("Tên thiết bị");
            entity.Property(e => e.Tên_đại_lý)
                .HasMaxLength(255)
                .HasColumnName("Tên đại lý");
            entity.Property(e => e.Tỉnh__thành_phố)
                .HasMaxLength(255)
                .HasColumnName("Tỉnh/ thành phố");
            entity.Property(e => e.Địa_chỉ)
                .HasMaxLength(255)
                .HasColumnName("Địa chỉ");
        });

        modelBuilder.Entity<socialretailer_ActivationCode>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("socialretailer_ActivationCode");

            entity.HasIndex(e => e.CreationTime, "IX_ActivationCode_partitioncol").IsClustered();

            entity.HasIndex(e => e.Code, "IX_socialretailer_ActivationCode_Code");

            entity.HasIndex(e => new { e.Code, e.IsCancel }, "IX_socialretailer_ActivationCode_Code_IsCancel");

            entity.HasIndex(e => new { e.CreationTime, e.Serial }, "IX_socialretailer_ActivationCode_Serial");

            entity.HasIndex(e => new { e.CreationTime, e.Serial, e.IsCancel }, "IX_socialretailer_ActivationCode_Serial_IsCancel");

            entity.HasIndex(e => new { e.CreationTime, e.Serial }, "NonClusteredIndex-20230905-170756");

            entity.Property(e => e.Code).HasMaxLength(64);
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.MassOrder).HasMaxLength(100);
            entity.Property(e => e.Serial).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_ActivationCode_20230530>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_ActivationCode_20230530");

            entity.Property(e => e.Code).HasMaxLength(64);
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Status).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_ActivationCode_delete_25042023>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_ActivationCode_delete_25042023");

            entity.Property(e => e.Code).HasMaxLength(64);
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Status).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_ActivationCode_deleted>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("socialretailer_ActivationCode_deleted");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(64);
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_Aging>(entity =>
        {
            entity.HasKey(e => e.Serial).HasName("PK__socialre__1A00E092A56E0912");

            entity.ToTable("socialretailer_Aging");

            entity.Property(e => e.Serial).HasMaxLength(255);
            entity.Property(e => e.DeptName1).HasMaxLength(255);
            entity.Property(e => e.DeptName2).HasMaxLength(255);
            entity.Property(e => e.DeptName3).HasMaxLength(255);
            entity.Property(e => e.InStockAt).HasMaxLength(255);
            entity.Property(e => e.LastTransType).HasMaxLength(255);
            entity.Property(e => e.ProductCode).HasMaxLength(255);
            entity.Property(e => e.ProductionStatus).HasMaxLength(255);
            entity.Property(e => e.WareHouseName).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_AutoReplySetting>(entity =>
        {
            entity.ToTable("socialretailer_AutoReplySetting");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_AutoReplySetting_TenantId");

            entity.Property(e => e.Content).HasMaxLength(2000);
            entity.Property(e => e.Keywords).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_BeatPlanDetail>(entity =>
        {
            entity.ToTable("socialretailer_BeatPlanDetail");

            entity.HasIndex(e => new { e.BeatPlanCode, e.OutletCode, e.SalesmanCode }, "IX_socialretailer_BeatPlanDetail_BeatPlanCode_OutletCode_SalesmanCode")
                .IsUnique()
                .HasFilter("([BeatPlanCode] IS NOT NULL AND [OutletCode] IS NOT NULL AND [SalesmanCode] IS NOT NULL)");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_BeatPlanDetail_TenantId");

            entity.HasIndex(e => new { e.OutletCode, e.Status, e.SalesmanCode }, "missing_index_11");

            entity.HasIndex(e => new { e.BeatPlanCode, e.OutletCode, e.Status, e.SalesmanCode }, "missing_index_7");

            entity.Property(e => e.BeatPlanCode).HasMaxLength(40);
            entity.Property(e => e.Frequency).HasMaxLength(40);
            entity.Property(e => e.MasterNameUnSign).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_BeatPlanHeader>(entity =>
        {
            entity.ToTable("socialretailer_BeatPlanHeader");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_BeatPlanHeader_TenantId");

            entity.HasIndex(e => new { e.SalesmanCode, e.Status, e.FromDate, e.ToDate }, "missing_index_488");

            entity.HasIndex(e => e.SalesmanCode, "missing_index_9");

            entity.Property(e => e.BeatPlanCode).HasMaxLength(40);
            entity.Property(e => e.BeatPlanName).HasMaxLength(255);
            entity.Property(e => e.MasterNameUnSign).HasMaxLength(255);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_BeatPlanResult>(entity =>
        {
            entity.ToTable("socialretailer_BeatPlanResult", tb => tb.HasTrigger("socialretailer_BeatPlanResult_insert"));

            entity.HasIndex(e => e.BeatPlanCode, "IX_socialretailer_BeatPlanResult_BeatPlanCode");

            entity.HasIndex(e => e.CheckInTime, "IX_socialretailer_BeatPlanResult_CheckInTime");

            entity.HasIndex(e => e.CheckOutTime, "IX_socialretailer_BeatPlanResult_CheckOutTime");

            entity.HasIndex(e => e.SalemanCode, "IX_socialretailer_BeatPlanResult_SalemanCode");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_BeatPlanResult_TenantId");

            entity.HasIndex(e => new { e.OutletCode, e.SalemanCode }, "missing_index_705");

            entity.Property(e => e.BeatPlanCode).HasMaxLength(40);
            entity.Property(e => e.BeatPlanName).HasMaxLength(255);
            entity.Property(e => e.CheckInDistant).HasMaxLength(40);
            entity.Property(e => e.CheckInImageLink).HasMaxLength(500);
            entity.Property(e => e.CheckInLastitude).HasMaxLength(40);
            entity.Property(e => e.CheckInLongitude).HasMaxLength(40);
            entity.Property(e => e.CheckOutDistant).HasMaxLength(40);
            entity.Property(e => e.CheckOutImageLink).HasMaxLength(500);
            entity.Property(e => e.CheckOutLastitude).HasMaxLength(40);
            entity.Property(e => e.CheckOutLongitude).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.SalemanCode).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_ChallengeFollow>(entity =>
        {
            entity.ToTable("socialretailer_ChallengeFollow");

            entity.HasIndex(e => e.ChallengeId, "IX_socialretailer_ChallengeFollow_ChallengeId");

            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_ChallengeFollow_MemberCode");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_ChallengeHeader>(entity =>
        {
            entity.ToTable("socialretailer_ChallengeHeader");

            entity.HasIndex(e => e.Code, "IX_socialretailer_ChallengeHeader_Code");

            entity.HasIndex(e => e.EffectFrom, "IX_socialretailer_ChallengeHeader_EffectFrom");

            entity.HasIndex(e => e.EffectTo, "IX_socialretailer_ChallengeHeader_EffectTo");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(40);
            entity.Property(e => e.Type).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_ChallengePhotoDetail>(entity =>
        {
            entity.ToTable("socialretailer_ChallengePhotoDetail");

            entity.HasIndex(e => e.ChallengeId, "IX_socialretailer_ChallengePhotoDetail_ChallengeId");

            entity.Property(e => e.NameOfPhoto).HasMaxLength(500);
        });

        modelBuilder.Entity<socialretailer_ChallengeResult>(entity =>
        {
            entity.ToTable("socialretailer_ChallengeResult");

            entity.HasIndex(e => e.ChallengeId, "IX_socialretailer_ChallengeResult_ChallengeId");

            entity.HasIndex(e => e.ChallengePhotoDetailId, "IX_socialretailer_ChallengeResult_ChallengePhotoDetailId");

            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_ChallengeResult_MemberCode");

            entity.Property(e => e.MemberCode).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_ChallengeResult_bk20221011>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_ChallengeResult_bk20221011");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.MemberCode).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_ChallengeTargetAudience>(entity =>
        {
            entity.ToTable("socialretailer_ChallengeTargetAudience");

            entity.HasIndex(e => e.Status, "IX_socialretailer_ChallengeTargetAudience_Status");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_ChallengeTargetAudienceDetail>(entity =>
        {
            entity.ToTable("socialretailer_ChallengeTargetAudienceDetail");

            entity.HasIndex(e => e.ChallengeTargetAudienceID, "IX_socialretailer_ChallengeTargetAudienceDetail_ChallengeTargetAudienceID");

            entity.HasIndex(e => e.Email, "IX_socialretailer_ChallengeTargetAudienceDetail_Email");

            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_ChallengeTargetAudienceDetail_MemberCode");

            entity.HasIndex(e => e.Phone, "IX_socialretailer_ChallengeTargetAudienceDetail_Phone");

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_ComponentRuler>(entity =>
        {
            entity.ToTable("socialretailer_ComponentRuler");

            entity.HasIndex(e => e.RuleGeneratorId, "IX_socialretailer_ComponentRuler_RuleGeneratorId");

            entity.HasOne(d => d.RuleGenerator).WithMany(p => p.socialretailer_ComponentRulers).HasForeignKey(d => d.RuleGeneratorId);
        });

        modelBuilder.Entity<socialretailer_ConsentReport>(entity =>
        {
            entity.ToTable("socialretailer_ConsentReport");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_ConsentReport_TenantId");

            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.OTP).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_ConversationStatus>(entity =>
        {
            entity.ToTable("socialretailer_ConversationStatus");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_ConversationStatus_TenantId");

            entity.Property(e => e.RetailerCode).HasMaxLength(40);
            entity.Property(e => e.UserID).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_ExtendActiveSerial>(entity =>
        {
            entity.ToTable("socialretailer_ExtendActiveSerial");
        });

        modelBuilder.Entity<socialretailer_GameSetting>(entity =>
        {
            entity.ToTable("socialretailer_GameSetting");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_GameSetting_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.FullLink).HasMaxLength(2000);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.LotteryCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_MemberWareHouse>(entity =>
        {
            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_MemberWareHouses_MemberCode");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_MemberWareHouses_TenantId");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Image).HasMaxLength(2048);
            entity.Property(e => e.LAT).HasMaxLength(40);
            entity.Property(e => e.LNG).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.VerifyStatus).HasMaxLength(20);
            entity.Property(e => e.Ward).HasMaxLength(50);
        });

        modelBuilder.Entity<socialretailer_Order>(entity =>
        {
            entity.ToTable("socialretailer_Order");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_Order_TenantId");
        });

        modelBuilder.Entity<socialretailer_OrderItem>(entity =>
        {
            entity.ToTable("socialretailer_OrderItem");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_OrderItem_TenantId");

            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<socialretailer_OutletCheckHistory>(entity =>
        {
            entity.ToTable("socialretailer_OutletCheckHistory");

            entity.Property(e => e.ActivationCode).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Serial).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_OutletInfo>(entity =>
        {
            entity.ToTable("socialretailer_OutletInfo");

            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_OutletInfo_MemberCode");

            entity.HasIndex(e => e.Name, "IX_socialretailer_OutletInfo_Name");

            entity.HasIndex(e => e.NameUnSign, "IX_socialretailer_OutletInfo_NameUnSign");

            entity.HasIndex(e => e.OutletCode, "IX_socialretailer_OutletInfo_OutletCode")
                .IsUnique()
                .HasFilter("([OutletCode] IS NOT NULL)");

            entity.HasIndex(e => e.OutletType, "IX_socialretailer_OutletInfo_OutletType");

            entity.HasIndex(e => e.Phone, "IX_socialretailer_OutletInfo_Phone");

            entity.HasIndex(e => e.RegionCode, "IX_socialretailer_OutletInfo_RegionCode");

            entity.HasIndex(e => e.SalesChannel, "IX_socialretailer_OutletInfo_SalesChannel");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_OutletInfo_TenantId");

            entity.HasIndex(e => e.VerifyStatus, "IX_socialretailer_OutletInfo_VerifyStatus");

            entity.HasIndex(e => e.IdentificationCardNumber, "missing_index_111");

            entity.HasIndex(e => e.TaxCode, "missing_index_117");

            entity.HasIndex(e => e.Email, "missing_index_163");

            entity.HasIndex(e => e.OutletType, "missing_index_252");

            entity.HasIndex(e => new { e.IsDeleted, e.Status }, "missing_index_92");

            entity.Property(e => e.AccountCode).HasMaxLength(40);
            entity.Property(e => e.AccumulationPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AccumulationPointSellIn).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AccumulationPointSellOut).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ActualRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(2000);
            entity.Property(e => e.BankAccountName).HasMaxLength(255);
            entity.Property(e => e.BankAccountNumber).HasMaxLength(40);
            entity.Property(e => e.BankBranchName).HasMaxLength(255);
            entity.Property(e => e.BankName).HasMaxLength(255);
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BossName).HasMaxLength(255);
            entity.Property(e => e.BusinessType).HasMaxLength(255);
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CurrentCoin).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CurrentPoint).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.DeviceNameCode).HasMaxLength(40);
            entity.Property(e => e.DistributorCode).HasMaxLength(40);
            entity.Property(e => e.DistributorName).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.ExpiringCoin).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.IdentificationCardBackImage).HasMaxLength(225);
            entity.Property(e => e.IdentificationCardFrontImage).HasMaxLength(225);
            entity.Property(e => e.IdentificationCardNumber).HasMaxLength(40);
            entity.Property(e => e.InterestOf).HasMaxLength(255);
            entity.Property(e => e.LAT).HasMaxLength(40);
            entity.Property(e => e.LNG).HasMaxLength(40);
            entity.Property(e => e.LockedType).HasMaxLength(4);
            entity.Property(e => e.MemberCard).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MissingRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.NationalityCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.OutletType).HasMaxLength(40);
            entity.Property(e => e.PINCode).HasMaxLength(200);
            entity.Property(e => e.Password).HasMaxLength(32);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.PointToKeepRank).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.PointToNextRank).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RankCode).HasMaxLength(40);
            entity.Property(e => e.RankPropose).HasMaxLength(40);
            entity.Property(e => e.ReferralCode).HasMaxLength(40);
            entity.Property(e => e.RegionCode).HasMaxLength(255);
            entity.Property(e => e.SAPCode).HasMaxLength(40);
            entity.Property(e => e.SalesChannel).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.SourceID).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.SupervisorCode).HasMaxLength(40);
            entity.Property(e => e.SupervisorName).HasMaxLength(255);
            entity.Property(e => e.TargetRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxCode).HasMaxLength(40);
            entity.Property(e => e.TypeOfDeviceCode).HasMaxLength(40);
            entity.Property(e => e.VerifyStatus).HasMaxLength(40);
            entity.Property(e => e.Ward).HasMaxLength(50);
            entity.Property(e => e.WarehouseAddress).HasMaxLength(255);
            entity.Property(e => e.ZaloName).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_OutletInfoDetail>(entity =>
        {
            entity.ToTable("socialretailer_OutletInfoDetail");

            entity.HasIndex(e => e.OutletCode, "IX_socialretailer_OutletInfoDetail_OutletCode");

            entity.HasIndex(e => e.PhoneUpdated, "IX_socialretailer_OutletInfoDetail_PhoneUpdated");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_OutletInfoDetail_TenantId");

            entity.Property(e => e.HomePhone).HasMaxLength(40);
            entity.Property(e => e.LATUpdated).HasMaxLength(40);
            entity.Property(e => e.LNGUpdated).HasMaxLength(40);
            entity.Property(e => e.OTP).HasMaxLength(20);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.PhoneUpdateStatus).HasMaxLength(20);
            entity.Property(e => e.PhoneUpdated).HasMaxLength(40);
            entity.Property(e => e.ReasonPhone).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.UpdateType).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_OutletInfoUpdateHistory>(entity =>
        {
            entity.ToTable("socialretailer_OutletInfoUpdateHistory");

            entity.HasIndex(e => e.OutletId, "IX_socialretailer_OutletInfoUpdateHistory_OutletId");

            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Type).HasMaxLength(40);
            entity.Property(e => e.TypeDescription).HasMaxLength(256);
        });

        modelBuilder.Entity<socialretailer_OutletInfo_arch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_OutletInfo_arch");

            entity.Property(e => e.AccountCode).HasMaxLength(40);
            entity.Property(e => e.AccumulationPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AccumulationPointSellIn).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AccumulationPointSellOut).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ActualRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(2000);
            entity.Property(e => e.BankAccountName).HasMaxLength(255);
            entity.Property(e => e.BankAccountNumber).HasMaxLength(40);
            entity.Property(e => e.BankBranchName).HasMaxLength(255);
            entity.Property(e => e.BankName).HasMaxLength(255);
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BossName).HasMaxLength(255);
            entity.Property(e => e.BrowserCode).HasMaxLength(40);
            entity.Property(e => e.BusinessType).HasMaxLength(255);
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CurrentCoin).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CurrentPoint).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.DeviceNameCode).HasMaxLength(40);
            entity.Property(e => e.DistributorCode).HasMaxLength(40);
            entity.Property(e => e.DistributorName).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.ExpiringCoin).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.IdentificationCardBackImage).HasMaxLength(225);
            entity.Property(e => e.IdentificationCardFrontImage).HasMaxLength(225);
            entity.Property(e => e.IdentificationCardNumber).HasMaxLength(40);
            entity.Property(e => e.InterestOf).HasMaxLength(255);
            entity.Property(e => e.LAT).HasMaxLength(40);
            entity.Property(e => e.LNG).HasMaxLength(40);
            entity.Property(e => e.LockedType).HasMaxLength(4);
            entity.Property(e => e.MemberCard).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MissingRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.NationalityCode).HasMaxLength(40);
            entity.Property(e => e.Note1).HasMaxLength(255);
            entity.Property(e => e.Note2).HasMaxLength(255);
            entity.Property(e => e.Note3).HasMaxLength(255);
            entity.Property(e => e.Note4).HasMaxLength(255);
            entity.Property(e => e.Note5).HasMaxLength(255);
            entity.Property(e => e.OccupationCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.OutletType).HasMaxLength(40);
            entity.Property(e => e.PID).HasMaxLength(20);
            entity.Property(e => e.PINCode).HasMaxLength(200);
            entity.Property(e => e.Password).HasMaxLength(32);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.PointToKeepRank).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.PointToNextRank).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RankCode).HasMaxLength(40);
            entity.Property(e => e.RankPropose).HasMaxLength(40);
            entity.Property(e => e.ReferralCode).HasMaxLength(40);
            entity.Property(e => e.RegionCode).HasMaxLength(255);
            entity.Property(e => e.SAPCode).HasMaxLength(40);
            entity.Property(e => e.SalesChannel).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.SourceID).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.SupervisorCode).HasMaxLength(40);
            entity.Property(e => e.SupervisorName).HasMaxLength(255);
            entity.Property(e => e.TargetRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxCode).HasMaxLength(40);
            entity.Property(e => e.TypeOfDeviceCode).HasMaxLength(40);
            entity.Property(e => e.Ward).HasMaxLength(50);
            entity.Property(e => e.WarehouseAddress).HasMaxLength(255);
            entity.Property(e => e.ZaloName).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_OutletRevenueBaseline>(entity =>
        {
            entity.ToTable("socialretailer_OutletRevenueBaseline");

            entity.HasIndex(e => new { e.OutletCode, e.CumulatedMonth }, "IX_socialretailer_OutletRevenueBaseline_OutletCode_CumulatedMonth")
                .IsUnique()
                .HasFilter("([OutletCode] IS NOT NULL AND [CumulatedMonth] IS NOT NULL)");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_OutletRevenueBaseline_TenantId");

            entity.Property(e => e.Actual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.OutletName).HasMaxLength(255);
            entity.Property(e => e.Target).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<socialretailer_OutletUpdateHistory>(entity =>
        {
            entity.ToTable("socialretailer_OutletUpdateHistory");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_OutletUpdateHistory_TenantId");

            entity.Property(e => e.HomePhone).HasMaxLength(40);
            entity.Property(e => e.LATUpdated).HasMaxLength(40);
            entity.Property(e => e.LNGUpdated).HasMaxLength(40);
            entity.Property(e => e.OTP).HasMaxLength(20);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.PhoneUpdateStatus).HasMaxLength(20);
            entity.Property(e => e.PhoneUpdated).HasMaxLength(40);
            entity.Property(e => e.ReasonPhone).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.UpdateType).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_PayBonu>(entity =>
        {
            entity.HasIndex(e => e.TenantId, "IX_socialretailer_PayBonus_TenantId");

            entity.Property(e => e.BonusAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.BonusCoin).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.BonusPoint).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Revenue).HasColumnType("decimal(10, 0)");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<socialretailer_Posm>(entity =>
        {
            entity.ToTable("socialretailer_Posm");

            entity.HasIndex(e => e.MemberCode, "missing_index_46");

            entity.Property(e => e.CreatorName).HasMaxLength(64);
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.DetailCode).HasMaxLength(40);
            entity.Property(e => e.ImagePath).HasMaxLength(1024);
            entity.Property(e => e.LastModifierName).HasMaxLength(64);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.POSMType).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_Publisher>(entity =>
        {
            entity.ToTable("socialretailer_Publisher");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_Publisher_TenantId");

            entity.Property(e => e.APILink).HasMaxLength(2000);
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TokenKey).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_Request>(entity =>
        {
            entity.ToTable("socialretailer_Request");

            entity.HasIndex(e => e.Unsign, "IX_socialretailer_Request_Unsign");

            entity.HasIndex(e => e.MemberCode, "missing_index_95");

            entity.Property(e => e.AssignerName).HasMaxLength(255);
            entity.Property(e => e.BeatPlanCode).HasMaxLength(40);
            entity.Property(e => e.CreatorName).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.LastModifierName).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(64);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.RejectMessage).HasMaxLength(500);
            entity.Property(e => e.RequestCode).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_RequestAssign>(entity =>
        {
            entity.ToTable("socialretailer_RequestAssign");

            entity.HasIndex(e => new { e.RequestId, e.UserId, e.Step }, "missing_index_1783");
        });

        modelBuilder.Entity<socialretailer_RequestAssignConfig>(entity =>
        {
            entity.ToTable("socialretailer_RequestAssignConfig");

            entity.Property(e => e.Assigner).HasMaxLength(255);
            entity.Property(e => e.CreatorName).HasMaxLength(255);
            entity.Property(e => e.LastModifierName).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(40);
        });

        modelBuilder.Entity<socialretailer_RequestComment>(entity =>
        {
            entity.ToTable("socialretailer_RequestComment");

            entity.Property(e => e.Content).HasMaxLength(512);
            entity.Property(e => e.CreatorName).HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(1024);
            entity.Property(e => e.CreationTime).HasDefaultValueSql("GETDATE()");
        });

        modelBuilder.Entity<socialretailer_RuleGenerator>(entity =>
        {
            entity.ToTable("socialretailer_RuleGenerator");
        });

        modelBuilder.Entity<socialretailer_SAPProduct>(entity =>
        {
            entity.ToTable("socialretailer_SAPProduct");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SAPProduct_TenantId");
        });

        modelBuilder.Entity<socialretailer_SAPSerial>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("socialretailer_SAPSerial", tb =>
                {
                    tb.HasTrigger("trigger_test_createSellIn");
                    tb.HasTrigger("trigger_test_isMt");
                });

            entity.HasIndex(e => e.CreationTime, "IX_SAPSerial_partitioncol").IsClustered();

            entity.HasIndex(e => e.ItemCode, "IX_socialretailer_SAPSerial_ItemCode");

            entity.HasIndex(e => new { e.CreationTime, e.ReturnType }, "IX_socialretailer_SAPSerial_ReturnType");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SAPSerial_Serial");

            entity.HasIndex(e => new { e.SerialType, e.RegionLevel1 }, "IX_socialretailer_SAPSerial_SerialType_RegionLevel1");

            entity.HasIndex(e => new { e.CreationTime, e.Year }, "missing_index_79");

            entity.Property(e => e.IsSellInStatus).HasMaxLength(1);
            entity.Property(e => e.IsSellOutStatus).HasMaxLength(1);
            entity.Property(e => e.ItemCode).HasMaxLength(100);
            entity.Property(e => e.RegionLevel1).HasMaxLength(255);
            entity.Property(e => e.ReturnType).HasMaxLength(40);
            entity.Property(e => e.Serial).HasMaxLength(100);
        });

        modelBuilder.Entity<socialretailer_SAPSerial_BK>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_SAPSerial_BK");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.IsSellInStatus).HasMaxLength(1);
            entity.Property(e => e.IsSellOutStatus).HasMaxLength(1);
            entity.Property(e => e.ItemCode).HasMaxLength(100);
            entity.Property(e => e.RegionLevel1).HasMaxLength(255);
            entity.Property(e => e.ReturnType).HasMaxLength(40);
            entity.Property(e => e.Serial).HasMaxLength(100);
            entity.Property(e => e.SerialType).HasMaxLength(450);
        });

        modelBuilder.Entity<socialretailer_Sale>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("socialretailer_Sale");

            entity.HasIndex(e => new { e.CreationTime, e.Serial }, "IX_Sale_Serial_Filter");

            entity.HasIndex(e => e.CreationTime, "IX_Sale_partitioncol").IsClustered();

            entity.HasIndex(e => e.CreationTime, "IX_socialretailer_Sale_CreationTime");

            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_Sale_MemberCode");

            entity.HasIndex(e => new { e.CreationTime, e.PhoneNumber }, "IX_socialretailer_Sale_PhoneNumber");

            entity.HasIndex(e => e.ReferenceId, "IX_socialretailer_Sale_ReferenceId");

            entity.HasIndex(e => new { e.CreationTime, e.ReturnType }, "IX_socialretailer_Sale_ReturnType");

            entity.HasIndex(e => e.RollBackFrom, "IX_socialretailer_Sale_RollBackFrom");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_Sale_Serial");

            entity.HasIndex(e => new { e.CreationTime, e.SerialType }, "IX_socialretailer_Sale_SerialType");

            entity.HasIndex(e => e.Status, "IX_socialretailer_Sale_Status");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_Sale_TenantId");

            entity.HasIndex(e => new { e.CreationTime, e.SaleType }, "missing_index_372");

            entity.HasIndex(e => new { e.CreationTime, e.SaleType }, "missing_index_441");

            entity.HasIndex(e => new { e.CreationTime, e.IsDeleted, e.SaleType, e.SystemPoint }, "missing_index_62");

            entity.Property(e => e.CampaignCodes).HasMaxLength(512);
            entity.Property(e => e.CampaignNames).HasMaxLength(512);
            entity.Property(e => e.Model).HasMaxLength(450);
            entity.Property(e => e.PaymentNotes).HasMaxLength(512);
            entity.Property(e => e.ProductCode).HasMaxLength(450);
            entity.Property(e => e.ProductName).HasMaxLength(450);
            entity.Property(e => e.ReferenceId).HasMaxLength(64);
            entity.Property(e => e.ReturnType).HasMaxLength(40);
            entity.Property(e => e.SAPCode).HasMaxLength(450);
            entity.Property(e => e.SystemCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SystemPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VehicleNumber).HasMaxLength(450);
        });

        modelBuilder.Entity<socialretailer_SaleHistory>(entity =>
        {
            entity.ToTable("socialretailer_SaleHistory");

            entity.HasIndex(e => e.CreationTime, "IX_socialretailer_SaleHistory_CreationTime");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SaleHistory_Serial");

            entity.Property(e => e.MemberCode).HasMaxLength(450);
            entity.Property(e => e.ProductCode).HasMaxLength(450);
            entity.Property(e => e.ReferenceId).HasMaxLength(450);
            entity.Property(e => e.SaleType).HasMaxLength(450);
            entity.Property(e => e.VehicleNumber).HasMaxLength(450);
        });

        modelBuilder.Entity<socialretailer_SaleOrder>(entity =>
        {
            entity.ToTable("socialretailer_SaleOrder");
        });

        modelBuilder.Entity<socialretailer_SaleOrderDetail>(entity =>
        {
            entity.ToTable("socialretailer_SaleOrderDetail");
        });

        modelBuilder.Entity<socialretailer_SalesDataBaseline>(entity =>
        {
            entity.HasKey(e => e.Serial).HasName("PK__socialre__1A00E092951C2AFB");

            entity.ToTable("socialretailer_SalesDataBaseline");

            entity.Property(e => e.Serial).HasMaxLength(255);
            entity.Property(e => e.DeptName1).HasMaxLength(255);
            entity.Property(e => e.DeptName2).HasMaxLength(255);
            entity.Property(e => e.DeptName3).HasMaxLength(255);
            entity.Property(e => e.DistributorCode).HasMaxLength(255);
            entity.Property(e => e.DistributorName).HasMaxLength(255);
            entity.Property(e => e.DistributorPhoneNumber).HasMaxLength(255);
            entity.Property(e => e.DistributorProvinceCode).HasMaxLength(255);
            entity.Property(e => e.DistributorProvinceName).HasMaxLength(255);
            entity.Property(e => e.DistributorSellthruDate).HasColumnType("datetime");
            entity.Property(e => e.ExportDate).HasColumnType("datetime");
            entity.Property(e => e.MemberCode).HasMaxLength(255);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.MemberPhoneNumber).HasMaxLength(255);
            entity.Property(e => e.MemberProvinceCode).HasMaxLength(255);
            entity.Property(e => e.MemberProvinceName).HasMaxLength(255);
            entity.Property(e => e.PaymentName).HasMaxLength(255);
            entity.Property(e => e.ProductCode).HasMaxLength(255);
            entity.Property(e => e.SalesmanCode).HasMaxLength(255);
            entity.Property(e => e.SalesmanName).HasMaxLength(255);
            entity.Property(e => e.SalesmanPhoneNumber).HasMaxLength(255);
            entity.Property(e => e.SalesmanProvinceCode).HasMaxLength(255);
            entity.Property(e => e.SalesmanProvinceName).HasMaxLength(255);
            entity.Property(e => e.SellInDate).HasColumnType("datetime");
            entity.Property(e => e.SellOutDate).HasColumnType("datetime");
            entity.Property(e => e.VipShopCode).HasMaxLength(255);
            entity.Property(e => e.VipShopName).HasMaxLength(255);
            entity.Property(e => e.VipShopPhoneNumber).HasMaxLength(255);
            entity.Property(e => e.VipShopProvinceCode).HasMaxLength(255);
            entity.Property(e => e.VipShopProvinceName).HasMaxLength(255);
            entity.Property(e => e.VipShopSellthruDate).HasColumnType("datetime");
            entity.Property(e => e.WarrantyRegisterDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<socialretailer_SalesDatum>(entity =>
        {
            entity.HasIndex(e => e.CreationTime, "IX_socialretailer_SalesData_CreationTime");

            entity.HasIndex(e => e.DeptCodeL6, "IX_socialretailer_SalesData_DeptCodeL6");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SalesData_Serial");

            entity.Property(e => e.CampaignCodes).HasMaxLength(512);
            entity.Property(e => e.CampaignNames).HasMaxLength(512);
            entity.Property(e => e.DeptCodeL1).HasMaxLength(450);
            entity.Property(e => e.DeptCodeL2).HasMaxLength(450);
            entity.Property(e => e.DeptCodeL3).HasMaxLength(450);
            entity.Property(e => e.DeptCodeL4).HasMaxLength(450);
            entity.Property(e => e.DeptCodeL5).HasMaxLength(450);
            entity.Property(e => e.DistributorCode).HasMaxLength(450);
            entity.Property(e => e.DistributorProvinceCode).HasMaxLength(450);
            entity.Property(e => e.DistrictName).HasMaxLength(450);
            entity.Property(e => e.MBSMembercode).HasMaxLength(20);
            entity.Property(e => e.MBSPhone).HasMaxLength(20);
            entity.Property(e => e.MBSProvince).HasMaxLength(20);
            entity.Property(e => e.MBSProvinceName).HasMaxLength(500);
            entity.Property(e => e.MSBName).HasMaxLength(500);
            entity.Property(e => e.MemberCode).HasMaxLength(450);
            entity.Property(e => e.MemberProvinceCode).HasMaxLength(450);
            entity.Property(e => e.ProductCode).HasMaxLength(450);
            entity.Property(e => e.RetailerCode).HasMaxLength(450);
            entity.Property(e => e.SaleType).HasMaxLength(450);
            entity.Property(e => e.SalesmanCode).HasMaxLength(450);
            entity.Property(e => e.SalesmanProvinceCode).HasMaxLength(450);
            entity.Property(e => e.SellInCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SellOutCoin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SellOutPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.WardCode).HasMaxLength(450);
        });

        modelBuilder.Entity<socialretailer_Salesman>(entity =>
        {
            entity.ToTable("socialretailer_Salesman");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_Salesman_TenantId");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.MasterNameUnSign).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Password).HasMaxLength(32);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.SalesmanName).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_SerialOutSAP>(entity =>
        {
            entity.ToTable("socialretailer_SerialOutSAP");

            entity.HasIndex(e => e.ProductCode, "IX_socialretailer_SerialOutSAP_ProductCode");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SerialOutSAP_Serial");

            entity.HasIndex(e => e.SerialType, "IX_socialretailer_SerialOutSAP_SerialType");

            entity.HasIndex(e => e.Year, "IX_socialretailer_SerialOutSAP_Year");

            entity.HasIndex(e => e.IsScanOut, "missing_index_280");

            entity.Property(e => e.Serial).HasMaxLength(100);
        });

        modelBuilder.Entity<socialretailer_SerialOutSAPHistory>(entity =>
        {
            entity.ToTable("socialretailer_SerialOutSAPHistory");

            entity.HasIndex(e => e.CreationTime, "IX_socialretailer_SerialOutSAPHistory_CreationTime");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SerialOutSAPHistory_Serial");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SerialOutSAPHistory_TenantId");

            entity.Property(e => e.Serial).HasMaxLength(100);
        });

        modelBuilder.Entity<socialretailer_SerialProducer>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_SerialProducer");

            entity.HasIndex(e => e.MonthYear, "IX_socialretailer_SerialProducer_MonthYear");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Serial).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_SerialProducer2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("socialretailer_SerialProducer2");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SerialProducer_Serial");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Serial).HasMaxLength(64);
        });

        modelBuilder.Entity<socialretailer_SerialProducerScanLog>(entity =>
        {
            entity.ToTable("socialretailer_SerialProducerScanLog");

            entity.HasIndex(e => e.ActivationCode, "IX_socialretailer_SerialProducerScanLog_ActivationCode");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SerialProducerScanLog_Serial");
        });

        modelBuilder.Entity<socialretailer_SerialTypeChangeHistory>(entity =>
        {
            entity.ToTable("socialretailer_SerialTypeChangeHistory");

            entity.HasIndex(e => e.Serial, "IX_socialretailer_SerialTypeChangeHistory_Serial");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SerialTypeChangeHistory_TenantId");

            entity.Property(e => e.CreatorName).HasMaxLength(255);
            entity.Property(e => e.DocNum).HasMaxLength(255);
            entity.Property(e => e.Plant).HasMaxLength(40);
            entity.Property(e => e.ProductCode).HasMaxLength(450);
            entity.Property(e => e.ReferFrom).HasMaxLength(255);
            entity.Property(e => e.SerialType).HasMaxLength(450);
        });

        modelBuilder.Entity<socialretailer_SocialMessage>(entity =>
        {
            entity.ToTable("socialretailer_SocialMessage");

            entity.HasIndex(e => e.Id, "IX_socialretailer_SocialMessage_Id");

            entity.HasIndex(e => e.RetailerCode, "IX_socialretailer_SocialMessage_RetailerCode");

            entity.HasIndex(e => e.Status, "IX_socialretailer_SocialMessage_Status");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SocialMessage_TenantId");

            entity.Property(e => e.Content).HasMaxLength(2000);
            entity.Property(e => e.FromUserID).HasMaxLength(255);
            entity.Property(e => e.MessageType).HasMaxLength(20);
            entity.Property(e => e.RetailerCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<socialretailer_Survey>(entity =>
        {
            entity.ToTable("socialretailer_Survey");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_Survey_TenantId");
        });

        modelBuilder.Entity<socialretailer_SurveyQuestion>(entity =>
        {
            entity.ToTable("socialretailer_SurveyQuestion");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SurveyQuestion_TenantId");
        });

        modelBuilder.Entity<socialretailer_SurveyResult>(entity =>
        {
            entity.ToTable("socialretailer_SurveyResult");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SurveyResult_TenantId");
        });

        modelBuilder.Entity<socialretailer_SurveyResultDetail>(entity =>
        {
            entity.ToTable("socialretailer_SurveyResultDetail");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_SurveyResultDetail_TenantId");
        });

        modelBuilder.Entity<socialretailer_UpdateProfileRequestHistory>(entity =>
        {
            entity.ToTable("socialretailer_UpdateProfileRequestHistory");

            entity.HasIndex(e => e.MemberCode, "IX_socialretailer_UpdateProfileRequestHistory_MemberCode");

            entity.Property(e => e.AccountCode).HasMaxLength(40);
            entity.Property(e => e.AccumulationPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AccumulationPointSellIn).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AccumulationPointSellOut).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ActualRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(2000);
            entity.Property(e => e.BankAccountName).HasMaxLength(255);
            entity.Property(e => e.BankAccountNumber).HasMaxLength(40);
            entity.Property(e => e.BankBranchName).HasMaxLength(255);
            entity.Property(e => e.BankName).HasMaxLength(255);
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BossName).HasMaxLength(255);
            entity.Property(e => e.BrowserCode).HasMaxLength(40);
            entity.Property(e => e.BusinessType).HasMaxLength(255);
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CurrentCoin).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CurrentPoint).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.CustomerCode).HasMaxLength(40);
            entity.Property(e => e.DeptCode).HasMaxLength(200);
            entity.Property(e => e.DeviceNameCode).HasMaxLength(40);
            entity.Property(e => e.DistributorCode).HasMaxLength(40);
            entity.Property(e => e.DistributorName).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.ExpiringCoin).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.IdentificationCardBackImage).HasMaxLength(225);
            entity.Property(e => e.IdentificationCardFrontImage).HasMaxLength(225);
            entity.Property(e => e.IdentificationCardNumber).HasMaxLength(40);
            entity.Property(e => e.InterestOf).HasMaxLength(255);
            entity.Property(e => e.LAT).HasMaxLength(40);
            entity.Property(e => e.LNG).HasMaxLength(40);
            entity.Property(e => e.LegalPersonal).HasMaxLength(100);
            entity.Property(e => e.LegalPersonalName).HasMaxLength(100);
            entity.Property(e => e.LockedType).HasMaxLength(4);
            entity.Property(e => e.MemberCard).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MissingRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.NationalityCode).HasMaxLength(40);
            entity.Property(e => e.Note1).HasMaxLength(255);
            entity.Property(e => e.Note2).HasMaxLength(255);
            entity.Property(e => e.Note3).HasMaxLength(255);
            entity.Property(e => e.Note4).HasMaxLength(255);
            entity.Property(e => e.Note5).HasMaxLength(255);
            entity.Property(e => e.OccupationCode).HasMaxLength(40);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.OutletType).HasMaxLength(40);
            entity.Property(e => e.PID).HasMaxLength(20);
            entity.Property(e => e.PINCode).HasMaxLength(200);
            entity.Property(e => e.Password).HasMaxLength(32);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.PointToKeepRank).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.PointToNextRank).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RankCode).HasMaxLength(40);
            entity.Property(e => e.RankPropose).HasMaxLength(40);
            entity.Property(e => e.ReferralCode).HasMaxLength(40);
            entity.Property(e => e.RegionCode).HasMaxLength(255);
            entity.Property(e => e.RequestCode).HasMaxLength(64);
            entity.Property(e => e.SAPCode).HasMaxLength(40);
            entity.Property(e => e.SalesChannel).HasMaxLength(40);
            entity.Property(e => e.SalesmanCode).HasMaxLength(40);
            entity.Property(e => e.SourceID).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.StoreType).HasMaxLength(30);
            entity.Property(e => e.SupervisorCode).HasMaxLength(40);
            entity.Property(e => e.SupervisorName).HasMaxLength(255);
            entity.Property(e => e.TargetRevenue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxCode).HasMaxLength(40);
            entity.Property(e => e.TypeOfDeviceCode).HasMaxLength(40);
            entity.Property(e => e.Ward).HasMaxLength(50);
            entity.Property(e => e.WarehouseAddress).HasMaxLength(255);
            entity.Property(e => e.ZaloName).HasMaxLength(255);
        });

        modelBuilder.Entity<socialretailer_UserImporting>(entity =>
        {
            entity.ToTable("socialretailer_UserImporting");

            entity.HasIndex(e => e.UserId, "IX_socialretailer_UserImporting_UserId");
        });

        modelBuilder.Entity<socialretailer_VisitPlanDetail>(entity =>
        {
            entity.ToTable("socialretailer_VisitPlanDetail");

            entity.HasIndex(e => e.CUST_CD, "IX_socialretailer_VisitPlanDetail_CUST_CD");

            entity.HasIndex(e => e.CYCLE_CD, "IX_socialretailer_VisitPlanDetail_CYCLE_CD");

            entity.HasIndex(e => e.SLSMAN_CD, "IX_socialretailer_VisitPlanDetail_SLSMAN_CD");

            entity.HasIndex(e => e.TenantId, "IX_socialretailer_VisitPlanDetail_TenantId");

            entity.HasIndex(e => e.VISIT_DT, "IX_socialretailer_VisitPlanDetail_VISIT_DT");

            entity.Property(e => e.CUST_CD).HasMaxLength(50);
            entity.Property(e => e.CYCLE_CD).HasMaxLength(50);
            entity.Property(e => e.DIST_CD).HasMaxLength(50);
            entity.Property(e => e.DUPLICATE_IND).HasMaxLength(10);
            entity.Property(e => e.RS_IND).HasMaxLength(10);
            entity.Property(e => e.SLSMAN_CD).HasMaxLength(50);
            entity.Property(e => e.SYNCFLAG).HasMaxLength(10);
            entity.Property(e => e.SYNCOPERATION).HasMaxLength(10);
            entity.Property(e => e.UPLDW_STATUS).HasMaxLength(10);
        });

        modelBuilder.Entity<socialshopper_ShopperInfo>(entity =>
        {
            entity.ToTable("socialshopper_ShopperInfo");

            entity.HasIndex(e => e.TenantId, "IX_socialshopper_ShopperInfo_TenantId");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(2000);
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CurrentPoint).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.MemberCard).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameUnSign).HasMaxLength(255);
            entity.Property(e => e.NationalityCode).HasMaxLength(40);
            entity.Property(e => e.PID).HasMaxLength(20);
            entity.Property(e => e.PINCode).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.RankCode).HasMaxLength(40);
            entity.Property(e => e.RankPropose).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Ward).HasMaxLength(50);
        });

        modelBuilder.Entity<socialshopper_SubmittedSO>(entity =>
        {
            entity.ToTable("socialshopper_SubmittedSO");

            entity.HasIndex(e => e.TenantId, "IX_socialshopper_SubmittedSO_TenantId");

            entity.Property(e => e.ChatID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(255);
            entity.Property(e => e.SOCode).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TopupAmount).HasColumnType("decimal(12, 3)");
        });

        modelBuilder.Entity<socialshopper_UploadedInvoice>(entity =>
        {
            entity.ToTable("socialshopper_UploadedInvoice");

            entity.HasIndex(e => e.TenantId, "IX_socialshopper_UploadedInvoice_TenantId");

            entity.Property(e => e.ChatID).HasMaxLength(40);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.ImageThumbnailLink).HasMaxLength(2000);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(255);
            entity.Property(e => e.ReferenceID).HasMaxLength(40);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<surveys_SurveyAnswer>(entity =>
        {
            entity.ToTable("surveys_SurveyAnswer");

            entity.HasIndex(e => e.TenantId, "IX_surveys_SurveyAnswer_TenantId");

            entity.Property(e => e.AnswerCode).HasMaxLength(40);
            entity.Property(e => e.ContentEN).HasMaxLength(1000);
            entity.Property(e => e.ContentVN).HasMaxLength(1000);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.QuestionCode).HasMaxLength(40);
            entity.Property(e => e.SurveyCode).HasMaxLength(40);
        });

        modelBuilder.Entity<surveys_SurveyInfo>(entity =>
        {
            entity.ToTable("surveys_SurveyInfo");

            entity.HasIndex(e => e.TenantId, "IX_surveys_SurveyInfo_TenantId");

            entity.Property(e => e.Channel).HasMaxLength(20);
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Cron).HasMaxLength(20);
            entity.Property(e => e.DescriptionEN).HasMaxLength(1000);
            entity.Property(e => e.DescriptionVN).HasMaxLength(1000);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OccurType).HasMaxLength(10);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceType).HasMaxLength(20);
        });

        modelBuilder.Entity<surveys_SurveyQuestion>(entity =>
        {
            entity.ToTable("surveys_SurveyQuestion");

            entity.HasIndex(e => e.TenantId, "IX_surveys_SurveyQuestion_TenantId");

            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.ContentEN).HasMaxLength(4000);
            entity.Property(e => e.ContentVN).HasMaxLength(4000);
            entity.Property(e => e.ImageHaft_Link).HasMaxLength(4000);
            entity.Property(e => e.ImageNone_Link).HasMaxLength(4000);
            entity.Property(e => e.Image_Full_Link).HasMaxLength(4000);
            entity.Property(e => e.QuestionType).HasMaxLength(20);
            entity.Property(e => e.SurveyCode).HasMaxLength(40);
        });

        modelBuilder.Entity<surveys_SurveyResponse>(entity =>
        {
            entity.ToTable("surveys_SurveyResponse");

            entity.HasIndex(e => e.TenantId, "IX_surveys_SurveyResponse_TenantId");

            entity.Property(e => e.AnswerCode).HasMaxLength(40);
            entity.Property(e => e.AnswerContent).HasMaxLength(1000);
            entity.Property(e => e.Channel).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.ImageLink).HasMaxLength(2000);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.MemberName).HasMaxLength(255);
            entity.Property(e => e.MessageID).HasMaxLength(50);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.QuestionCode).HasMaxLength(40);
            entity.Property(e => e.QuestionContent).HasMaxLength(4000);
            entity.Property(e => e.QuestionType).HasMaxLength(20);
            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.Property(e => e.SurveyCode).HasMaxLength(40);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<surveys_SurveyTargetAudience>(entity =>
        {
            entity.ToTable("surveys_SurveyTargetAudience");

            entity.HasIndex(e => e.TenantId, "IX_surveys_SurveyTargetAudience_TenantId");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TargetAudienceName).HasMaxLength(255);
        });

        modelBuilder.Entity<surveys_SurveyTargetAudienceDetail>(entity =>
        {
            entity.ToTable("surveys_SurveyTargetAudienceDetail");

            entity.HasIndex(e => e.TenantId, "IX_surveys_SurveyTargetAudienceDetail_TenantId");

            entity.Property(e => e.CommunicationChannel).HasMaxLength(4000);
            entity.Property(e => e.CommunicationLanguage).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FacebookID).HasMaxLength(40);
            entity.Property(e => e.MemberCode).HasMaxLength(40);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OutletCode).HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ZaloChatID).HasMaxLength(20);
        });

        modelBuilder.Entity<tbl_Basline_Sales_byCurrentYear>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tbl_Basline_Sales_byCurrentYear");

            entity.Property(e => e.Coin).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.DepartmentLevel1).HasMaxLength(255);
            entity.Property(e => e.MemberCode).HasMaxLength(450);
            entity.Property(e => e.Point).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.SaleType).HasMaxLength(450);
        });

        modelBuilder.Entity<test>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("test");

            entity.Property(e => e.test1).HasColumnName("test");
        });

        modelBuilder.Entity<tmp_activecode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tmp_activecode");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .IsUnicode(false);
        });

        modelBuilder.Entity<tmpdi022022>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tmpdi022022");

            entity.Property(e => e.Mien).HasMaxLength(255);
            entity.Property(e => e.Mã_NPP)
                .HasMaxLength(255)
                .HasColumnName("Mã NPP");
            entity.Property(e => e.Ngày_xuất_kho)
                .HasMaxLength(255)
                .HasColumnName("Ngày xuất kho");
            entity.Property(e => e.STT).HasMaxLength(255);
            entity.Property(e => e.Serial).HasMaxLength(255);
            entity.Property(e => e.Số_DO)
                .HasMaxLength(255)
                .HasColumnName("Số DO");
            entity.Property(e => e.Số_XE)
                .HasMaxLength(255)
                .HasColumnName("Số XE");
        });

        modelBuilder.Entity<tmpdis02202202>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tmpdis02202202");

            entity.Property(e => e.Mã_NPP)
                .HasMaxLength(255)
                .HasColumnName("Mã NPP");
            entity.Property(e => e.Ngày_xuất_kho)
                .HasMaxLength(255)
                .HasColumnName("Ngày xuất kho");
            entity.Property(e => e.STT).HasMaxLength(255);
            entity.Property(e => e.Serial).HasMaxLength(255);
            entity.Property(e => e.Số_DO)
                .HasMaxLength(255)
                .HasColumnName("Số DO");
            entity.Property(e => e.Số_XE)
                .HasMaxLength(255)
                .HasColumnName("Số XE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
