using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseReturnRepository
    {
        Task<IEnumerable<PurchaseReturn>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<PurchaseReturn> GetByIdAsync(int purchaseReturnId);
        Task SaveAsync(PurchaseReturn purchaseReturn);
        Task SubmitAsync(int purchaseReturnId, int? modifiedUserId);
        Task CancelAsync(int purchaseReturnId, int? modifiedUserId);
        Task ReverseAsync(int purchaseReturnId, int? modifiedUserId);
        Task ConvertAsync(PurchaseReturn purchaseReturn);
        Task<PurchaseReturn> GetToConvertByIdAsync(int purchaseReturnId);
    }
}