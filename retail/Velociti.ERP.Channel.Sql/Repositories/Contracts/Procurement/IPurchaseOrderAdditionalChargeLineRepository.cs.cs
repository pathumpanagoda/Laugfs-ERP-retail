using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseOrderAdditionalChargeLineRepository
    {
        Task AddRangeAsync(IEnumerable<PurchaseOrderAdditionalChargeLine> purchaseOrderAdditionalChargeLines);
        Task RemoveRangeAsync(IEnumerable<PurchaseOrderAdditionalChargeLine> purchaseOrderAdditionalChargeLines);
    }
}
