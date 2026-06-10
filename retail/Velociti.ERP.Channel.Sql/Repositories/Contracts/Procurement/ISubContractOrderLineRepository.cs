using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface ISubContractOrderLineRepository
    {
        Task AddRangeAsync(IEnumerable<SubContractOrderLine> subContractOrderLines);
        Task<IEnumerable<SubContractOrderLine>> GetSubmittedLinesAsync(int companyId, DateTime startDate, DateTime endDate);
        Task RemoveRangeAsync(IEnumerable<SubContractOrderLine> subContractOrderLines);
        Task<IEnumerable<SubContractOrderLine>> GetByHeaderIdAsync(int subContractOrderId);
        Task<IEnumerable<SubContractOrderLine>> GetSelectedLinesAsync(List<int> subContractOrderLineIds);
        Task<SubContractOrderLine> GetByIdAsync(int subContractOrderId);
        void UpdateDelivery(int id, DateTime? deliveryDate);
    }
}
