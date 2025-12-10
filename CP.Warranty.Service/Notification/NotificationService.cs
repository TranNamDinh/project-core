using Casper.Library.FireBase.Interface;
using Casper.Library.FireBase.Model;
using CP.Warranty.Persistence;
using CP.Warranty.Persistence.Data;
using CP.Warranty.Service.DTOs;
using CP.Warranty.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly SysDbWriteContext _sysDbWrite;
        private readonly IPushNotificationManager _pushManager;
        public NotificationService(SysDbWriteContext sysDbWrite, IPushNotificationManager pushManager)
        {
            _sysDbWrite = sysDbWrite;
            _pushManager = pushManager;
        }

        public async Task SendNotification(NotificationContent content, string? referenceCode = null)
        {
            // Log input parameters for debugging
            Console.WriteLine($"=== Firebase Push Notification Debug ===");
            Console.WriteLine($"Title: {content.Title}");
            Console.WriteLine($"Content: {content.Content}");
            Console.WriteLine($"TargetInformation: {content.TargetInformation}");
            Console.WriteLine($"MemberCode: {content.MemberCode}");
            Console.WriteLine($"ExtraValues: {content.ExtraValues}");
            Console.WriteLine($"Data: {content.Data}");
            Console.WriteLine($"==========================================");

            try
            {
                var responses = await _pushManager.SendAsync(content);
                await InsertPushAppTransaction(content, referenceCode);
                Console.WriteLine($"Notification sent successfully. Response: {responses?.Data}");
                //Xóa tokens không thành công trong communicationchanges
                //Lấy thông tin consumer profile để xóa token

                if (!string.IsNullOrEmpty(content.MemberCode))
                {
                    var consumerProfile = await _sysDbWrite.consumerdb_ConsumerProfiles.FirstOrDefaultAsync(x => content.MemberCode == x.MemberCode);

                    var communicationChannels = JsonConvert.DeserializeObject<List<MemberChannelInfoDto>>(consumerProfile.CommunicationChannels);

                    var result = JsonConvert.DeserializeObject<FirebaseResult>(responses.Data);

                    var tokensToRemove = new HashSet<string>(
                        result.Errors.Select(e => e.Token),
                        StringComparer.OrdinalIgnoreCase);

                    communicationChannels.RemoveAll(ch =>
                        ch.ChannelCode.ToLower().Equals("firebase", StringComparison.OrdinalIgnoreCase)
                        && ch.MemberChannelId != null
                        && tokensToRemove.Contains(ch.MemberChannelId));

                    //foreach (var err in result.Errors)
                    //{

                    //    // Xoá token lỗi khỏi communicationChannels
                    //    foreach (var channel in communicationChannels)
                    //    {
                    //        if (channel.ChannelCode.ToLower() == "firebase" && channel.MemberChannelId != null)
                    //        {
                    //            communicationChannels.RemoveAll(v => v.MemberChannelId == err.Token);
                    //        }
                    //    }
                    //}

                    // Lưu lại communicationChannels đã xoá token lỗi
                    consumerProfile.CommunicationChannels = JsonConvert.SerializeObject(communicationChannels);
                    _sysDbWrite.consumerdb_ConsumerProfiles.Update(consumerProfile);
                }
                await _sysDbWrite.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");

                // Log inner exception if exists
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }

            }
        }

        private async Task InsertPushAppTransaction(NotificationContent content, string? referenceCode)
        {
            //write log
            var logData = new notification_AppPushTransaction()
            {
                Title = content.Title,
                TenantId = 1,
                Status = "Sent",
                Content = content.Content,
                Receiver = content.MemberCode,
                Data = content.ExtraValues != null ? content.ExtraValues.ToString() : null,
                ReferenceCode = referenceCode
            };

            await _sysDbWrite.notification_AppPushTransactions.AddAsync(logData);

        }
    }
}
