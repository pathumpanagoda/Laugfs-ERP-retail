using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;
namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository repository, IMapper mapper)
        {
            _notificationRepository = repository;
            _mapper = mapper;
        }
        public async Task<Response<IEnumerable<Notification>>> GetNotificationByUserIdAsync(int userId)
        {
            IEnumerable<Model.Notification> items = await _notificationRepository.GetNotificationByUserIdAsync(userId);
            IEnumerable<Notification> dataItems = _mapper.Map<IEnumerable<Notification>>(items);

            return new Response<IEnumerable<Notification>>() { Data = dataItems, Status = 0 };
        }

        public async Task UpdateNotificationAsync(int notificationId, int modifiedUserId, DateTime viewedDatetime)
        {
            await _notificationRepository.UpdateNotificationAsync(notificationId, modifiedUserId, viewedDatetime);
        }
        public async Task UpdateAllNotificatonAsync(int modifiedUserId, DateTime viewedDatetime)
        {
            await _notificationRepository.UpdateAllNotificatonAsync(modifiedUserId, viewedDatetime);
        }

    }
}
