using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IPurchaseOrderService
    {
        Task<PurchaseOrder> FindByIdAsync(int id);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int supplierId);
        Task<IEnumerable<PurchaseOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task GeneratePurchaseOrderAsync(PurchaseOrder purchaseOrder);
        Task SaveAsync(PurchaseOrder purchaseOrder);
        Task CancelAsync(int purchaseOrderId, int modifiedUserId, string remarks = null);
        Task SubmitAsync(int purchaseOrderId, int modifiedUserId);
        Task CopyAsync(int purchaseOrderId, int modifiedUserId);
        Task UpdateStatusAsync(int purchaseOrderId, byte statusEnum, DateTime? expectedDate, int modifiedUserId);
        Task<int> ConvertAsync(PurchaseOrder purchaseOrder);
        Task<int> ConvertToGRNAsync(int purchaseOrderId, int modifiedUserId);
        Task<IEnumerable<PurchaseOrder>> GetAllByUserId(int companyId, int userId);
        Task ReverseAsync(int purchaseOrderId, int? modifiedUserId);
        Task SendForApprovalAsync(int purchaseOrderId, int companyId, int userId, byte typeEnum);
        Task<IEnumerable<PurchaseOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task UpdateWorkFlowStatusAsync(PurchaseOrder purchaseOrder);

        Task<int> CreatePurchaseOrderFromPRDocNumbers(string prDocNumbers, int userId);
    }
}