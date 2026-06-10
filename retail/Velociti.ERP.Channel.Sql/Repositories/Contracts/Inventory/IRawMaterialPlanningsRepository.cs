using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IRawMaterialPlanningsRepository    
    {
        Task<RawMaterialPlanning> GetByIdAsync(int rawMaterialPlanningId);  
        Task<IEnumerable<Domain.Entities.Inventory.RawMaterialPlanning>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<RawMaterialPlanning>> GetAllRawMaterialPlanningsAsync(bool isMonth, DateTime date);
        Task<IEnumerable<Domain.Entities.Inventory.IRawMaterialPlanning>> GetAllUploadedroductsAsync(int userId);
        void UploadSaveAsync(List<Domain.Entities.Inventory.RawMaterialPlanning> rawMaterialPlanningList);
        Task SaveAsync(int companyId, bool isMonth, DateTime date, int modifiedUserId);
    }
}
