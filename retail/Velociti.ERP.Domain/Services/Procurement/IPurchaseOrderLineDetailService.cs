using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IPurchaseOrderLineDetailService
    {
        Task<IEnumerable<PurchaseOrderLineDetail>> GetAsync(int purchaseOrderLineId);  
        Task<PurchaseOrderLineDetail> AddPurchaseOrderLineDetailAsync(PurchaseOrderLineDetail purchaseOrderLineDetail);
        Task<IEnumerable<PurchaseOrderLineDetail>> GetSubmittedLineDetailsAsync(int companyId);
        Task<IEnumerable<PurchaseOrderLineDetail>> GetSelectedLineDetailsAsync(List<int> purchaseOrderLineIds, int companyId);
        Task SaveAsync(PurchaseOrderLineDetail purchaseOrderLineDetail);
        Task DeleteAsync(int id);
    }
}
