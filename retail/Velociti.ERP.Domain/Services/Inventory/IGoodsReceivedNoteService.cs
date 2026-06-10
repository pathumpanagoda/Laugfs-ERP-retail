using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IGoodsReceivedNoteService
    {
        Task<GoodsReceiveNote> FindByIdAsync(int id);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<GoodsReceiveNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<GoodsReceiveNote>> GetAllBySupplierAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int supplierId);

        Task<IEnumerable<GoodsReceiveNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(GoodsReceiveNote goodsReceiveNote);
        Task CancelAsync(int id, int modifiedUserId);
        Task<int> SubmitAsync(int id, int modifiedUserId);
        Task<int> ConvertToShipmentQCAsync(int id, int modifiedUserId);
        Task SendForApprovalAsync(int grnId, int companyId, int userId);
        Task<IEnumerable<ShortList>> GetShortListBySupplierAsync(int supplierId, byte[] statusEnums);
        Task<IEnumerable<ShortList>> GetSubmittedShortListBySupplierAsync(int supplierId);
        Task<int> ConvertSubContractOrderAsync(int subContractOrderId, int? modifiedUserId, DocumentType documentType);
        Task ReverseAsync(int id, int modifiedUserId);
        Task UpdateWorkFlowStatusAsync(GoodsReceiveNote goodsReceiveNote);
    }
}
