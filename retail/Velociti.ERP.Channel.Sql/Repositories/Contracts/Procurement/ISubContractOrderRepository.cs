using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface ISubContractOrderRepository
    {
        Task<IEnumerable<SubContractOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<SubContractOrder> GetByIdAsync(int subContractOrderId);
        Task<SubContractOrder> GetByDocNumberAsync(int companyId, string docNumber);
        Task SaveAsync(SubContractOrder subContractOrder);
        Task SubmitAsync(SubContractOrder subContractOrder);
        Task CancelAsync(SubContractOrder subContractOrder);
        Task<SubContractOrder> GetByIdToConvertAsync(int subContractOrderId);
        Task ConvertAsync(SubContractOrder subContractOrder);
    }
}
