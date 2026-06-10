using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IUnitOfMeasureService
    {
        Task<Response<IEnumerable<UnitOfMeasure>>> GetAllAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListByProductAsync(int productId);
        Task ToggleActivationAsync(int unitOfMeasureId, int modifiedUserId);
        Task SaveAsync(UnitOfMeasure unitOfMeasure);
        Task<UnitOfMeasure> FindByIdAsync(int unitOfMeasureId);


    }
}
