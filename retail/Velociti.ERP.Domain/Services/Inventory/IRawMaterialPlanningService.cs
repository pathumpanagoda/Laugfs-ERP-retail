using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IRawMaterialPlanningService  
    {
        Task<IEnumerable<RawMaterialPlanning>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<IRawMaterialPlanning>> GetAllUploadedProductsAsync(int userId);
        void UploadSaveAsync(List<RawMaterialPlanning> rawMaterialPlanningsList);
        Task SaveAsync(int companyId, bool isMonth, DateTime date, int modifiedUserId);
        Task<IEnumerable<RawMaterialPlanning>> GetActiveProductsAsync(int companyId);
    }
}
