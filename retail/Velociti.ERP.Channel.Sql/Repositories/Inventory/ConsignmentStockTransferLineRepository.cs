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
    public class ConsignmentStockTransferLineRepository : IConsignmentStockTransferLineRepository
    {
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly MarangoniERPContext _context;
        public ConsignmentStockTransferLineRepository(IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository, MarangoniERPContext context)
        {
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            this._context = context;
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine>> LoadProducts(int consignmentStockTransferId)
        {
            var results = from st in _context.ConsignmentStockTransfers
                          join sl in _context.ConsignmentStockTransferLines on st.ConsignmentStockTransferId equals sl.ConsignmentStockTransferId
                          join d in _context.ConsignmentStockTransferDetails on sl.ConsignmentStockTransferLineId equals d.ConsignmentStockTransferLineId
                          join f in _context.WarehouseProducts on new { A = (int)st.FromWarehouseId, B = (int)sl.ProductId, C = d.BatchNumber, D = d.SerialNumber, E = d.UnitCost } equals new { A = f.WarehouseId, B = f.ProductId, C = f.BatchNumber, D = f.SerialNumber, E = f.UnitCost } into f_join
                          from f in f_join.DefaultIfEmpty()
                          join t in _context.WarehouseProducts on new { A = (int)st.ToWarehouseId, B = (int)sl.ProductId, C = d.BatchNumber, D = d.SerialNumber, E = d.UnitCost } equals new { A = (int)t.WarehouseId, B = (int)t.ProductId, C = t.BatchNumber, D = t.SerialNumber, E = t.UnitCost } into t_join
                          from t in t_join.DefaultIfEmpty()
                          join p in _context.Products on sl.ProductId equals p.ProductId
                          join uom in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals uom.UnitOfMeasureId
                          where st.ConsignmentStockTransferId == consignmentStockTransferId
                          select new Domain.Entities.Inventory.ConsignmentStockTransferLine
                          {
                              GeneratedId = f.WarehouseProductId,
                              ProductCode = sl.Product.ProductCode,
                              ProductName = sl.Product.ProductDescription,
                              FromOnHandQuantity = f != null ? f.OnHandQuantity : 0,
                              ToOnHandQuantity = t != null ? t.OnHandQuantity : 0,
                              FromAllocatedQuantity = f != null ? f.AllocatedQuantity : 0,
                              ToAllocatedQuantity = t != null ? t.AllocatedQuantity : 0,
                              TransferCost = d.TransferCost == null ? 0 : d.TransferCost,
                              UnitCost = d.UnitCost,
                              Quantity = d.Quantity,
                              SerialNumber = d.SerialNumber,
                              BatchNumber = d.BatchNumber,
                              UnitOfMeasureName = uom.UnitOfMeasure1,
                              ProductId = sl.ProductId,
                              BaseUnitOfMeasureId = sl.Product.DefaultUnitOfMeasureId,
                              DocUnitOfMeasureId = sl.DocUnitOfMeasureId,
                              FromOnHandQuantityBaseUOM = f != null ? f.OnHandQuantity : 0,
                              ToOnHandQuantityBaseUOM = t != null ? t.OnHandQuantity : 0,
                          };

            return await results.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.ConsignmentPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId)
        {
            var results = from st in _context.ConsignmentStockTransfers
                          join d in _context.ConsignmentPurchaseOrderLines on st.ConsignmentStockTransferId equals d.ConsignmentStockTransferId
                          join p in _context.Products on d.ProductId equals p.ProductId
                          join uom in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals uom.UnitOfMeasureId
                          where st.ConsignmentStockTransferId == consignmentStockTransferId
                          select new Domain.Entities.Inventory.ConsignmentPurchaseOrderLines
                          {
                             // GeneratedId = f.WarehouseProductId,
                              ProductCode = d.Product.ProductCode,
                              ProductName = d.Product.ProductDescription,
                              UnitPrice = d.UnitPrice,
                              UnitQuantity = d.UnitQty,
                              GrossValue = d.GrossValue,
                              UnitOfMeasureName = uom.UnitOfMeasure1,
                              ProductId = d.ProductId,
                              BaseUnitOfMeasureId = d.Product.DefaultUnitOfMeasureId,
                              DocUnitOfMeasureId = d.DocUnitOfMeasureId,
                          };

            return await results.ToListAsync();
        }
        public async Task<IEnumerable<Model.ConsignmentStockTransferLine>> GetAsync(int stockTransferId, int companyId)
        {
            var result = await _context.ConsignmentStockTransferLines
                               .Include(p => p.Product)
                               .Include(p => p.BaseUnitOfMeasure)
                               .Where(p => p.ConsignmentStockTransferId == stockTransferId).ToListAsync();
            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId)
        {
            var result = from d in _context.ConsignmentStockTransferDetails
                         where d.ConsignmentStockTransferLineId == stockTransferLineId
                         select new Domain.Entities.Inventory.ConsignmentStockTransferDetail
                         {
                             BatchNumber = d.BatchNumber == null ? "Batch Not Found" : d.BatchNumber,
                             SerialNumber = d.SerialNumber == null ? "Serial Number Not Found" : d.SerialNumber,
                             Quantity = d.Quantity
                         };
            return await result.ToListAsync();

        }
        public async Task SaveAsync(IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine> stockTransferLines, int stockTransferId)
        {
            try
            {
                var products = stockTransferLines.Select(c => c.ProductId).Distinct().ToList();
                var allstockTakeLines = this._context.ConsignmentStockTransferLines.Where(c => c.ConsignmentStockTransferId == stockTransferId);
                foreach (var items in allstockTakeLines.Select(c => c.ConsignmentStockTransferDetails))
                {
                    foreach (var item in items)
                    {
                        _context.Entry(item).State = EntityState.Deleted;
                    }
                }
                foreach (var item in allstockTakeLines)
                {
                    _context.Entry(item).State = EntityState.Deleted;
                }

                foreach (var productId in products)
                {
                    var lineDetails = stockTransferLines.First(c => c.ProductId == productId);
                    Model.ConsignmentStockTransferLine line = new Model.ConsignmentStockTransferLine();
                    line.ConsignmentStockTransferId = stockTransferId;
                    line.CreatedUserId = lineDetails.CreatedUserId;
                    line.CreationDate = DateTime.Now; ;
                    line.BaseUnitOfMeasureId = lineDetails.BaseUnitOfMeasureId;
                    line.ProductId = productId;
                    line.Quantity = stockTransferLines.Where(c => c.ProductId == productId).Sum(c => c.Quantity);
                    line.DocUnitOfMeasureId = lineDetails.DocUnitOfMeasureId;

                    if (line.Quantity == 0)
                        throw new Exception("Transfer quantity cannot be zero.");

                    if (line.DocUnitOfMeasureId == null)
                        throw new Exception("Doc Unit Of Measure cannot be empty.");

                    var details = stockTransferLines.Where(c => c.ProductId == productId);
                    List<Model.ConsignmentStockTransferDetail> detailsList = new List<Model.ConsignmentStockTransferDetail>();
                    foreach (var detailLine in details)
                    {
                        ProductUnitOfMeasure productUOM = await _productUnitOfMeasuresRepository.GetAsync(lineDetails.ProductId.Value
                                                                                                   , (int)(lineDetails.DocUnitOfMeasureId ?? lineDetails.BaseUnitOfMeasureId));

                        var qty = Convert.ToInt64(detailLine.Quantity * productUOM.Conversion.Value);
                        if (qty > detailLine.FromOnHandQuantityBaseUOM)
                            throw new Exception($"Not enough stock for {detailLine.ProductName}");

                        Model.ConsignmentStockTransferDetail newDetailLine = new Model.ConsignmentStockTransferDetail();
                        newDetailLine.BatchNumber = detailLine.BatchNumber;
                        newDetailLine.SerialNumber = detailLine.SerialNumber;
                        newDetailLine.CreatedUserId = detailLine.CreatedUserId;
                        newDetailLine.Quantity = detailLine.Quantity;
                        newDetailLine.TransferCost = detailLine.TransferCost;
                        newDetailLine.UnitCost = detailLine.UnitCost;
                        newDetailLine.CreationDate = DateTime.Now;

                        detailsList.Add(newDetailLine);

                        line.UnitCost = newDetailLine.TransferCost;
                    }

                    line.ConsignmentStockTransferDetails = detailsList;
                    this._context.ConsignmentStockTransferLines.Add(line);

                }
                await this._context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId)
        {
            var result = (from ol in _context.ConsignmentStockTransferLines
                          join p in _context.Products on ol.ProductId equals p.ProductId
                          join so in _context.StockTransfers on ol.ConsignmentStockTransferId equals so.StockTransferId
                          join str in _context.StockTransferReceipts on new { A = so.StockTransferId, B = (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.New }
                            equals new { A = (int)str.StockTransferId, B = (byte)str.StatusEnum } into str_join
                          from str in str_join.DefaultIfEmpty()
                          join w in _context.Warehouses on so.FromWarehouseId equals w.WarehouseId into w_join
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
                          ) on new { A = so.FromWarehouseId, B = ol.ProductId } equals new { A = (int?)wp.WarehouseId, B = (int?)wp.ProductId } into wp_join
                          from wp in wp_join.DefaultIfEmpty()
                          join sa in (
                             from sa in _context.StockAllocations
                             where sa.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.StockTransfer
                                 && sa.CompanyId == companyId
                             group sa by new { sa.TxnLineId } into grp
                             select new
                             {
                                 grp.Key.TxnLineId,
                                 AllocatedQty = grp.Sum(p => p.AllocatedQuantity)
                             }
                          ) on ol.ConsignmentStockTransferId equals sa.TxnLineId into sa_join
                          from sa in sa_join.DefaultIfEmpty()
                          where so.CompanyId == companyId
                             && so.StatusEnum == (byte)Domain.Entities.Inventory.StockTransfer.Status.Submitted
                          select new Domain.Entities.Inventory.StockAllocationLine
                          {
                              TxnLineId = ol.ConsignmentStockTransferId.Value,
                              DocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockTransfer,
                              DocTypeName = "Stock Transfer",
                              DocNumber = so.DocNumber,
                              DocDate = so.DocDate,
                              WarehouseId = so.FromWarehouseId,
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
        public async Task<IEnumerable<ConsignmentStockTransferDetail>> GetByStockTransferLineIdsAsync(IEnumerable<int> stockTansferLineIds)
        {
            return await _context.ConsignmentStockTransferDetails.Where(std => stockTansferLineIds.Contains(std.ConsignmentStockTransferLineId ?? 0))
                                                      .AsNoTracking()
                                                      .ToListAsync();
        }

    }
}
