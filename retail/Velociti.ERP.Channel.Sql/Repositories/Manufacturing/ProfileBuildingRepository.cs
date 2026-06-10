using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices.ComTypes;
using System.Data.SqlTypes;
using System.Transactions;
namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class ProfileBuildingRepository : IProfileBuildingRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IAuditLogRepository _auditLogRepository;

        public ProfileBuildingRepository(MarangoniERPContext context
                                        , IAuditLogRepository auditLogRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProfileBuilding>> GetAllAsync(int companyId, int machineId, DateTime startDate, DateTime endDate)
        {
            _context.Database.SetCommandTimeout(300);

            endDate = endDate.AddDays(1);

            var productionOrders = (from pol in _context.ProductionOrderLines
                                    join po in _context.ProductionOrders on pol.ProductionOrderId equals po.ProductionOrderId
                                    join pd in _context.ProductDies on po.ProductId equals pd.ProductId
                                    join pbl in _context.ProfileBuildingLines on pol.ProductionOrderLineId equals pbl.ProductionOrderLineId into pbl_join
                                    from pbl in pbl_join.DefaultIfEmpty()
                                    where po.CompanyId == companyId
                                     && pol.MachineId == machineId
                                     && pol.StartDateTime >= startDate
                                     && pol.StartDateTime < endDate
                                     && pol.ActualStartDateTime == null
                                     && pbl == null
                                     && po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine
                                    orderby pol.StartDateTime
                                    select new
                                    {
                                        pol.ProductionOrderLineId,
                                        pol.StartDateTime,
                                        pd.DieId,
                                    }).ToList();


            foreach (var productionOrder in productionOrders)
            {
                var prodOrderStartDate = productionOrder.StartDateTime.Value.Date;

                var profileBuilding = _context.ProfileBuildings.Include(p => p.ProfileBuildingLines)
                                            .SingleOrDefault(p => p.MachineId == machineId && p.DieId == productionOrder.DieId && p.PlannedStartDate == prodOrderStartDate);

                if (profileBuilding == null)
                {
                    profileBuilding = new ProfileBuilding();
                    profileBuilding.CompanyId = companyId;
                    profileBuilding.MachineId = machineId;
                    profileBuilding.DieId = productionOrder.DieId;
                    profileBuilding.RequiredQty = 1;
                    profileBuilding.PlannedStartDate = prodOrderStartDate;
                    profileBuilding.CreationDate = DateTime.Now;
                    profileBuilding.ProfileBuildingLines = new List<ProfileBuildingLine>();

                    var profileBuildingLine = profileBuilding.ProfileBuildingLines.SingleOrDefault(p => p.ProductionOrderLineId == productionOrder.ProductionOrderLineId);
                    if (profileBuildingLine == null)
                    {
                        profileBuildingLine = new ProfileBuildingLine
                        {
                            ProductionOrderLineId = productionOrder.ProductionOrderLineId,
                            PlannedStartDate = productionOrder.StartDateTime,
                            CreationDate = DateTime.Now
                        };

                        profileBuilding.ProfileBuildingLines.Add(profileBuildingLine);
                    }
                        
                    _context.ProfileBuildings.Add(profileBuilding);
                    _context.SaveChanges();
                }
                else
                {
                    try
                    {
                        var profileBuildingLine = profileBuilding.ProfileBuildingLines.SingleOrDefault(p => p.ProductionOrderLineId == productionOrder.ProductionOrderLineId);
                        if (profileBuildingLine == null)
                        {
                            profileBuilding.RequiredQty += 1;

                            profileBuildingLine = new ProfileBuildingLine
                            {
                                ProductionOrderLineId = productionOrder.ProductionOrderLineId,
                                PlannedStartDate = productionOrder.StartDateTime,
                                CreationDate = DateTime.Now
                            };

                            profileBuilding.ProfileBuildingLines.Add(profileBuildingLine);
                        }

                        _context.SaveChanges();
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }

            var records = (from pb in _context.ProfileBuildings
                           join di in _context.SupportDatas on pb.DieId equals di.SupportDataId
                           where pb.CompanyId == companyId
                             && pb.MachineId == machineId
                             && pb.PlannedStartDate >= startDate
                             && pb.PlannedStartDate < endDate
                           select new Domain.Entities.Manufacturing.ProfileBuilding
                           {
                               ProfileBuildingId = pb.ProfileBuildingId,
                               DieId = pb.DieId,
                               DieName = di.SupportDataDescription,
                               PlannedStartDate = pb.PlannedStartDate,
                               RequiredQty = pb.RequiredQty,
                               ProducedQty = pb.ProducedQty
                           }).ToListAsync();

            return await records;
        }

        public async Task StockValidationForProfileBuildingAsync(int profileBuildingId, int productionQty)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var profileBuilding = await _context.ProfileBuildings.Include(p => p.ProfileBuildingLines).SingleAsync(p => p.ProfileBuildingId == profileBuildingId);
            profileBuilding.StartDate = DateTime.Now;


            profileBuilding.ProducedQty = profileBuilding.ProducedQty.HasValue ? profileBuilding.ProducedQty.Value : 0;

            if (profileBuilding.RequiredQty < (profileBuilding.ProducedQty + productionQty))
                throw new Exception("Production qty greater than required qty.");

            await _context.SaveChangesAsync();

            var machine = await _context.Machines.FindAsync(profileBuilding.MachineId);
            var warehouse = await _context.Warehouses.Include(p => p.WarehouseProducts).SingleAsync(p => p.CompanyId == profileBuilding.CompanyId && p.WarehouseCode == machine.MachineCode);
            //var warehouseProductIds = _context.ProfileBuildingWarehouseProducts.Where(p => p.MachineId == profileBuilding.MachineId && p.SequenceNumber > 0).Select(p => p.WarehouseProductId);
            var warehouseProducts = warehouse.WarehouseProducts;
            //var stockLines = warehouse.WarehouseProducts.Where(p => warehouseProductIds.Contains(p.WarehouseProductId));

            var profileBuildingLines = profileBuilding.ProfileBuildingLines.Where(p => p.StartDate == null).OrderBy(p => p.PlannedStartDate).Take(productionQty);
            if (productionQty > profileBuildingLines.Count())
                throw new Exception("Production qty greater than required qty.");

            //var totalRequiredQty = 0;
            foreach (var profileBuildingLine in profileBuildingLines)
            {
                var productionOrderLine = await _context.ProductionOrderLines.Include(p => p.ProductionOrder)
                        .Include(p => p.ProductionOrderLineDetails).ThenInclude(p => p.Product).SingleAsync(p => p.ProductionOrderLineId == profileBuildingLine.ProductionOrderLineId);

                var productionOrderLineDetails = productionOrderLine.ProductionOrderLineDetails;

                foreach (var productionOrderLineDetail in productionOrderLineDetails)
                {
                    var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);
                    long requiredQty = productionOrderLineDetail.Quantity.Value;

                    if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods)
                    {
                        //var stockLines = warehouse.WarehouseProducts.Where(p => warehouseProductIds.Contains(p.WarehouseProductId));
                        var stockLines = warehouseProducts.Where(p => p.ProductId == productionOrderLineDetail.ProductId);

                        var totalAvailableQty = stockLines.Sum(p => p.OnHandQuantity ?? 0);
                        if (requiredQty > totalAvailableQty)
                            throw new Exception($"Not enough stock for {product.ProductDescription}");
                    }
                    else
                    {
                        var stockLines = warehouseProducts.Where(p => p.ProductId == productionOrderLineDetail.ProductId);

                        var totalAvailableQty = stockLines.Sum(p => p.OnHandQuantity ?? 0);
                        if (requiredQty > totalAvailableQty)
                            throw new Exception($"Not enough stock for {product.ProductDescription}");
                    }

                }
                //var productionOrderLineDetails = await _context.ProductionOrderLineDetails
                //                .Include(p => p.Product).Where(p => p.ProductionOrderLineId == productionOrderLine.ProductionOrderLineId
                //                            && p.Product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods).ToListAsync();

                //totalRequiredQty += productionOrderLineDetails.Sum(p => p.Quantity ?? 0);
            }

            //var totalAvailableQty = stockLines.Sum(p => p.OnHandQuantity ?? 0);
            //if (totalRequiredQty > totalAvailableQty)
            //    return false;

            transactionScope.Complete();
        }

        public async Task UpdateEndDateAsync(int profileBuildingId, int productionQty)
        {
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<GeneralLedgerLine>();

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var profileBuilding = await _context.ProfileBuildings.Include(p => p.ProfileBuildingLines).SingleAsync(p => p.ProfileBuildingId == profileBuildingId);
            profileBuilding.EndDate = DateTime.Now;

            if (!profileBuilding.ProducedQty.HasValue)
                profileBuilding.ProducedQty = 0;

            //if (profileBuilding.ProducedQty.HasValue)
            //    profileBuilding.ProducedQty += productionQty;
            //else
            //    profileBuilding.ProducedQty = productionQty;

            var avgDuration = (profileBuilding.EndDate - profileBuilding.StartDate).Value.TotalMinutes / productionQty;

            var machine = await _context.Machines.FindAsync(profileBuilding.MachineId);
            var warehouse = await _context.Warehouses.Include(p => p.WarehouseProducts).SingleAsync(p => p.CompanyId == profileBuilding.CompanyId && p.WarehouseCode == machine.MachineCode);
            //var warehouseProductIds = _context.ProfileBuildingWarehouseProducts.Where(p => p.MachineId == profileBuilding.MachineId).Select(p => p.WarehouseProductId);
            var warehouseProducts = warehouse.WarehouseProducts;

            var startTime = profileBuilding.StartDate;
            var profileBuildingLines = profileBuilding.ProfileBuildingLines.Where(p => p.StartDate == null).OrderBy(p => p.PlannedStartDate).Take(productionQty).ToList();
            if (profileBuildingLines.Count() == 0)
                throw new Exception("All production orders completed.");

            foreach (var profileBuildingLine in profileBuildingLines)
            {
                var productionOrderLine = await _context.ProductionOrderLines.Include(p => p.ProductionOrder)
                                                                             .Include(p => p.ProductionOrderLineDetails)
                                                                                .ThenInclude(p => p.Product)
                                                                             .SingleAsync(p => p.ProductionOrderLineId == profileBuildingLine.ProductionOrderLineId);

                var productionOrder = productionOrderLine.ProductionOrder;

                productionOrderLine.ActualStartDateTime = startTime;
                productionOrderLine.ActualEndDateTime = startTime.Value.AddMinutes(avgDuration);

                startTime = productionOrderLine.ActualEndDateTime;

                profileBuildingLine.StartDate = productionOrderLine.ActualStartDateTime;
                profileBuildingLine.EndDate = productionOrderLine.ActualEndDateTime;

                var warehouseProduct = await _context.WarehouseProducts.SingleOrDefaultAsync(p => p.WarehouseId == warehouse.WarehouseId && p.SerialNumber == productionOrder.Barcode);
                if (warehouseProduct != default)
                    continue;

                var productionOrderLineDetails = productionOrderLine.ProductionOrderLineDetails;

                decimal reducedTotalCost = 0;
                decimal totalCost = 0;

                #region Reduce raw material/ SFG stock from machine warehouse
                foreach (var productionOrderLineDetail in productionOrderLineDetails)
                {
                    var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);
                    long requiredQty = productionOrderLineDetail.Quantity.Value;

                    if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods)
                    {
                        var stockLines = from wp in warehouseProducts
                                         where wp.ProductId == productionOrderLineDetail.ProductId
                                             && wp.OnHandQuantity > 0
                                         orderby wp.CreationDate
                                         select wp;

                        foreach (var stockLine in stockLines)
                        {
                            long transferQty = 0;
                            if (stockLine.OnHandQuantity > requiredQty)
                            {
                                transferQty = requiredQty;
                                requiredQty = 0;
                                stockLine.OnHandQuantity -= transferQty;
                            }
                            else
                            {
                                transferQty = stockLine.OnHandQuantity.Value;
                                requiredQty -= transferQty;
                                stockLine.OnHandQuantity = 0;

                                _context.WarehouseProducts.Remove(stockLine);
                            }

                            if (stockLine.OnHandQuantity < 0)
                                throw new Exception("Stock cannot be minus");

                            totalCost += transferQty * (stockLine.UnitCost ?? 0);

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new TxnLineHistory
                            {
                                CompanyId = profileBuilding.CompanyId,
                                RefDocId = profileBuilding.ProfileBuildingId,
                                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProfileBuilding,
                                SrcWarehouseId = stockLine.WarehouseId,
                                ProductId = stockLine.ProductId,
                                LotNumber = stockLine.LotNumber,
                                BatchNumber = stockLine.BatchNumber,
                                SerialNumber = stockLine.SerialNumber,
                                UnitCost = stockLine.UnitCost,
                                UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                Quantity = -transferQty
                            };

                            _context.TxnLineHistories.Add(txnLineHistory);
                            #endregion

                            if (requiredQty == 0)
                                break;
                        }

                    }
                    else
                    {
                        var stockLines = warehouseProducts.Where(p => p.ProductId == productionOrderLineDetail.ProductId);

                        foreach (var stockLine in stockLines)
                        {
                            long transferQty = 0;
                            if (stockLine.OnHandQuantity > requiredQty)
                            {
                                transferQty = requiredQty;
                                requiredQty = 0;
                                stockLine.OnHandQuantity -= transferQty;
                            }
                            else
                            {
                                transferQty = stockLine.OnHandQuantity.Value;
                                requiredQty -= transferQty;
                                stockLine.OnHandQuantity = 0;

                                _context.WarehouseProducts.Remove(stockLine);
                            }

                            if (stockLine.OnHandQuantity < 0)
                                throw new Exception("Stock cannot be minus");

                            totalCost += transferQty * (stockLine.UnitCost ?? 0);

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new TxnLineHistory
                            {
                                CompanyId = profileBuilding.CompanyId,
                                RefDocId = profileBuilding.ProfileBuildingId,
                                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProfileBuilding,
                                SrcWarehouseId = stockLine.WarehouseId,
                                ProductId = stockLine.ProductId,
                                LotNumber = stockLine.LotNumber,
                                BatchNumber = stockLine.BatchNumber,
                                SerialNumber = stockLine.SerialNumber,
                                UnitCost = stockLine.UnitCost,
                                UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                Quantity = -transferQty
                            };

                            _context.TxnLineHistories.Add(txnLineHistory);
                            #endregion

                            if (requiredQty == 0)
                                break;
                        }
                    }

                    if (requiredQty > 0)
                    {
                        throw new Exception($"Not enough stock for {product.ProductDescription}");
                    }
                }
                #endregion

                reducedTotalCost = totalCost;

                #region Machine cost calculation

                TimeSpan morningShiftStart = TimeSpan.Parse("07:00"); // 7.00 AM
                TimeSpan morningShiftEnd = TimeSpan.Parse("19:00"); // 7.00 PM

                byte shiftEnum;
                TimeSpan timeOfDay = productionOrderLine.ActualStartDateTime.Value.TimeOfDay;

                totalCost += (productionOrderLine.MachineCost.Value + productionOrderLine.LabourCost.Value + productionOrderLine.OverheadCost.Value);

                #endregion

                #region Add finished good to machine warehouse
                var finshedProduct = await _context.Products.FindAsync(productionOrder.ProductId);

                //var warehouseProduct = await _context.WarehouseProducts.SingleOrDefaultAsync(p => p.WarehouseId == warehouse.WarehouseId && p.SerialNumber == productionOrder.Barcode);
                //if (warehouseProduct != default)
                //    throw new Exception($"Serial number {productionOrder.Barcode} already exists in warehouse {warehouse.WarehouseName}");

                warehouseProduct = new WarehouseProduct();
                warehouseProduct.CompanyId = productionOrder.CompanyId;
                warehouseProduct.WarehouseId = warehouse.WarehouseId;
                warehouseProduct.ProductId = productionOrder.ProductId.Value;
                warehouseProduct.SerialNumber = productionOrder.Barcode;
                warehouseProduct.UnitCost = totalCost;
                warehouseProduct.UnitOfMeasureId = finshedProduct.DefaultUnitOfMeasureId.Value;
                warehouseProduct.AllocatedQuantity = 0;
                warehouseProduct.OnHandQuantity = 1;
                warehouseProduct.PhysicalQuantity = 1;
                warehouseProduct.CreationDate = DateTime.Now;

                _context.WarehouseProducts.Add(warehouseProduct);

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistoryForFG = new TxnLineHistory
                {
                    CompanyId = profileBuilding.CompanyId,
                    RefDocId = profileBuilding.ProfileBuildingId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProfileBuilding,
                    SrcWarehouseId = warehouseProduct.WarehouseId,
                    ProductId = warehouseProduct.ProductId,
                    LotNumber = warehouseProduct.LotNumber,
                    BatchNumber = warehouseProduct.BatchNumber,
                    SerialNumber = warehouseProduct.SerialNumber,
                    UnitCost = warehouseProduct.UnitCost,
                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                    Quantity = warehouseProduct.OnHandQuantity
                };

                _context.TxnLineHistories.Add(txnLineHistoryForFG);
                #endregion
                #endregion

                profileBuilding.ProducedQty += 1;

                #region General Ledger Lines

                // Labour Cost

                // Machine Cost

                // Overhead Cost

                // Production WIP

                #endregion

            }

            if (generalLedgerLines.Count > 0)
            {
                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

                generalLedgerLines.ForEach(li =>
                {
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    li.BalanceAmount = li.OriginalAmount;
                    li.LinkTxnDocType = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder;
                    li.CurrencyId = baseCurrencyId;
                    li.ExchangeRate = 1;
                    li.Date = DateTime.Now;
                    li.CreationDate = DateTime.Now;
                    li.CompanyId = profileBuilding.CompanyId;
                });

            }

            var hasInvalidRecords = profileBuildingLines.Any(p => p.StartDate == null);
            if (hasInvalidRecords)
                throw new Exception("Start date not set for some records");

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProfileBuildingLine>> GetForBarcodePrintAsync(int profileBuildingId, int count)
        {
            var result = from pbl in _context.ProfileBuildingLines
                         join pb in _context.ProfileBuildings on pbl.ProfileBuildingId equals pb.ProfileBuildingId
                         join pol in _context.ProductionOrderLines on pbl.ProductionOrderLineId equals pol.ProductionOrderLineId
                         join po in _context.ProductionOrders on pol.ProductionOrderId equals po.ProductionOrderId
                         join pr in _context.Products on po.ProductId equals pr.ProductId
                         join x in (
                             from pl in _context.ProductionOrderLines
                             join ma in _context.Machines on pl.MachineId equals ma.MachineId
                             where ma.TypeEnum == (byte)Domain.Entities.Manufacturing.Machine.Type.Press
                             select new
                             {
                                 pl.ProductionOrderId,
                                 ma.MachineName
                             }
                         ) on po.ProductionOrderId equals x.ProductionOrderId
                         where pbl.ProfileBuildingId == profileBuildingId
                            //&& (pbl.IsBarcodePrinted == null || pbl.IsBarcodePrinted == false)
                            && pbl.EndDate != null
                         orderby pol.StartDateTime
                         select new Domain.Entities.Manufacturing.ProfileBuildingLine
                         {
                             ProfileBuildingLineId = pbl.ProfileBuildingLineId,
                             ProductCode = pr.ProductCode,
                             ProductName = pr.ProductDescription,
                             Barcode = po.Barcode,
                             PlannedStartDate = pol.StartDateTime,
                             MachineName = x.MachineName,
                             IsBarcodePrinted = pbl.IsBarcodePrinted ?? false
                         };

            if (count > 0)
            {
                result = result.Where(p => p.IsBarcodePrinted == false);
                result = result.Take(count);
            }

            return await result.ToListAsync();
        }

        public async Task UpdateBarcodePrintedAsync(List<int> profileBuildingLineIds)
        {
            var ids = string.Join(',', profileBuildingLineIds);

            string cmdTxt = $"UPDATE man.ProfileBuildingLines SET IsBarcodePrinted = 1 WHERE ProfileBuildingLineId IN ({ids})";

            await _context.Database.ExecuteSqlRawAsync(cmdTxt);
        }

        public async Task SaveSemifinishedGoodsSequenceAsync(List<ProfileBuildingWarehouseProduct> profileBuildingWarehouseProducts)
        {
            var ids = string.Join(',', profileBuildingWarehouseProducts.Select(p => p.WarehouseProductId));

            string cmdTxt = $"DELETE FROM man.ProfileBuildingWarehouseProducts WHERE WarehouseProductId IN ({ids})";

            await _context.Database.ExecuteSqlRawAsync(cmdTxt);

            _context.ProfileBuildingWarehouseProducts.AddRange(profileBuildingWarehouseProducts);
            await _context.SaveChangesAsync();
        }
    }
}
