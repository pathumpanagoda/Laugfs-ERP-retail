using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseReturnLineRepository : IPurchaseReturnLineRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseReturnLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }
        public async Task AddRangeAsync(IEnumerable<PurchaseReturnLine> purchaseReturnLines)
        {
            await _context.AddRangeAsync(purchaseReturnLines);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<PurchaseReturnLine>> GetByHeaderIdAsync(int purchaseReturnId)
        {
            return await _context.PurchaseReturnLines.Where(prl => prl.PurchaseReturnId == purchaseReturnId)
                                                     .Include(prl => prl.PurchaseReturn)
                                                     .Include(prl => prl.DocUnitOfMeasure)
                                                     .Include(prl => prl.Product)
                                                     .Include(prl => prl.BaseUnitOfMeasure)
                                                     .Include(prl => prl.TaxGroup)
                                                     .Include(prl => prl.ReturnReason)
                                                     .Include(prl => prl.Warehouse)
                                                     .AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<PurchaseReturnLine>> GetPurchaseReturnLineDetailsAsync(int purchaseReturnId, int productId)    
        {
            return await _context.PurchaseReturnLines.Where(prl => prl.PurchaseReturnId == purchaseReturnId && prl.ProductId == productId)
                                                     .Include(prl => prl.PurchaseReturn)
                                                     .Include(prl => prl.DocUnitOfMeasure)
                                                     .Include(prl => prl.Product)
                                                     .Include(prl => prl.BaseUnitOfMeasure)
                                                     .Include(prl => prl.TaxGroup)
                                                     .Include(prl => prl.ReturnReason)
                                                     .AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<PurchaseReturnLine>> GetPurchaseReturnLinesAsync(int purchaseReturnId)
        {
            var result = from l in _context.PurchaseReturnLines
                         where l.PurchaseReturnId == purchaseReturnId
                         && l.ExpiryDate == null
                         group l by new { l.ProductId, l.PurchaseReturnId, l.BaseUnitOfMeasureId, l.DocUnitOfMeasureId, l.Price, l.WarehouseId } into grp
                         select new PurchaseReturnLine
                         {
                             PurchaseReturnId = grp.Key.PurchaseReturnId,
                             BaseUnitOfMeasureId = grp.Key.BaseUnitOfMeasureId,
                             DocUnitOfMeasureId = grp.Key.DocUnitOfMeasureId,
                             Price = grp.Key.Price ?? 0,
                             ProductId = grp.Key.ProductId,
                             Quantity = grp.Sum(x => x.Quantity ?? 0),
                             GrossValue = grp.Sum(x => x.GrossValue ?? 0),
                             NetValue = grp.Sum(x => x.NetValue ?? 0),
                             WarehouseId = grp.Key.WarehouseId
                         };

            return await result.ToListAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<int> purchaseReturnLineIds)
        {
            IEnumerable<PurchaseReturnLine> purchaseReturnLines = await _context.PurchaseReturnLines
                                                                                .Where(prl => purchaseReturnLineIds.Contains(prl.PurchaseReturnLineId))
                                                                                .ToListAsync();

            _context.PurchaseReturnLines.RemoveRange(purchaseReturnLines);

            await _context.SaveChangesAsync();
        }
    }
}
