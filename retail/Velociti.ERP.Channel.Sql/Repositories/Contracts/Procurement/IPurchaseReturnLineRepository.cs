using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseReturnLineRepository
    {
        Task AddRangeAsync(IEnumerable<PurchaseReturnLine> purchaseReturnLines);
        Task RemoveRangeAsync(IEnumerable<int> purchaseReturnLineIds);
        Task<IEnumerable<PurchaseReturnLine>> GetByHeaderIdAsync(int purchaseReturnId);
        Task<IEnumerable<PurchaseReturnLine>> GetPurchaseReturnLinesAsync(int purchaseReturnId);
        Task<IEnumerable<PurchaseReturnLine>> GetPurchaseReturnLineDetailsAsync(int purchaseReturnId, int productId);    
    }
}
