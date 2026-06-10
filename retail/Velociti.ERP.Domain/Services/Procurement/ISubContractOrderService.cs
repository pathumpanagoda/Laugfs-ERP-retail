using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface ISubContractOrderService
    {
        Task<IEnumerable<SubContractOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<SubContractOrder> GetByIdAsync(int subContractOrderId);
        Task SaveAsync(SubContractOrder subContractOrder);
        Task SubmitAsync(SubContractOrder subContractOrder);
        Task CancelAsync(SubContractOrder subContractOrder);
    }
}
