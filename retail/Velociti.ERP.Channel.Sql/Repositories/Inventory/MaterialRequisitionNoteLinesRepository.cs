using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class MaterialRequisitionNoteLinesRepository : IMaterialRequisitionNoteLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public MaterialRequisitionNoteLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MaterialRequisitionNoteLine>> GetAsync(int mrnId)
        {
            var result = await _context.MaterialRequisitionNoteLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.DeliveryWarehouse)
                            .Where(p => p.MaterialRequisitionNoteId == mrnId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId)
        {
            var result = (from ol in _context.MaterialRequisitionNoteLines
                          join p in _context.Products on ol.ProductId equals p.ProductId
                          join so in _context.MaterialRequisitionNotes on ol.MaterialRequisitionNoteId equals so.MaterialRequisitionNoteId
                          join id in _context.InternalDispatches on new { A = so.MaterialRequisitionNoteId, B = (byte)Domain.Entities.Inventory.InternalDispatch.Status.New }
                            equals new { A = (int)id.MaterialRequisitionNoteId, B = (byte)id.StatusEnum } into str_join
                          from str in str_join.DefaultIfEmpty()
                          join w in _context.Warehouses on ol.DeliveryWarehouseId equals w.WarehouseId into w_join
                          from w in w_join.DefaultIfEmpty()
                          join wp in (
                             from wp in _context.WarehouseProducts
                             join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                             where w.CompanyId == companyId
                             group wp by new { wp.WarehouseId, wp.ProductId } into grp
                             select new
                             {
                                 grp.Key.WarehouseId,
                                 grp.Key.ProductId,
                                 TotalAllocatedQty = grp.Sum(p => p.AllocatedQuantity),
                                 TotalOnHandQty = grp.Sum(p => p.OnHandQuantity)
                             }
                          ) on new { A = ol.DeliveryWarehouseId, B = ol.ProductId } equals new { A = (int?)wp.WarehouseId, B = (int?)wp.ProductId } into wp_join
                          from wp in wp_join.DefaultIfEmpty()
                          join sa in (
                             from sa in _context.StockAllocations
                             where sa.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.MRN
                                 && sa.CompanyId == companyId
                             group sa by new { sa.TxnLineId } into grp
                             select new
                             {
                                 grp.Key.TxnLineId,
                                 AllocatedQty = grp.Sum(p => p.AllocatedQuantity)
                             }
                          ) on ol.MaterialRequisitionNoteLineId equals sa.TxnLineId into sa_join
                          from sa in sa_join.DefaultIfEmpty()
                          where so.CompanyId == companyId
                             && so.StatusEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Submitted
                          select new Domain.Entities.Inventory.StockAllocationLine
                          {
                              TxnLineId = ol.MaterialRequisitionNoteLineId,
                              DocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.MRN,
                              DocTypeName = "MRN",
                              DocNumber = so.DocNumber,
                              DocDate = so.DocDate,
                              WarehouseId = ol.DeliveryWarehouseId,
                              WarehouseName = w.WarehouseName,
                              ProductId = ol.ProductId,
                              ProductCode = p.ProductCode,
                              ProductName = p.ProductDescription,
                              Quantity = ol.Quantity,
                              AllocatedQuantity = sa.AllocatedQty,
                              OnHandQuantity = wp.TotalOnHandQty,
                              TotalAllocatedQuantity = wp.TotalAllocatedQty
                          }).ToListAsync();

            return await result;
        }
    }
}
