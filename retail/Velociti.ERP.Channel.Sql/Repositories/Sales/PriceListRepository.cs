using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Sales;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;



namespace Retail.ERP.Channel.Sql.Repositories.Sales
{

    public class PriceListRepository : IPriceListRepository
    {

        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IProductRepository _productRepository;
        private readonly MarangoniERPContext _context;

        public PriceListRepository(MarangoniERPContext context, IAuditLogRepository auditLogRepository, IProductRepository productRepository)
        {
            _auditLogRepository = auditLogRepository;
            _productRepository = productRepository;
            _context = context;
        }

        public async Task<IEnumerable<PriceList>> GetAllByPriceListIdAsync(int priceListId)
        {
            return await _context.PriceLists.Where(pl => pl.PriceListId == priceListId).AsNoTracking().ToListAsync();
        }

        public async Task SaveRangeAsync(IEnumerable<PriceList> priceLists)
        {
            
            foreach (var priceList in priceLists)
            {
                string price = "0.00";
                //Model.PriceList pList = await GetByProductIdAsync(priceList.PriceListId.Value, priceList.ProductId.Value);
                var result = (from pl in _context.PriceLists
                             where pl.PriceListId == priceList.PriceListId.Value
                             && pl.ProductId == priceList.ProductId.Value
                             select new PriceList
                             {
                                 Price = pl.Price
                             }).FirstOrDefault();
                if (result != null)
                {
                     price = result.Price.ToString();
                }

                if (priceList.Id == default)
                {
                    priceList.CreationDate = DateTime.Now;
                    priceList.CreatedUserId = priceList.ModifiedUserId;

                    _context.PriceLists.Add(priceList);
                }
                else
                {


                    _context.PriceLists.Attach(priceList);
                    var entry = _context.Entry(priceList);
                    entry.Property(p => p.ModifiedUserId).IsModified = true;
                    entry.Property(p => p.Price).IsModified = true;
                    entry.Property(p => p.Provision).IsModified = true;
                    entry.Property(p => p.ModifiedUserId).IsModified = true;

                    

                }

                Model.Product product = await _productRepository.FindByIdAsync(priceList.ProductId.Value);

                await _auditLogRepository.SaveAsync(priceList.ProductId.ToString()
                       , Domain.Entities.Administration.Module.DocumentType.PriceList
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , product.CompanyId.Value
                       , priceList.ModifiedUserId.Value
                       , price + ", " + priceList.Price.ToString() + ", " + priceList.PriceListId);



            }

            await _context.SaveChangesAsync();
        }

        public async Task<PriceList> GetByProductIdAsync(int priceListId, int productId)
        {
            var result = await _context.PriceLists
                .FirstOrDefaultAsync(pl => pl.PriceListId == priceListId && pl.ProductId == productId);

            if (result == null)
            {
                throw new Exception($"No PriceList found for PriceListId = {priceListId} and ProductId = {productId}");
            }

            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Common.SupportData>> GetByCustomerIdAsync(int customerId)
        {
            var result = from c in _context.Customers
                         join pl in _context.PriceLists on c.PriceListId equals pl.PriceListId into pl_join
                         from pl in pl_join.DefaultIfEmpty()
                         join s in _context.SupportDatas on pl.PriceListId equals s.SupportDataId into s_join
                         from s in s_join.DefaultIfEmpty()
                         where c.CustomerId == customerId
                            &&  s.ExpiryDate == null
                         orderby s.SupportDataId
                         select new Domain.Entities.Common.SupportData
                         {
                             SupportDataId = s.SupportDataId,
                             SupportDataCode = s.SupportDataCode,
                             SupportDataDescription = s.SupportDataDescription,
                             ExpiryDate = pl.ExpiryDate
                         };

            return await result.Distinct().ToListAsync();
        }

        public async Task<IEnumerable<PriceList>> GetByProductIdsAsync(int priceListId, IEnumerable<int> productIds)
        {
            return await _context.PriceLists.Where(pl => pl.PriceListId == priceListId && productIds.Contains(pl.ProductId ?? 0))
                                            .AsNoTracking()
                                            .ToListAsync();
        }

        public async Task<IEnumerable<PriceList>>GetByPriceListId(int PriceListId)
        {
            return await _context.PriceLists
                .Where(pl => pl.PriceListId == PriceListId)
                .AsNoTracking()
                .ToListAsync();
        }

        
    }
}
