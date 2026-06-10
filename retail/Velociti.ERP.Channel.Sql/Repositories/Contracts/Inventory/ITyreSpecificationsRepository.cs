using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface ITyreSpecificationsRepository
    {
        Task<IEnumerable<Model.TyreSpecification>> GetAllAsync(int companyId);
        Task<Model.TyreSpecification> FindByIdAsync(int id);
        Task<Model.TyreSpecification> FindByProductIdAsync(int productId);
        Task SaveAsync(Model.TyreSpecification tyreSpecification);
        Task ToggleActivationAsync(int productId, int modifiedUserId);

    }
}
