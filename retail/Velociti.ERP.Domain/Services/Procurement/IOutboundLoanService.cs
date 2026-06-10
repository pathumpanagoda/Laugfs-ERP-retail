using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IOutboundLoanService
    {
        Task<LoanOrder> GetByIdAsync(int loanOrderId);
        Task SaveAsync(LoanOrder loanOrder);
        Task<IEnumerable<LoanOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate,int typeEnum);
        Task SubmitAsync(LoanOrder loanOrder);
        Task CancelAsync(LoanOrder loanOrder);
        Task<int> ConvertToShipmentDispatchAsync(LoanOrder loanOrder);
        Task CompleteAsync(LoanOrder loanOrder);
        Task ReverseAsync(LoanOrder loanOrder);
    }
}
