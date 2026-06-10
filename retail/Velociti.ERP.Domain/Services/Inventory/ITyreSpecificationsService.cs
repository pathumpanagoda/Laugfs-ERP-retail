using System;
using System.Collections.Generic;
using Retail.ERP.Domain.Entities.Inventory;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface ITyreSpecificationsService
    {
        Task<IEnumerable<TyreSpecification>> GetAllAsync(int companyId);
        Task<TyreSpecification> FindByIdAsync(int id);
        Task<TyreSpecification> FindByProductIdAsync(int productId);
        Task SaveAsync(TyreSpecification tyreSpecification);
        Task ToggleActivationAsync(int tyreSpecificationId, int modifiedUserId);

    }
}
