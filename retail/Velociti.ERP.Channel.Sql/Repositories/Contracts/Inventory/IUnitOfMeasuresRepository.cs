using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IUnitOfMeasuresRepository
    {
        Task<IEnumerable<UnitOfMeasure>> GetAllAsync(int companyId);
        Task<IEnumerable<UnitOfMeasure>> GetAActivellAsync(int companyId);
        Task<IEnumerable<UnitOfMeasure>> GetAActivellByProductAsync(int productId);
        Task<UnitOfMeasure> FindByIdAsync(int id);
        Task ToggleActivationAsync(int unitOfMeasureId, int modifiedUserId);
        Task SaveAsync(UnitOfMeasure unitOfMeasure);
    }
}
