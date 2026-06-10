using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseOrderAdditionalChargeRepository
    {
        Task SaveAsync(PurchaseOrderAdditionalCharge puchaseOrderAdditionalCharge);
        Task<PurchaseOrderAdditionalCharge> GetByPuchaseOrderAsync(int purchaseOrderId);
        Task<PurchaseOrderAdditionalCharge> GetByIdAsync(int purchaseOrderAdditionalChargeId);
        Task RemoveAsync(PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge);
    }
}
