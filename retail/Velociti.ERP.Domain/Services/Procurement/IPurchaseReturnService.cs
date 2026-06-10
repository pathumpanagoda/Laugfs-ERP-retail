using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IPurchaseReturnService
    {
        Task<IEnumerable<PurchaseReturn>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<PurchaseReturn> GetByIdAsync(int exchangeOrderId);
        Task SaveAsync(PurchaseReturn purchaseReturn);
        Task SubmitAsync(PurchaseReturn purchaseReturn);
        Task CancelAsync(PurchaseReturn purchaseReturn);
        Task ReverseAsync(PurchaseReturn purchaseReturn);
        Task<PurchaseReturn> GetByGRNIdAsync(int grnId, int companyId);
    }
}