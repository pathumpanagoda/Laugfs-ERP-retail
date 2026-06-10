using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class InternalDispatchLineRepository : IInternalDispatchLineRepository
    {
        private readonly MarangoniERPContext _context;

        public InternalDispatchLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalDispatchLine>> GetByHeaderIdAsync(int internalDispatchId)
        {
            return await _context.InternalDispatchLines.Where(idl => idl.InternalDispatchId == internalDispatchId)
                                                       .AsNoTracking()
                                                       .Include(idl => idl.Product)
                                                       .Include(idl => idl.DeliveryWarehouse)
                                                       .Include(idl => idl.DestinationWarehouse)
                                                       .Include(idl => idl.BaseUnitOfMeasure)
                                                       .Include(idl => idl.DocUnitOfMeasure)
                                                       .Include(idl => idl.InternalDispatchLineDetails)
                                                       .ToListAsync();
        }

        public async Task<IEnumerable<InternalDispatchLine>> GetAllLinesRelatedToMRNByHeaderIdAsync(int internalDispatchId)
        {
            InternalDispatch internalDispatch = await _context.InternalDispatches.AsNoTracking().FirstAsync(id => id.InternalDispatchId == internalDispatchId);

            var query = (from id in _context.InternalDispatches
                         join idl in _context.InternalDispatchLines on id.InternalDispatchId equals idl.InternalDispatchId
                         where id.MaterialRequisitionNoteId == internalDispatch.MaterialRequisitionNoteId && id.SubmittedDate != null
                            && id.InternalDispatchId != internalDispatchId
                         select idl)
                        .AsNoTracking();

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<InternalDispatchLine>> GetAllLinesRelatedToMRNByMRNIdAsync(int mrnId)
        {
            var query = (from id in _context.InternalDispatches
                         join idl in _context.InternalDispatchLines on id.InternalDispatchId equals idl.InternalDispatchId
                         where id.MaterialRequisitionNoteId == mrnId && id.SubmittedDate != null
                         select idl)
                        .AsNoTracking();

            return await query.ToListAsync();
        }

        public async Task SaveAsync(InternalDispatchLine internalDispatchLine)
        {
            _context.InternalDispatchLines.Attach(internalDispatchLine);

            var entry = _context.Entry(internalDispatchLine);

            entry.Property(p => p.DocUnitOfMeasureId).IsModified = true;
            entry.Property(p => p.Quantity).IsModified = true;
            entry.Property(p => p.ModifiedUserId).IsModified = true;
            entry.Property(p => p.DeliveryWarehouseId).IsModified = true;
            entry.Property(p => p.DestinationWarehouseId).IsModified = true;
            entry.Property(p => p.Remarks).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(InternalDispatchLine internalDispatchLine)
        {
            InternalDispatchLine internalDispatchLineInDb = await _context.InternalDispatchLines
                                                                          .Include(l => l.InternalDispatchLineDetails)
                                                                          .FirstAsync(l => l.InternalDispatchLineId == internalDispatchLine.InternalDispatchLineId);
            
            _context.RemoveRange(internalDispatchLineInDb.InternalDispatchLineDetails);
            _context.Remove(internalDispatchLineInDb);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<InternalDispatchLine>> GetLinesByHeaderIdToSubmitAsync(int internalDispatchId)
        {
            return await _context.InternalDispatchLines.AsNoTracking().Where(idl => idl.InternalDispatchId == internalDispatchId)
                                                                      .Include(idl => idl.InternalDispatchLineDetails)
                                                                      .Include(idl => idl.Product)
                                                                      .ToListAsync();
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.InternalDispatchLineSummary>> GetByLineIdAsync(int internalDispatchId)
        {
            var internalDispatch = await _context.InternalDispatches.FindAsync(internalDispatchId);

            var results = from i in _context.InternalDispatchLines
                          join d in _context.InternalDispatchLineDetails on i.InternalDispatchLineId equals d.InternalDispatchLineId
                          join p in _context.Products on d.ProductId equals p.ProductId
                          join w in _context.Warehouses on i.DeliveryWarehouseId equals w.WarehouseId  into w_join
                          from w in w_join.DefaultIfEmpty()
                          join b in _context.UnitOfMeasures on i.BaseUnitOfMeasureId equals b.UnitOfMeasureId into b_join
                          from b in b_join.DefaultIfEmpty()
                          join doc in _context.UnitOfMeasures on i.DocUnitOfMeasureId equals doc.UnitOfMeasureId into d_join
                          from doc in d_join.DefaultIfEmpty()
                          join wp in (
                            from wp in _context.WarehouseProducts
                            join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                            where w.CompanyId == internalDispatch.CompanyId
                            group wp by new { wp.WarehouseId, wp.ProductId, wp.SerialNumber, wp.BatchNumber } into grp
                            select new
                            {
                                grp.Key.WarehouseId,
                                grp.Key.ProductId,
                                grp.Key.SerialNumber,
                                grp.Key.BatchNumber,
                                TotalOnHandQty = grp.Sum(p => p.OnHandQuantity)
                            }
                         ) on new { A = i.DeliveryWarehouseId, B = d.ProductId, C = d.SerialNumber, D = d.BatchNumber } 
                            equals new { A = (int?)wp.WarehouseId, B = (int?)wp.ProductId, C = wp.SerialNumber, D = wp.BatchNumber } into wp_join
                          from wp in wp_join.DefaultIfEmpty()
                              //join wp in _context.WarehouseProducts on new { A=(int)d.ProductId, B=d.SerialNumber,C=d.BatchNumber} equals new {A=wp.ProductId,B=wp.SerialNumber,C=wp.BatchNumber}
                          where i.InternalDispatchId == internalDispatchId
                          select new Domain.Entities.Inventory.InternalDispatchLineSummary
                          {
                              ProductId = d.ProductId,
                              ProductNature = p.NatureEnum,
                              ProductName = p.ProductDescription,
                              WarehouseName = w.WarehouseName,
                              WarehouseId = i.DeliveryWarehouseId,
                              FromWarehouseId = i.DestinationWarehouseId,
                              OnHandQuantity = wp.TotalOnHandQty,
                              BaseUnitOfMeasureId = i.BaseUnitOfMeasureId,
                              BaseUnitOfMeasureName = b.UnitOfMeasure1,
                              DocUnitOfMeasureName = doc.UnitOfMeasure1,
                              DocUnitOfMeasureId = i.DocUnitOfMeasureId,
                              SerialNumber = d.SerialNumber,
                              BatchNumber = d.BatchNumber,
                              Remarks = i.Remarks,
                              Quantity = d.Quantity,
                              ReturnQuantity = d.Quantity,
                              UnitCost = d.UnitCost
                          };

            return await results.ToListAsync() ;
        }
    }
}
