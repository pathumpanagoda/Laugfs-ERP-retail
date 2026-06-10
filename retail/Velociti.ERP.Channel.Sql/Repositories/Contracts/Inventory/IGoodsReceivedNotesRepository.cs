using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IGoodsReceivedNotesRepository
    {
        Task<IEnumerable<GoodsReceiveNote>> GetActivellAsync(int companyId);
        Task<GoodsReceiveNote> GetByDocNumberAsync(int companyId, string docNumber);
        Task<GoodsReceiveNote> FindByIdAsync(int id);
        Task<GoodsReceiveNote> GetByIdWithLinesAsync(int id);
        Task<IEnumerable<GoodsReceiveNote>> GetByIds(IEnumerable<int> ids);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsReceiveNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SendForApprovalAsync(int grnId, int companyId, int userId);
        Task SaveAsync(GoodsReceiveNote goodsReceiveNote);
        Task SaveNewAsync(GoodsReceiveNote goodsReceiveNote);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsReceiveNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsReceiveNote>> GetAllBySupplierAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int supplierId);
        Task CancelAsync(int id, int modifiedUserId);
        Task<int> SubmitAsync(GoodsReceiveNote goodsReceiveNote);
        Task<int> ConvertToShipmentQCAsync(int id, int modifiedUserId);
        Task<IEnumerable<GoodsReceiveNote>> GetActiveAllBySupplierAsync(int supplierId);
        Task ReverseAsync(int id, int modifiedUserId);
        Task CompleteAsync(GoodsReceiveNote goodsReceiveNote);
        Task UpdateGRNValuesByShipmentCostingAsync(int shipmentQualityControlId, int userId, bool isZeroCost);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
    }
}
