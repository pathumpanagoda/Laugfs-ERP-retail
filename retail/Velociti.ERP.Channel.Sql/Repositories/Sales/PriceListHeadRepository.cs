using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Retail.ERP.Channel.Sql.Repositories.Sales
{
    public class PriceListHeadRepository : IPriceListHeadRepository
    {
        private readonly MarangoniERPContext _context;

        public PriceListHeadRepository(MarangoniERPContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PriceListHead>> GetActiveAllByTypeAsync(int companyId)
        {
            return await _context.PriceListHeads.Where(p => p.CompanyId == companyId).ToListAsync();
        }
    }
}
