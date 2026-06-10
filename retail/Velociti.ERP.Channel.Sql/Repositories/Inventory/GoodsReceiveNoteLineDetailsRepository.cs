using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class GoodsReceiveNoteLineDetailsRepository : IGoodsReceiveNoteLineDetailsRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;

        public GoodsReceiveNoteLineDetailsRepository(MarangoniERPContext context
                                                    , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository)
        {
            _context = context;
            _purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
        }

        public async Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetAsync(int grnLineId)
        {
            var result = await _context.GoodsReceiveNoteLineDetails
                            .Include(p=> p.Warehouse)
                            .Where(p => p.GoodsReceiveNoteLineId == grnLineId).ToListAsync();

            return result;
        }

        public async Task SaveListAsync(List<GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails)
        {
            try
            {
                using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
                _context.Database.SetCommandTimeout(300);

                var grnLineId = goodsReceiveNoteLineDetails[0].GoodsReceiveNoteLineId;
                var product = await _context.GoodsReceiveNoteLines.Include(p => p.Product).Where(p => p.GoodsReceiveNoteLineId == grnLineId).Select(p => p.Product).FirstAsync();

                var grnLineDetails = _context.GoodsReceiveNoteLineDetails.Where(p => p.GoodsReceiveNoteLineId == grnLineId);
                var grnLine = await _context.GoodsReceiveNoteLines.Include(p => p.GoodsReceiveNote).SingleAsync(p => p.GoodsReceiveNoteLineId == grnLineId);
                var grn = grnLine.GoodsReceiveNote;
                
                var isFromExchangeOrder = false;
                if(grn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes)
                {
                    var gdn = await _context.GoodsDispatchNotes.FirstAsync(p => p.DocNumber == grn.RefDocNumber);
                    if (gdn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder)
                        isFromExchangeOrder = true;
                }

                //check if batch or serial number already exists
                foreach (var grnLineDetail in goodsReceiveNoteLineDetails)
                {
                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                    {
                        var duplicateGrnLine = await _context.GoodsReceiveNoteLineDetails.FirstOrDefaultAsync(p => p.GoodsReceiveNoteLineId == grnLineDetail.GoodsReceiveNoteLineId
                                                    && p.BatchNumber == grnLineDetail.BatchNumber);

                        if (duplicateGrnLine != null)
                        {
                            throw new Exception("Batch number duplicated - " + grnLineDetail.BatchNumber);
                        }
                    }
                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                    {
                        var duplicateGrnLine = await _context.GoodsReceiveNoteLineDetails.FirstOrDefaultAsync(p => p.GoodsReceiveNoteLineId == grnLineDetail.GoodsReceiveNoteLineId
                                                    && p.SerialNumber == grnLineDetail.SerialNumber);

                        if (duplicateGrnLine != null)
                        {
                            throw new Exception("Serial number duplicated - " + grnLineDetail.SerialNumber);
                        }

                        var warehouseProducts = await _context.WarehouseProducts.Where(p => p.SerialNumber == grnLineDetail.SerialNumber).ToListAsync();
                        if (warehouseProducts.Count > 0)
                            throw new Exception("Serial number already used in stock - " + grnLineDetail.SerialNumber);
                    }

                    if(isFromExchangeOrder)
                    {
                        var oldLineQuantities = grnLineDetails.Sum(p => p.Quantity);
                        var quantities = (oldLineQuantities ?? 0) + (grnLineDetail.Quantity ?? 0);

                        if (quantities > grnLine.Quantity)
                            throw new Exception("Sum of detail lines quantity cannot exceed the quantity in line.");
                    }
                    
                    _context.GoodsReceiveNoteLineDetails.Add(grnLineDetail);
                    await _context.SaveChangesAsync();
                }

                //update received qty in grn line
                grnLine.ReceivedQuantity = await grnLineDetails.SumAsync(p => p.Quantity);

                grnLine.GrossValue = grnLine.ReceivedQuantity * grnLine.Price;

                await ReCalculateApportinedChargesAsync(grn, grnLine);

                var netValue = grnLine.GrossValue + grnLine.ApportionedValue - (grnLine.DiscountValue ?? 0);
                if (netValue < 0)
                {
                    grnLine.DiscountPct = 0;
                    grnLine.DiscountValue = 0;
                    grnLine.NetValue = grnLine.GrossValue;
                }
                else
                    grnLine.NetValue = netValue;

                await _context.SaveChangesAsync();

                transactionScope.Complete();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.GoodsReceiveNoteLineDetails.Include(p=> p.GoodsReceiveNoteLine.GoodsReceiveNote).SingleAsync(p => p.GoodsReceiveNoteLineDetailId == id);
            var grnLine = record.GoodsReceiveNoteLine;
            grnLine.ReceivedQuantity -= record.Quantity;

            grnLine.GrossValue = grnLine.ReceivedQuantity * grnLine.Price;

            await ReCalculateApportinedChargesAsync(grnLine.GoodsReceiveNote, grnLine);
            var netValue = grnLine.GrossValue + grnLine.ApportionedValue - (grnLine.DiscountValue ?? 0);
            if (netValue < 0)
            {
                grnLine.DiscountPct = 0;
                grnLine.DiscountValue = 0;
                grnLine.NetValue = grnLine.GrossValue;
            }
            else
                grnLine.NetValue = netValue;

            _context.GoodsReceiveNoteLineDetails.Remove(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByGRNLineIdAsync(int grnLineId)
        {
            var grnLine = await _context.GoodsReceiveNoteLines.Include(li => li.GoodsReceiveNote).FirstAsync(li => li.GoodsReceiveNoteLineId == grnLineId);
            grnLine.ReceivedQuantity = 0;

            await ReCalculateApportinedChargesAsync(grnLine.GoodsReceiveNote, grnLine);
            grnLine.GrossValue = grnLine.ReceivedQuantity * grnLine.Price;
            var netValue = grnLine.GrossValue - grnLine.DiscountValue;
            if (netValue < 0)
            {
                grnLine.DiscountPct = 0;
                grnLine.DiscountValue = 0;
                grnLine.NetValue = grnLine.GrossValue;
            }
            else
                grnLine.NetValue = netValue;

            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.GoodsReceiveNoteLineDetails WHERE GoodsReceiveNoteLineId = {grnLineId}");
        }

        public async Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetByLineIds(IEnumerable<int> grnLineIds)
        {
            return await _context.GoodsReceiveNoteLineDetails.Where(ld => grnLineIds.Contains(ld.GoodsReceiveNoteLineId.Value))
                                                             .Include(ld => ld.ShipmentQualityControlLines)
                                                             .ToListAsync();
        }

        public async Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetByIds(IEnumerable<int> goodsReceiveNoteLineDetailIds) 
        {
            return await _context.GoodsReceiveNoteLineDetails.Where(ld => goodsReceiveNoteLineDetailIds.Contains(ld.GoodsReceiveNoteLineDetailId))
                                                             .Include(ld => ld.GoodsReceiveNoteLine)
                                                             .ToListAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails)
        {
            _context.GoodsReceiveNoteLineDetails.RemoveRange(goodsReceiveNoteLineDetails);

            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails)
        {
            await _context.GoodsReceiveNoteLineDetails.AddRangeAsync(goodsReceiveNoteLineDetails);

            await _context.SaveChangesAsync();
        }

        private async Task ReCalculateApportinedChargesAsync(GoodsReceiveNote grn, GoodsReceiveNoteLine currentLine)
        {
            decimal apportionedValue = 0;

            if (grn.PurchaseOrderId.HasValue)
            {    
                List<GoodsReceiveNoteLine> grnLines = await _context.GoodsReceiveNoteLines.Where(li => li.GoodsReceiveNoteId == grn.GoodsReceiveNoteId 
                                                                                                    && li.GoodsReceiveNoteLineId != currentLine.GoodsReceiveNoteLineId 
                                                                                                    && li.ReceivedQuantity > 0)
                                                                                          .ToListAsync();
                PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(grn.PurchaseOrderId.Value);
                decimal receivedQtyTotal = grnLines.Sum(li => li.ReceivedQuantity.Value) + (currentLine.ReceivedQuantity ?? 0);


                if (purchaseOrderAdditionalCharge != null && purchaseOrderAdditionalCharge.TotalAllocatedCharges > 0 && receivedQtyTotal > 0)
                {
                    decimal apportion = purchaseOrderAdditionalCharge.TotalAllocatedCharges.Value / receivedQtyTotal;
                    apportionedValue = apportion * (currentLine.ReceivedQuantity ?? 0);

                    grnLines.ForEach(li =>
                    {
                        li.NetValue -= li.ApportionedValue ?? 0;
                        li.ApportionedValue = apportion * li.ReceivedQuantity.Value;
                        li.NetValue += li.ApportionedValue;
                    });
                }
            }

            currentLine.ApportionedValue = apportionedValue;
        }
    }
}
