using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseOrderAdditionalChargeRepository : IPurchaseOrderAdditionalChargeRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseOrderAdditionalChargeRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<PurchaseOrderAdditionalCharge> GetByPuchaseOrderAsync(int purchaseOrderId)
        {
            return await _context.PurchaseOrderAdditionalCharges.Include(ac => ac.PurchaseOrderAdditionalChargeLines)
                                                                    .ThenInclude(acli => acli.ChargeGroup)
                                                                .AsNoTracking()
                                                                .FirstOrDefaultAsync(ac => ac.PurchaseOrderId == purchaseOrderId);
        }

        public async Task<PurchaseOrderAdditionalCharge> GetByIdAsync(int purchaseOrderAdditionalChargeId)
        {
            return await _context.PurchaseOrderAdditionalCharges.Include(ac => ac.PurchaseOrderAdditionalChargeLines)
                                                                .AsNoTracking()
                                                                .FirstAsync(ac => ac.PurchaseOrderAdditionalChargeId == purchaseOrderAdditionalChargeId);
        }

        public async Task SaveAsync(PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge)
        {
            if (purchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeId == default)
            {
                await _context.PurchaseOrderAdditionalCharges.AddAsync(purchaseOrderAdditionalCharge);
            }
            else
            {
                PurchaseOrderAdditionalCharge purchaseOrderAdditionalChargeInDb = await _context.PurchaseOrderAdditionalCharges.FindAsync(purchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeId);

                purchaseOrderAdditionalChargeInDb.TotalCharges = purchaseOrderAdditionalCharge.TotalCharges;
                purchaseOrderAdditionalChargeInDb.TotalAllocatedCharges = purchaseOrderAdditionalCharge.TotalAllocatedCharges;
                purchaseOrderAdditionalChargeInDb.TotalUnAllocatedCharges = purchaseOrderAdditionalCharge.TotalUnAllocatedCharges;
                purchaseOrderAdditionalChargeInDb.ModifiedUserId = purchaseOrderAdditionalCharge.ModifiedUserId;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge)
        {
            _context.PurchaseOrderAdditionalChargeLines.RemoveRange(purchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeLines);
            _context.PurchaseOrderAdditionalCharges.Remove(purchaseOrderAdditionalCharge);

            await _context.SaveChangesAsync();
        }
    }
}
