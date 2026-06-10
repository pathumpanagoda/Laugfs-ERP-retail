using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IProductUnitOfMeasureService
    {
        Task<IEnumerable<ProductUnitOfMeasure>> GetAllByProduct(int productId);
        Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId, int baseUOMId);
        Task ToggleActivationAsync(int productId,int unitOfMeasureId, int modifiedUserId);
        Task SaveAsync(ProductUnitOfMeasure unitOfMeasure);
        Task<IEnumerable<ShortList>> GetShortListAsync(int productId);
        Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId);
    }
}
