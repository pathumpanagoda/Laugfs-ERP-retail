using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using System.Transactions;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseOrderLineDetailsRepository : IPurchaseOrderLineDetailsRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseOrderLineDetailsRepository(MarangoniERPContext context)  
        {
            _context = context;
        }  

        public async Task<IEnumerable<PurchaseOrderLineDetail>> GetAsync(int purchaseOrderLineId)    
        {
            var result = await _context.PurchaseOrderLineDetails
                            .Include(p => p.FixedAsset)
                            .Where(p => p.PurchaseOrderLineId == purchaseOrderLineId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<PurchaseOrderLineDetail>> GetSubmittedLineDetailsAsync(int companyId)
        {
            var result = await _context.PurchaseOrderLineDetails
                            .Include(p => p.FixedAsset)
                            .Include(p => p.PurchaseOrderLine.PurchaseOrder)
                            .Where(p => p.PurchaseOrderLine.PurchaseOrder.SubmittedDate != null && p.PurchaseOrderLine.PurchaseOrder.CompanyId == companyId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<PurchaseOrderLineDetail>> GetSelectedLineDetailsAsync(List<int> purchaseOrderLineIds)  
        {
            var result = await _context.PurchaseOrderLineDetails
                            .Include(p => p.FixedAsset)
                            .Include(p => p.PurchaseOrderLine)
                            .Where(p => purchaseOrderLineIds.Contains(p.PurchaseOrderLineId.Value)).ToListAsync();

            return result;
        }

        public async Task SaveAsync(PurchaseOrderLineDetail purchaseOrderLineDetail)
        {
            try
            {
                purchaseOrderLineDetail.CreatedUserId = purchaseOrderLineDetail.ModifiedUserId;
                purchaseOrderLineDetail.CreationDate = DateTime.Now;

                _context.PurchaseOrderLineDetails.Add(purchaseOrderLineDetail);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.PurchaseOrderLineDetails.SingleAsync(p => p.PurchaseOrderLineDetailId == id);
            _context.PurchaseOrderLineDetails.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}
