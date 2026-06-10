using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.HR
{
    public class BillOfOperationLineOverheadsRepository : IBillOfOperationLineOverheadsRepository
    {
        private readonly MarangoniERPContext _context;

        public BillOfOperationLineOverheadsRepository(MarangoniERPContext context)      
        {
            _context = context;
        }

        public async Task<IEnumerable<BillOfOperationLineOverhead>> GetByBillOfOperationLineIdAsync(int billOfOperationLineId)    
        {
            return await _context.BillOfOperationLineOverheads.Include(c => c.SupportData)
                                                                   .Where(smc => smc.BillOfOperationLineId == billOfOperationLineId)
                                                                   .AsNoTracking()
                                                                   .ToListAsync();
        }

        public async Task SaveAsync(BillOfOperationLineOverhead billOfOperationLineOverhead)      
        {
            billOfOperationLineOverhead.CreationDate = DateTime.Now;

            await _context.BillOfOperationLineOverheads.AddAsync(billOfOperationLineOverhead);

            await _context.SaveChangesAsync();
        }

        public async Task<BillOfOperationLineOverhead> FindAsync(int billOfOperationLineId, int overheadId)  
        {
            return await _context.BillOfOperationLineOverheads.AsNoTracking().FirstOrDefaultAsync(smc => smc.BillOfOperationLineId == billOfOperationLineId
                                                                                                       && smc.SupportDataId == overheadId);
        }

        public async Task ToggleActivationAsync(int billOfOperationLineId, int overheadId, int modifiedUserId)    
        {
            BillOfOperationLineOverhead billOfOperationLineOverhead = await _context.BillOfOperationLineOverheads.FirstAsync(smc => smc.BillOfOperationLineId == billOfOperationLineId && smc.SupportDataId == overheadId);

            billOfOperationLineOverhead.ExpiryDate = billOfOperationLineOverhead.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            billOfOperationLineOverhead.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
