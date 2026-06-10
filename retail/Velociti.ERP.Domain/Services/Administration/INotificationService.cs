
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface INotificationService
    {
        Task<Response<IEnumerable<Notification>>> GetNotificationByUserIdAsync(int userId);

        Task UpdateNotificationAsync(int notificationId, int modifiedUserId, DateTime viewedDatetime);

        Task UpdateAllNotificatonAsync(int modifiedUserId, DateTime viewedDatetime);
    }
}
