using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IPurchaseRequisitionNoteService
    {
        Task<PurchaseRequisitionNote> FindByIdAsync(int id);
        Task<IEnumerable<PurchaseRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<PurchaseRequisitionNoteLine> AddPurchaseRequisitionNoteLineAsync(PurchaseRequisitionNoteLine purchaseRequisitionNoteLine);
        Task SaveAsync(PurchaseRequisitionNote purchaseRequisitionNote);
        Task CancelAsync(int purchaseRequisitionNoteId, int modifiedUserId, string remarks = null);
        Task SubmitAsync(int purchaseRequisitionNoteId, int modifiedUserId);
        Task ReverseAsync(int purchaseRequisitionNoteId, int? modifiedUserId);
    }
}
