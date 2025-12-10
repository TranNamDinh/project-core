using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Domain.Shared.Consts
{
    public class ConsumerDBConsts
    {
    }

    public class ConditionNameConsts
    {
        public const string PurchasePeriod = "PurchasePeriod";
        public const string PurchaseAmountPerReceipt = "PurchaseAmountPerReceipt";
        public const string Division = "Division";
        public const string Department = "Department";
        public const string Class = "Class";
        public const string Brand = "Brand";
        public const string LastPurchaseDate = "LastPurchaseDate";
        public const string RegisterDate = "RegisterDate";
        public const string CurrentPoint = "CurrentPoint";
        public const string CurrentCoin = "CurrentCoin";
        public const string MemberCode = "MemberCode";
        public const string Birthday = "Birthday";
        public const string Age = "Age";
        public const string District = "District";
        public const string Ward = "Ward";
        public const string City = "City";
        public const string Gender = "Gender";
        public const string CurrentRank = "CurrentRank";
        public const string TotalAmount = "TotalAmount";
        public const string PaymentMethod = "PaymentMethod";
        public const string SalesRegion = "SalesRegion";
        public const string SalesManagerCode = "SalesManagerCode";
        public const string SalesRepCode = "SalesRepCode";
        public const string RegionCode = "RegionCode";
        public const string LandCode = "LandCode";
        public const string ConsumerType = "ConsumerType";
    }

    public class MetadataKey
    {
        public const string Point = "Point";
        public const string Coin = "Coin";
        public const string RankValidTo = "RankValidTo";
        public const string PointToKeepRank = "PointToKeepRank";
        public const string PointToNextTempRank = "PointToNextTempRank";
        public const string TempRankId = "TempRankId";
        public const string TempPoint = "TempPoint";
        public const string RankId = "RankId";
        public const string ExpiringCoin = "ExpiringCoin";
        public const string ExpiringCoinDate = "ExpiringCoinDate";
        public const string NextRankId = "NextRankId";
        public const string GEO = "GEO";
    }

    public class ConditionTOPSortingConsts
    {
        public const string TotalPurchaseAmount = "TotalPurchaseAmount";
        public const string CurrentPoint = "CurrentPoint";
        public const string CurrentCoin = "CurrentCoin";
        public const string Other = "Other";

    }

    public class OutletTypeConsts
    {
        public const string MemberShop = "MemberShop";
        public const string Distributor = "Distributor";
        public const string VipShop = "VipShop";
        public const string Activator = "Activator";
    }

    public class StatusConst 
    {
        public const string Active = "Active";
        public const string Inactive = "Inactive";
    }

    public enum UpdateStatusAppEnums
    {
        UPDATE_PROFILE = 1,
        UPDATE_BANK,
        UPDATE_ALL,
        OTHER
    }
}
