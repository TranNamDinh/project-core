using Casper.Library.FireBase.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.Interfaces
{
    public interface INotificationService
    {
        Task SendNotification(NotificationContent content, string? referenceCode= null);
    }
}
