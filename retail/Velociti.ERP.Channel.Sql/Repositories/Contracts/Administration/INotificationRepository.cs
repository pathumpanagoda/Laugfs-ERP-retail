using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetNotificationByUserIdAsync(int userId);

        Task UpdateNotificationAsync(int notificationId, int modifiedUserId, DateTime viewedDatetime);

        Task UpdateAllNotificatonAsync(int modifiedUserId, DateTime viewedDatetime);

    }
}
