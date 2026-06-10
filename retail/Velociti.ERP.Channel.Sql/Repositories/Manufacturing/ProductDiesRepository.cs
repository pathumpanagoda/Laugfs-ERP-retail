using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class ProductDiesRepository : IProductDiesRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IAuditLogRepository _auditLogRepository;

        public ProductDiesRepository(MarangoniERPContext context, IAuditLogRepository auditLogRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<ProductDy>> GetAllAsync(int companyId)
        {
            var result = await _context.ProductDies.Include(p => p.Product).Include(p => p.Die).Where(p => p.CompanyId == companyId).ToListAsync();

            return result;
        }

        public async Task SaveAsync(int dieId, List<string> productIds, int companyId, int userId)
        {
           foreach(var productId in productIds)
            {
                var productDie = new ProductDy
                {
                    CompanyId =companyId,
                    DieId = dieId,
                    ProductId = Convert.ToInt32(productId),
                    CreatedUserId = userId,
                    CreationDate = DateTime.Now
                };

                _context.ProductDies.Add(productDie);
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.ProductDies.FindAsync(id);

            _context.ProductDies.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}
