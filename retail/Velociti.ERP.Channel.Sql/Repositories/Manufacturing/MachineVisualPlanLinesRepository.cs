using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using System.Transactions;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MachineVisualPlanLinesRepository : IMachineVisualPlanLinesRepository  
    {
        private readonly MarangoniERPContext _context;

        public MachineVisualPlanLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.MachineVisualPlanLine>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from mvp in _context.MachineVisualPlanLines
                         join m in _context.Machines on mvp.MachineId equals m.MachineId
                         join p in _context.Products on mvp.ProductId equals p.ProductId into p_join
                         from p in p_join.DefaultIfEmpty()
                         join so in (
                            from sol in _context.SalesOrderLines
                            join so in _context.SalesOrders on sol.SalesOrderId equals so.SalesOrderId
                            where so.CompanyId == companyId
                            select new
                            {
                                sol.SalesOrderLineId,
                                so.DocNumber
                            }
                         ) on mvp.RefDocLineId equals so.SalesOrderLineId into so_join
                         from so in so_join.DefaultIfEmpty()
                         join po in _context.ProductionOrders on mvp.ProductionPlanLineId equals po.RefDocId
                         join bol in _context.BillOfOperationLines on new { A = mvp.BillOfOperationId, B = mvp.MachineId } equals new { A = (int?)bol.BillOfOperationId, B = bol.MachineId }
                         where mvp.ExpiryDate == null
                            && mvp.CompanyId == companyId
                            && mvp.StartDateTime >= startDate
                            && mvp.StartDateTime < endDate
                            && po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine
                         select new Domain.Entities.Manufacturing.MachineVisualPlanLine
                         {
                             Text = so.DocNumber + " ~ " + p.ProductDescription + " (" + po.DocNumber + ")",
                             MachineVisualPlanLineId = mvp.MachineVisualPlanLineId,
                             CompanyId = mvp.CompanyId,
                             RefDocLineId = mvp.RefDocLineId,
                             RefDocTypeEnum = mvp.RefDocTypeEnum,
                             ProductionPlanLineId = mvp.ProductionPlanLineId,
                             ProductId = mvp.ProductId,
                             StartDate = mvp.StartDateTime,
                             EndDate = mvp.EndDateTime,
                             MachineName = $"{m.MachineCode} - {m.MachineName}",
                             StartDateTime = mvp.StartDateTime,
                             EndDateTime = mvp.EndDateTime,
                             BillOfOperationId = mvp.BillOfOperationId,
                             MachineId = mvp.MachineId,
                             SecondaryMachineId = bol.SecondaryMachineId,
                             Remarks = mvp.Remarks,
                         };

            return await result.ToListAsync();
        }

        public async Task SaveAsync(MachineVisualPlanLine machineVisualPlanLine)
        {
            machineVisualPlanLine.CreationDate = DateTime.Now;

            _context.MachineVisualPlanLines.Add(machineVisualPlanLine);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int productionPlanLineId)  
        {
            var productionPlanLine = await _context.ProductionPlanLines.FirstOrDefaultAsync(p => p.ProductionPlanLineId == productionPlanLineId);
            {
                var machineVisualPlanLines = await _context.MachineVisualPlanLines.Where(p => p.ProductionPlanLineId == productionPlanLineId).ToListAsync();
                foreach (var line in machineVisualPlanLines)
                {
                    _context.MachineVisualPlanLines.Remove(line);
                }

                await _context.SaveChangesAsync();
            } 
        }

        public async Task<IEnumerable<SalesOrderLine>> GetHeadersAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            IEnumerable<int?> salesOrderLineIds = await _context.MachineVisualPlanLines.Where(l => l.CreationDate.HasValue
                                                                                                && l.CreationDate.Value.Date >= startDate
                                                                                                && l.CreationDate.Value.Date <= endDate
                                                                                                && l.CompanyId == companyId)
                                                                                     .AsNoTracking()
                                                                                     .Select(l => l.RefDocLineId)
                                                                                     .ToListAsync();

            return await _context.SalesOrderLines.Include(sol => sol.SalesOrder.Customer)
                                                 .Include(sol => sol.Product)
                                                 .Where(sol => salesOrderLineIds.Contains(sol.SalesOrderId))
                                                 .AsNoTracking()
                                                 .ToListAsync();
        }

        public async Task<IEnumerable<MachineVisualPlanLine>> GetByOrderLineIdAsync(int salesOrderLineId)
        {
            return await _context.MachineVisualPlanLines.Where(l => l.RefDocLineId == salesOrderLineId)
                                                     .Include(l => l.Machine)
                                                     .AsNoTracking()
                                                     .ToListAsync();
        }

        public async Task<MachineVisualPlanLine> GetByProductionPlanLineAsync(int productionPlanLineId)    
        {
            return await _context.MachineVisualPlanLines.OrderBy(p => p.StartDateTime).FirstAsync(l => l.ProductionPlanLineId == productionPlanLineId);
                                                     
        }

        public async Task ChangeToSecondaryMachineAsync(MachineVisualPlanLine productionPlanLine)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var visualPlanLine = await _context.MachineVisualPlanLines.Include(p => p.Machine)
                        .FirstAsync(p => p.MachineVisualPlanLineId == productionPlanLine.MachineVisualPlanLineId);

            var productionOrder = await _context.ProductionOrders.Include(p => p.ProductionOrderLines).SingleOrDefaultAsync(p => p.RefDocId == visualPlanLine.ProductionPlanLineId
                    && p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine);

            var poLine = productionOrder.ProductionOrderLines.First(p => p.MachineId == visualPlanLine.MachineId);
            if (poLine.BarcodeScannedStartDateTime.HasValue)
                throw new Exception("Cannot move tyre. Barcode already scanned.");

            var booLine = await _context.BillOfOperationLines.SingleOrDefaultAsync(p => p.BillOfOperationId == visualPlanLine.BillOfOperationId 
                    && p.MachineId == visualPlanLine.MachineId && p.SecondaryMachineId == productionPlanLine.MachineId);
            if (booLine == null)
                throw new Exception("Secondary machine does not match in bill of operation.");

            int duration = Decimal.ToInt32((booLine.SecondaryMachineStandardDuration ?? 0) + (booLine.SecondaryMachineHandlingTime ?? 0));

            poLine.MachineId = booLine.SecondaryMachineId;
            poLine.StartDateTime = productionPlanLine.StartDateTime;
            poLine.EndDateTime = poLine.StartDateTime.Value.AddMinutes(duration);
            poLine.ModifiedUserId = productionPlanLine.ModifiedUserId;

            var otherProductionOrderLines = productionOrder.ProductionOrderLines.Where(p => p.StartDateTime > visualPlanLine.StartDateTime
                                                            && p.MachineId != poLine.MachineId).OrderBy(p => p.StartDateTime).ToList();

            DateTime poLineEndDate = poLine.EndDateTime.Value;
            foreach (var productionOrderLine in otherProductionOrderLines)
            {
                var taskDuration = (productionOrderLine.EndDateTime - productionOrderLine.StartDateTime).Value.TotalMinutes;
                productionOrderLine.StartDateTime = poLineEndDate;
                productionOrderLine.EndDateTime = productionOrderLine.StartDateTime.Value.AddMinutes(taskDuration);
                productionOrderLine.ModifiedUserId = productionPlanLine.ModifiedUserId;

                poLineEndDate = productionOrderLine.EndDateTime.Value;
            }

            var overlappingLines = await _context.MachineVisualPlanLines.Where(p => p.MachineId == booLine.SecondaryMachineId && p.StartDateTime <= productionPlanLine.StartDateTime
                    && p.EndDateTime >= productionPlanLine.StartDateTime).FirstOrDefaultAsync();
            if (overlappingLines != default)
                throw new Exception("The move will overlap with another record.");

            visualPlanLine.MachineId = booLine.SecondaryMachineId;
            visualPlanLine.StartDateTime = productionPlanLine.StartDateTime;
            visualPlanLine.EndDateTime = visualPlanLine.StartDateTime.Value.AddMinutes(duration);
            visualPlanLine.ModifiedUserId = productionPlanLine.ModifiedUserId;

            var otherVisualPlanLines = await _context.MachineVisualPlanLines.Where(p => p.ProductionPlanLineId == visualPlanLine.ProductionPlanLineId
                                                && p.StartDateTime > visualPlanLine.StartDateTime
                                                && p.MachineId != visualPlanLine.MachineId).OrderBy(p => p.StartDateTime).ToListAsync();

            DateTime endDate = visualPlanLine.EndDateTime.Value;
            foreach (var otherVisualPlanLine in otherVisualPlanLines)
            {
                var taskDuration = (otherVisualPlanLine.EndDateTime - otherVisualPlanLine.StartDateTime).Value.TotalMinutes;
                otherVisualPlanLine.StartDateTime = endDate;
                otherVisualPlanLine.EndDateTime = otherVisualPlanLine.StartDateTime.Value.AddMinutes(taskDuration);
                otherVisualPlanLine.ModifiedUserId = productionPlanLine.ModifiedUserId;

                endDate = otherVisualPlanLine.EndDateTime.Value;
            }

            await _context.SaveChangesAsync();
            transactionScope.Complete();
        }

        public async Task ProcessMachineAvailabilityAsync(DateTime date, int userId)
        {
            var visualPlanLines = await _context.MachineVisualPlanLines.Include(p => p.Machine).Where(p => p.StartDateTime >= date
                                        || (p.StartDateTime < date && p.EndDateTime > date)).ToListAsync();

            foreach (var visualPlanLine in visualPlanLines)
            {
                if(visualPlanLine.Machine.TypeEnum == (byte)Domain.Entities.Manufacturing.Machine.Type.Normal
                    && visualPlanLine.Machine.ExpiryDate != null)
                {

                    var booLine = await _context.BillOfOperationLines.SingleOrDefaultAsync(p => p.BillOfOperationId == visualPlanLine.BillOfOperationId && p.MachineId == visualPlanLine.MachineId);
                    if (booLine == null)
                        throw new Exception("Bill of operation line not found");

                    if(booLine.SecondaryMachineId.HasValue)
                    {
                        int duration = Decimal.ToInt32((booLine.SecondaryMachineStandardDuration ?? 0) + (booLine.SecondaryMachineHandlingTime ?? 0));

                        var productionOrder = await _context.ProductionOrders.Include(p => p.ProductionOrderLines).SingleOrDefaultAsync(p => p.RefDocId == visualPlanLine.ProductionPlanLineId
                                && p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine);
                        if (productionOrder != null)
                        {
                            var poLine = productionOrder.ProductionOrderLines.First(p => p.MachineId == visualPlanLine.MachineId);
                            poLine.MachineId = booLine.SecondaryMachineId;
                            poLine.EndDateTime = poLine.StartDateTime.Value.AddMinutes(duration);
                            poLine.ModifiedUserId = userId;

                            var otherProductionOrderLines = productionOrder.ProductionOrderLines.Where(p => p.StartDateTime > visualPlanLine.StartDateTime
                                                            && p.MachineId != poLine.MachineId).OrderBy(p => p.StartDateTime).ToList();


                            DateTime poLineEndDate = poLine.EndDateTime.Value;
                            foreach (var productionOrderLine in otherProductionOrderLines)
                            {
                                var taskDuration = (productionOrderLine.EndDateTime - productionOrderLine.StartDateTime).Value.TotalMinutes;
                                productionOrderLine.StartDateTime = poLineEndDate;
                                productionOrderLine.EndDateTime = productionOrderLine.StartDateTime.Value.AddMinutes(taskDuration);
                                productionOrderLine.ModifiedUserId = userId;

                                poLineEndDate = productionOrderLine.EndDateTime.Value;
                            }
                        }

                        visualPlanLine.MachineId = booLine.SecondaryMachineId;
                        visualPlanLine.EndDateTime = visualPlanLine.StartDateTime.Value.AddMinutes(duration);
                        visualPlanLine.ModifiedUserId = userId;

                        var otherVisualPlanLines = await _context.MachineVisualPlanLines.Where(p => p.ProductionPlanLineId == visualPlanLine.ProductionPlanLineId 
                                                            && p.StartDateTime > visualPlanLine.StartDateTime
                                                            && p.MachineId != visualPlanLine.MachineId).OrderBy(p => p.StartDateTime).ToListAsync();

                        DateTime endDate = visualPlanLine.EndDateTime.Value;
                        foreach (var otherVisualPlanLine in otherVisualPlanLines)
                        {
                            var taskDuration = (otherVisualPlanLine.EndDateTime - otherVisualPlanLine.StartDateTime).Value.TotalMinutes;
                            otherVisualPlanLine.StartDateTime = endDate;
                            otherVisualPlanLine.EndDateTime = otherVisualPlanLine.StartDateTime.Value.AddMinutes(taskDuration);
                            otherVisualPlanLine.ModifiedUserId = userId;

                            endDate = otherVisualPlanLine.EndDateTime.Value;
                        }

                        
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
