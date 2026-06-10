using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IExchangeOrderLineRepository
    {
        Task AddRangeAsync(IEnumerable<ExchangeOrderLine> exchangeOrderLines);
        Task RemoveRangeAsync(IEnumerable<int> exchangeOrderLineIds);
        Task<IEnumerable<ExchangeOrderLine>> GetByHeaderIdAsync(int exchangeOrderId);
    }
}
