using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
  public interface IOutboundLoanRepository
    {
        Task<LoanOrder> GetByIdAsync(int loanOrderId);
        Task SaveAsync(LoanOrder serviceInvoice);
        Task<IEnumerable<LoanOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate,int typeEnum);
        Task SubmitAsync(LoanOrder loanOrder);
        Task CancelAsync(LoanOrder loanOrder);
        Task<int> ConvertToShipmentDispatchAsync(LoanOrder loanOrder);
        Task CompleteAsync(LoanOrder loanOrder);
        Task ReverseAsync(LoanOrder loanOrder);
        Task ConvertToGDNAsync(LoanOrder loanOrder);
    }
}
