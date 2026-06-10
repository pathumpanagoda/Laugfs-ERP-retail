using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IPurchaseRequisitionNoteLineService
    {
        Task<IEnumerable<PurchaseRequisitionNoteLine>> GetAsync(int purchaseRequisitionNoteId);
        Task<IEnumerable<PurchaseRequisitionNoteLine>> GetSubmittedLinesAsync(int companyId);
        Task UpdateClosedDateAsync(List<int> prnlineIds, int userId);
    }
}
