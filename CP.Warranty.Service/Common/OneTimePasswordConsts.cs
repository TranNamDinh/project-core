using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.Common
{
    public class OneTimePasswordConsts
    {
        public const int OTPMinLength = 4;
        public const int OTPMaxLength = 8;

        public const int PhoneNumerMinLength = 0;
        public const int PhoneNumerMaxLength = 40;

        public const int TypeMinLength = 0;
        public const int TypeMaxLength = 40;

        public const int DefaultTimesPerDayToGetOTP = 5;
        public const int DefaultOTPExpirationBaseOnSecond = 180;

        public enum OTPTypeEnum
        {
            CreateNewAccount,
            ResetPassword
        }

        public enum MasterCodeEnum
        {
            OTPSetting,
            OTPTemplate,
            ZaloZNS,
            ZaloZNSToken
        }

        public enum DetailCodeEnum
        {
            /// <summary>
            /// Life time of OTP, base on Second
            /// </summary>
            WaitingTime,

            /// <summary>
            /// Times per day to get OTP
            /// </summary>
            TimestoLock
        }
    }

    public class ZaloEndPoint
    {
        public const string SendMessage = "https://business.openapi.zalo.me/message/template";
        public const string RefreshToken = "https://oauth.zaloapp.com/v4/oa/access_token";
    }
}
