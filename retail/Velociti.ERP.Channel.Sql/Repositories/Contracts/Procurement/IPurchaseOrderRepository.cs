using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Channel.Sql.Repositories.Procurement.PurchaseOrderRepository;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseOrderRepository
    {
        Task<PurchaseOrderCreationResult> CreatePurchaseOrderFromPRDocNumbers(string prDocNumbers, int userId);
        Task<PurchaseOrder> FindByIdAsync(int id);
        Task<IEnumerable<PurchaseOrder>> GetActiveAllBySupplierAsync(int companyId, int supplierId);
        Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task GeneratePurchaseOrderAsync(PurchaseOrder purchaseOrder);
        Task SaveAsync(PurchaseOrder purchaseOrder);
        Task<int> AddAsync(PurchaseOrder purchaseOrder);
        Task CancelAsync(int purchaseOrderId, int modifiedUserId, string remarks = null);
        Task SubmitAsync(int purchaseOrderId, int modifiedUserId);
        Task CopyAsync(int purchaseOrderId, int modifiedUserId);
        Task UpdateStatusAsync(int purchaseOrderId, byte statusEnum, DateTime? expectedDate, int modifiedUserId);
        Task<int> ConvertToGRNAsync(int purchaseOrderId, int modifiedUserId);
        Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetAllByUserId(int companyId, int userId);
        Task ReverseAsync(int purchaseOrderId, int? modifiedUserId);
        Task SendForApprovalAsync(int purchaseOrderId, int companyId, int userId, byte typeEnum);
        Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int typeEnum);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
    }

}