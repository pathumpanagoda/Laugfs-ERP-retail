using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IPurchaseOrderLineService
    {
        Task<IEnumerable<PurchaseOrderLine>> GetAsync(int purchaseOrderId, int companyId);
        Task SaveAsync(PurchaseOrderLine purchaseOrderLine);
        Task DeleteAsync(int id);
        Task<PurchaseOrderLine> GetLastPurchaseDetailsByProduct(int productId);
    }
}
