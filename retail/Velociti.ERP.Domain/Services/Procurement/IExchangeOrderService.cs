using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IExchangeOrderService
    {
        Task<IEnumerable<ExchangeOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<ExchangeOrder> GetByIdAsync(int exchangeOrderId);
        Task SaveAsync(ExchangeOrder exchangeOrder);
        Task SubmitAsync(ExchangeOrder exchangeOrder);
        Task CancelAsync(ExchangeOrder exchangeOrder);
        Task ReverseAsync(ExchangeOrder exchangeOrder);
        Task SendForApprovalAsync(int exchangeOrderId, int companyId, int userId);
        Task<IEnumerable<ExchangeOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(ExchangeOrder exchangeOrder);
        Task CopyAsync(int exchangeOrderId, int modifiedUserId);
    }
}
