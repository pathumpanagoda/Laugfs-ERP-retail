using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseOrderLineDetailsRepository  
    {
        Task<IEnumerable<PurchaseOrderLineDetail>> GetAsync(int purchaseOrderLineId);  
        Task<IEnumerable<PurchaseOrderLineDetail>> GetSubmittedLineDetailsAsync(int companyId);
        Task<IEnumerable<PurchaseOrderLineDetail>> GetSelectedLineDetailsAsync(List<int> purchaseOrderLineDetailIds);
        Task SaveAsync(PurchaseOrderLineDetail purchaseOrderLineDetail);
        Task DeleteAsync(int id);
    }
}
