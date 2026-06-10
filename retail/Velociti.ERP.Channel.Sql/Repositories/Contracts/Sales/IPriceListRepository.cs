using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Sales
{
    public interface IPriceListRepository
    {
        Task SaveRangeAsync(IEnumerable<PriceList> priceLists);
        Task<IEnumerable<PriceList>> GetAllByPriceListIdAsync(int priceListId);
        Task<PriceList> GetByProductIdAsync(int priceListId, int productId);
        Task<IEnumerable<PriceList>> GetByPriceListId(int PriceListId);
        Task<IEnumerable<Domain.Entities.Common.SupportData>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<PriceList>> GetByProductIdsAsync(int priceListId, IEnumerable<int> productIds);
    }
}
