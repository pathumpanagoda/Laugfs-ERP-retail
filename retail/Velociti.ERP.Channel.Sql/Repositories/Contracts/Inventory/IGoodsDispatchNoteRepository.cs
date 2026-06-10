using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IGoodsDispatchNoteRepository
    {
        Task SaveAsync(GoodsDispatchNote goodsDispatchNote);
        Task<IEnumerable<GoodsDispatchNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<GoodsDispatchNote>> GetAllByVehicleId(int companyId, int userId, DateTime startDate, DateTime endDate, string vehNo, byte status);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetSubmittedAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task SubmitAsync(GoodsDispatchNote goodsDispatchNote);
        //Task SubmitAsync(int goodsDispatchNoteId, string aodNumber, string gatePassNumber, int? modifiedUserId);
        Task CancelAsync(int goodsDispatchNoteId, int? modifiedUserId);
        Task<GoodsDispatchNote> GetByIdAsync(int goodsDispatchNoteId);
        Task<IEnumerable<GoodsDispatchNote>> GetAllBySIAsync(int salesInvoiceId);
        Task<GoodsDispatchNote> GetByIdWithLinesAsync(int goodsDispatchNoteId);
        Task<bool> IsGeneratedFromExchangeOrderAsync(string docNumber);    
        Task<GoodsDispatchNote> SaveCalculatedValuesAsync(int goodsDispatchNoteId);
        Task<GoodsDispatchNote> GetByIdToConvertAsync(int goodsDispatchNoteId);
        Task ConvertToSalesInvoice(GoodsDispatchNote goodsDispatchNote);
        Task<int> ConvertToGRNAsync(int id, int modifiedUserId);
        Task ReverseAsync(int goodsDispatchNoteId, int? modifiedUserId);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteSummary>> GetSummaries(int companyId);
        Task<GoodsDispatchNote> GetByDocNumber(int companyId, string docNumber);
        Task<IEnumerable<GoodsDispatchNoteLine>> GetLinesByDocNumber(int companyId, string docNumber);
        Task<GoodsDispatchNote> GetGoodsDispatchNoteByDocNumber(int companyId, string docNumber);
        Task<int> ConvertToPackingListAsync(int id, int modifiedUserId);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteSummary>> GetByCustomer(int customerId);
        Task SendForApprovalAsync(int id, int companyId, int userId);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
        Task<int> ConvertToSalesReturnAsync(int id, int userId);
        Task<IEnumerable<GoodsDispatchNote>> GetByLoadingPlanIdAsync(int loadingPlanId);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetByDocNumbersAsync(List<string> docNumbersList);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetForDownloadAllAsync(int companyId, DateTime startDate, DateTime endDate);
    }
}
