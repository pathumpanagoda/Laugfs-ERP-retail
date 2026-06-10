using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IMaterialRequisitionNotesRepository
    {
        Task<MaterialRequisitionNote> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Inventory.MaterialRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(MaterialRequisitionNote materialRequisitionNote);
        Task CancelAsync(int id, int modifiedUserId);
        Task SubmitAsync(int id, int modifiedUserId);
        Task CompleteAsync(int id, int modifiedUserId);
        Task<int> ConvertToPRNAsync(int id, int modifiedUserId);
        Task<MaterialRequisitionNote> GetByIdWithLinesAsync(int id);
        Task ConvertToIDAsync(MaterialRequisitionNote materialRequisitionNote);
        Task ReverseAsync(int id, int? modifiedUserId);
        Task<IEnumerable<MaterialRequisitionNote>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<MaterialRequisitionNote>> GetByStatusAsync(int companyId, byte statusEnum);
        Task<MaterialRequisitionNote> GetByDocNumberWithLinesAsync(string docNumber);
    }
}
