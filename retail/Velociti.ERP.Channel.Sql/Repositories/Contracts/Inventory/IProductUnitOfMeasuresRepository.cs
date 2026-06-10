using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IProductUnitOfMeasuresRepository
    {
        Task<IEnumerable<ProductUnitOfMeasure>> GetAllByProductAsync(int productId);
        Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId, int baseUOMId);
        Task<ProductUnitOfMeasure> GetAsync(int productId, int uomId);
        ProductUnitOfMeasure Get(int productId, int uomId);
        Task<IEnumerable<ProductUnitOfMeasure>> GetActiveAllByProductAsync(int productId);
        Task<ProductUnitOfMeasure> FindByIdAsync(int id);
        Task ToggleActivationAsync(int productId,int unitOfMeasureId, int modifiedUserId);
        Task SaveAsync(ProductUnitOfMeasure unitOfMeasure);
        Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId);
    }
}
