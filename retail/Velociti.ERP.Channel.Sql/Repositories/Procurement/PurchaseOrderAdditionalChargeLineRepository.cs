using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseOrderAdditionalChargeLineRepository : IPurchaseOrderAdditionalChargeLineRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseOrderAdditionalChargeLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(IEnumerable<PurchaseOrderAdditionalChargeLine> purchaseOrderAdditionalChargeLines)
        {
            await _context.AddRangeAsync(purchaseOrderAdditionalChargeLines);

            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<PurchaseOrderAdditionalChargeLine> purchaseOrderAdditionalChargeLines)
        {
            _context.RemoveRange(purchaseOrderAdditionalChargeLines);

            await _context.SaveChangesAsync();
        }
    }
}
