using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseRequisitionNotesRepository
    {
        Task<PurchaseRequisitionNote> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Procurement.PurchaseRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(PurchaseRequisitionNote purchaseRequisitionNote);
        Task CancelAsync(int purchaseRequisitionNoteId, int modifiedUserId, string remarks = null);
        Task SubmitAsync(int purchaseRequisitionNoteId, int modifiedUserId);
        Task ReverseAsync(int purchaseRequisitionNoteId, int? modifiedUserId);
    }
}
