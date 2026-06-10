using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class BillOfOperationLinesRepository : IBillOfOperationLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public BillOfOperationLinesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.BillOfOperationLine>> GetAsync(int billOfOperationId)    
        {
            var result = from bol in _context.BillOfOperationLines
                         join m in _context.Machines on bol.MachineId equals m.MachineId
                         join sm in _context.Machines on bol.SecondaryMachineId equals sm.MachineId into sm_join
                         from sm in sm_join.DefaultIfEmpty()
                         where bol.BillOfOperationId == billOfOperationId
                         select new Domain.Entities.Manufacturing.BillOfOperationLine
                         {
                             GeneratedId = bol.BillOfOperationLineId.ToString(),
                             BillOfOperationLineId = bol.BillOfOperationLineId,
                             BillOfOperationId = bol.BillOfOperationId,
                             SequenceNo = bol.SequenceNo,
                             MachineId = bol.MachineId,
                             MachineCode = m.MachineCode,
                             MachineName = m.MachineName,
                             StandardDuration = bol.StandardDuration,
                             StandardRate = m.StandardRate,
                             LabourRate = m.LabourRate,
                             HandlingTime = bol.HandlingTime,
                             SecondaryMachineId = bol.SecondaryMachineId,
                             SecondaryMachineCode = sm.MachineCode,
                             SecondaryMachineName = sm.MachineName,
                             SecondaryStandardDuration = bol.SecondaryMachineStandardDuration,
                             SecondaryStandardRate = sm.StandardRate,
                             SecondaryLabourRate = sm.LabourRate,
                             SecondaryHandlingTime = bol.SecondaryMachineHandlingTime,
                             CreatedUserId = bol.CreatedUserId,
                             CreationDate = bol.CreationDate,
                             ModifiedUserId = bol.ModifiedUserId
                         };

            return await result.ToListAsync();
        }

        public async Task<BillOfOperationLine> GetByProductAndMachineAsync(int productId, int machineId)
        {
            var result = await _context.BillOfOperationLines
                            .Include(p => p.Machine)
                            .Include(p => p.BillOfOperation)
                            .FirstOrDefaultAsync(p => p.BillOfOperation.ProductId == productId && p.MachineId == machineId && p.BillOfOperation.ExpiryDate == null);

            return result;
        }

        public async Task<BillOfOperationLine> GetActiveByProductAsync(int productId)
        {
            var result = await _context.BillOfOperationLines
                            .Include(p => p.Machine)
                            .Include(p => p.BillOfOperation)
                            .FirstOrDefaultAsync(p => p.BillOfOperation.ProductId == productId 
                                && p.Machine.TypeEnum == (byte)Domain.Entities.Manufacturing.Machine.Type.Press 
                                && p.BillOfOperation.ExpiryDate == null);

            return result;
        }

        public async Task<BillOfOperationLine> GetBySequenceNoAsync(int billOfOperationId, int sequenceNo)
        {
            var result = await _context.BillOfOperationLines
                            .Include(p => p.Machine)
                            .Include(p => p.BillOfOperation)
                            .FirstOrDefaultAsync(p => p.BillOfOperationId == billOfOperationId && p.SequenceNo == sequenceNo && p.ExpiryDate == null);

            return result;
        }

        public async Task<int> GetMinSequenceNoAsync(int billOfOperationId)  
        {
            var result = await _context.BillOfOperationLines
                            .OrderBy(p => p.SequenceNo)
                            .FirstAsync(p => p.BillOfOperationId == billOfOperationId && p.ExpiryDate == null);

            return result.SequenceNo ?? 0;
        }
        public async Task<int> GetMaxSequenceNoAsync(int billOfOperationId)  
        {
            var result = await _context.BillOfOperationLines
                            .OrderByDescending(p => p.SequenceNo)
                            .FirstAsync(p => p.BillOfOperationId == billOfOperationId && p.ExpiryDate == null);

            return result.SequenceNo ?? 0;
        }

        public async Task DeleteSecondaryMachineAsync(int id)
        {
            var record = await _context.BillOfOperationLines.FindAsync(id);
            record.SecondaryMachineHandlingTime = null;
            record.SecondaryMachineId = null;
            record.SecondaryMachineStandardDuration = null;

            await _context.SaveChangesAsync();
        }
    }
}
