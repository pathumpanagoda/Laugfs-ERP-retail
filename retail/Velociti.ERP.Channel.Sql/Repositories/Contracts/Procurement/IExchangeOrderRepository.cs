using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IExchangeOrderRepository
    {
        Task<IEnumerable<ExchangeOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<ExchangeOrder> GetByIdAsync(int exchangeOrderId);
        Task SaveAsync(ExchangeOrder exchangeOrder);
        Task SubmitAsync(ExchangeOrder exchangeOrder);
        Task CancelAsync(ExchangeOrder exchangeOrder);
        Task ReverseAsync(int exchangeOrderId, int? modifiedUserId);
        Task<ExchangeOrder> GetByIdToConvertAsync(int exchangeOrderId);
        Task ConvertAsync(ExchangeOrder exchangeOrder);
        Task SendForApprovalAsync(int exchangeOrderId, int companyId, int userId);
        Task<IEnumerable<Domain.Entities.Procurement.ExchangeOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
        Task CopyAsync(int exchangeOrderId, int modifiedUserId);
    }
}
