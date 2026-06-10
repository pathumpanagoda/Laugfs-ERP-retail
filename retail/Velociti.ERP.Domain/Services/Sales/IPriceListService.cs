using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Sales;

namespace Retail.ERP.Domain.Services.Sales
{
    public interface IPriceListService
    {
        Task<IEnumerable<PriceList>> GetByPriceListIdAsync(int priceListId, int companyId);
        Task<PriceList> GetByProductIdAsync(int priceListId, int productId);
        Task<IEnumerable<PriceList>> GetByPriceListId(int PriceListId);
        Task SaveAsync(IEnumerable<PriceList> priceLists);
        Task UploadAsync(IEnumerable<PriceList> priceLists, int companyId);
    }
}
