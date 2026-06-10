using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IQuotationLineRepository
    {
        Task<IEnumerable<QuotationLine>> GetAsync(int quotationId);
        Task SaveAsync(QuotationLine quotationLine);
        Task DeleteAsync(int quotationLineId);
    }
}
