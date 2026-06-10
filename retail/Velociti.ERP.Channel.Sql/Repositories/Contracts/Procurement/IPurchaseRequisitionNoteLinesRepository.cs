using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseRequisitionNoteLinesRepository
    {
        Task<PurchaseRequisitionNoteLine> FindByIdAsync(int id);
        Task<IEnumerable<PurchaseRequisitionNoteLine>> GetAsync(int purchaseRequisitionNoteId);
        Task<IEnumerable<PurchaseRequisitionNoteLine>> GetSubmittedLinesAsync(int companyId);
        Task UpdateClosedDateAsync(List<int> prnlineIds, int userId);
    }
}
