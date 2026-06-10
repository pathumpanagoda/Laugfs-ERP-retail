using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IGoodsDispatchNoteService
    {
        Task<int> ConvertAsync(int headerId, DocumentType documentType, int? modifiedUserId);
        Task<IEnumerable<GoodsDispatchNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<GoodsDispatchNote>> GetSubmittedAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<GoodsDispatchNote>> GetAllByVehicleId(int companyId, int userId, DateTime startDate, DateTime endDate, string vehNo, byte status);
        Task SubmitAsync(GoodsDispatchNote goodsDispatchNote);
        Task CancelAsync(GoodsDispatchNote goodsDispatchNote);
        Task<GoodsDispatchNote> GetByIdAsync(int goodsDispatchNoteId);
        Task<bool> IsGeneratedFromExchangeOrderAsync(string refDocNumber);  
        Task SaveAsync(GoodsDispatchNote goodsDispatchNote);
        Task<CalculatedValues> CalculateHeaderValuesAsync(int goodsDispatchNoteId);
        Task<int> ConvertToGRNAsync(int id, int modifiedUserId);
        Task ReverseAsync(GoodsDispatchNote goodsDispatchNote);
        Task<IEnumerable<GoodsDispatchNoteSummary>> GetSummaries(int companyId);
        Task<int> ConvertToPackingListAsync(int id, int modifiedUserId);
        Task<IEnumerable<GoodsDispatchNoteSummary>> GetByCustomer(int customerId);
        Task SendForApprovalAsync(int id, int companyId, int userId);
        Task<IEnumerable<GoodsDispatchNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(GoodsDispatchNote goodsDispatchNote);
        Task<int> ConvertToSalesReturnAsync(int id, int userId);
        Task<IEnumerable<GoodsDispatchNote>> GetForDownloadAllAsync(int companyId, DateTime startDate, DateTime endDate);
     
    }
}
