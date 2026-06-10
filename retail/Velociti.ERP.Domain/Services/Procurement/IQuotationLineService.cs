using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IQuotationLineService
    {
        Task<IEnumerable<QuotationLine>> GetAsync(int quotationId);
        Task SaveAsync(QuotationLine quotationLine);
        Task DeleteAsync(QuotationLine quotationLine);
    }
}
