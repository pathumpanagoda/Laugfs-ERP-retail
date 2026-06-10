using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IInboundLoanLineRepository
    {
        Task AddRangeAsync(IEnumerable<LoanOrderLine> loanOrderLines);
        Task RemoveRangeAsync(IEnumerable<int> loanOrderLineIds);
        Task<IEnumerable<LoanOrderLine>> GetByHeaderIdAsync(int loanOrderId);
        Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId);
    }
}
