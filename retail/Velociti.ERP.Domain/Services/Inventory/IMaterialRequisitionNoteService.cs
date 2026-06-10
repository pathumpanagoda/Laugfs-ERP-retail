using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IMaterialRequisitionNoteService
    {
        Task<MaterialRequisitionNote> FindByIdAsync(int id);
        Task<IEnumerable<MaterialRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(MaterialRequisitionNote materialRequisitionNote);
        Task CancelAsync(int id, int modifiedUserId);
        Task SubmitAsync(int id, int modifiedUserId);
        Task CompleteAsync(int id, int modifiedUserId);
        Task<int> ConvertToPRNAsync(int id, int modifiedUserId);
        Task<int> ConvertToIDAsync(int id, int modifiedUserId);
        Task ReverseAsync(int id, int? modifiedUserId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListByStatusAsync(int companyId, byte statusEnum);
    }
}
