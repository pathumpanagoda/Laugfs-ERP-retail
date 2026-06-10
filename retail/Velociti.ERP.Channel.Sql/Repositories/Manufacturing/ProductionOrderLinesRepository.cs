using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class ProductionOrderLinesRepository : IProductionOrderLinesRepository
    {
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductionOrderLineDetailsRepository _productionOrderLineDetailsRepository;
        private readonly MarangoniERPContext _context;

        public async Task<IEnumerable<ProductionOrderLine>> GetAsync(int productionOrderId)
        {
            var result = await _context.ProductionOrderLines
                                       .Include(p => p.Machine.MachineLines)
                                         .ThenInclude(p => p.OverheadInformation)
                                       .Include(p => p.Employee)
                                       .Include(p => p.ProductionOrder.BillOfOperation.BillOfOperationLines)
                                       .Include(p => p.Cavity)
                                       .Where(p => p.ProductionOrderId == productionOrderId)
                                       .AsNoTracking()
                                       .ToListAsync();

            return result;
        }

        public async Task<ProductionOrderLine> GetByIdAsync(int productionOrderLineId)
        {
            var result = await _context.ProductionOrderLines
                                       .Include(p => p.Machine.MachineLines)
                                        .ThenInclude(p => p.OverheadInformation)
                                       .Include(p => p.Employee)
                                       .Include(p => p.ProductionOrder.BillOfOperation.BillOfOperationLines)
                                       .AsNoTracking()
                                       .FirstAsync(p => p.ProductionOrderLineId == productionOrderLineId);

            return result;
        }

        public async Task UpdateActualStartDateAsync(int productionOrderId, int machineId)
        {
            int baseCurrencyId = 79; // LKR
            var totalCosts = new Dictionary<int, decimal>();
            var generalLedgerLines = new List<GeneralLedgerLine>();
            var products = new List<Product>();

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var productionOrderLine = await _context.ProductionOrderLines
                        .Include(p => p.ProductionOrder)
                        .Include(p => p.ProductionOrderLineDetails)
                        .SingleAsync(p => p.ProductionOrderId == productionOrderId && p.MachineId == machineId);

            if (productionOrderLine.ActualStartDateTime.HasValue)
                return;

            if (productionOrderLine.ActualStartDateTime == null)
                productionOrderLine.ActualStartDateTime = DateTime.Now;

            var productionOrder = productionOrderLine.ProductionOrder;

            if (productionOrder.ActualStartDateTime == null)
                productionOrder.ActualStartDateTime = productionOrderLine.ActualStartDateTime;
            if (productionOrder.BarcodeScannedStartDateTime == null)
                productionOrder.BarcodeScannedStartDateTime = productionOrderLine.ActualStartDateTime;

            var machine = await _context.Machines.FindAsync(machineId);
            var machineWarehouse = await _context.Warehouses.Where(p => p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

            if (machineWarehouse == default)
                throw new Exception("Machine warehouse not found - " + machine.MachineCode);

            var warehouseProducts = from wp in _context.WarehouseProducts
                                    join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                                    where w.NatureEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseNature.FinishedGoodManufacturing
                                        && wp.OnHandQuantity > 0
                                    select wp;

            var productionOrderLineDetails = productionOrderLine.ProductionOrderLineDetails;
            foreach (var productionOrderLineDetail in productionOrderLineDetails)
            {
                long reqQty = productionOrderLineDetail.Quantity.Value;

                var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);

                products.Add(product);

                if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods)
                {
                    var semiFinishedStock = from wp in _context.WarehouseProducts
                                            where wp.WarehouseId == machineWarehouse.WarehouseId
                                                && wp.OnHandQuantity > 0
                                            select wp;

                    var availableQty = semiFinishedStock.Sum(p => p.OnHandQuantity ?? 0);
                    if (reqQty > availableQty)
                        throw new Exception("Not enough stock for " + product.ProductDescription);

                    continue;
                }

                decimal totalCost = 0;
                var stockLines = warehouseProducts.Where(p => p.ProductId == productionOrderLineDetail.ProductId);
                foreach (var stockLine in stockLines)
                {
                    long transferQty = 0;
                    if (stockLine.OnHandQuantity > reqQty)
                    {
                        stockLine.OnHandQuantity -= reqQty;
                        transferQty = reqQty;
                        reqQty = 0;

                    }
                    else
                    {
                        transferQty = stockLine.OnHandQuantity.Value;
                        reqQty -= transferQty;
                        stockLine.OnHandQuantity = 0;

                        _context.Remove(stockLine);
                    }

                    if (stockLine.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    var toWarehouseProduct = _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId
                                            && p.ProductId == productionOrderLineDetail.ProductId
                                            && p.UnitCost == stockLine.UnitCost
                                            && p.UnitOfMeasureId == stockLine.UnitOfMeasureId);

                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                        toWarehouseProduct = toWarehouseProduct.Where(p => p.BatchNumber == stockLine.BatchNumber);
                    else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                    {
                        toWarehouseProduct = toWarehouseProduct.Where(p => p.SerialNumber == stockLine.SerialNumber);
                        if (toWarehouseProduct.Count() > 0)
                            throw new Exception($"Serial number - {stockLine.SerialNumber} already exists in warehouse - {machineWarehouse.WarehouseName}");
                    }

                    var toStockLine = await toWarehouseProduct.SingleOrDefaultAsync();
                    if (toStockLine == null)
                    {
                        toStockLine = new WarehouseProduct
                        {
                            CompanyId = machine.CompanyId,
                            WarehouseId = machineWarehouse.WarehouseId,
                            ProductId = productionOrderLineDetail.ProductId.Value,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            AllocatedQuantity = 0,
                            OnHandQuantity = transferQty,
                            PhysicalQuantity = transferQty,
                            CreationDate = DateTime.Now
                        };

                        _context.WarehouseProducts.Add(toStockLine);
                    }
                    else
                    {
                        toStockLine.OnHandQuantity += transferQty;
                        toStockLine.PhysicalQuantity += transferQty;
                    }

                    totalCost += transferQty * (toStockLine.UnitCost ?? 0);

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = productionOrder.CompanyId,
                        RefDocId = productionOrder.ProductionOrderId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                        RefDocNumber = productionOrder.DocNumber,
                        SrcWarehouseId = stockLine.WarehouseId,
                        DstWarehouseId = machineWarehouse.WarehouseId,
                        ProductId = stockLine.ProductId,
                        LotNumber = stockLine.LotNumber,
                        BatchNumber = stockLine.BatchNumber,
                        SerialNumber = stockLine.SerialNumber,
                        UnitCost = stockLine.UnitCost,
                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                        Quantity = transferQty
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion

                    if (reqQty == 0)
                        break;
                }

                if (reqQty > 0)
                {
                    throw new Exception("Not enough stock for " + product.ProductDescription);
                }

                totalCosts.Add(productionOrderLineDetail.ProductId.Value, totalCost);
            }

            

            await _context.SaveChangesAsync();
            transactionScope.Complete();
        }

        public async Task UpdateActualStartDateWithWarehouseAsync(int productionOrderId, int machineId, string barcode)
        {
            int baseCurrencyId = 79; // LKR
            var totalCosts = new Dictionary<int, decimal>();
            var generalLedgerLines = new List<GeneralLedgerLine>();
            var products = new List<Product>();

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var productionOrderLine = await _context.ProductionOrderLines
                        .Include(p => p.ProductionOrder)
                        .Include(p => p.ProductionOrderLineDetails)
                            .ThenInclude(p => p.Product)
                        .SingleAsync(p => p.ProductionOrderId == productionOrderId && p.MachineId == machineId);

            if (productionOrderLine.ActualStartDateTime == null)
                productionOrderLine.ActualStartDateTime = DateTime.Now;

            var productionOrder = productionOrderLine.ProductionOrder;

            if (productionOrder.ActualStartDateTime == null)
                productionOrder.ActualStartDateTime = productionOrderLine.ActualStartDateTime;
            if (productionOrder.BarcodeScannedStartDateTime == null)
                productionOrder.BarcodeScannedStartDateTime = productionOrderLine.ActualStartDateTime;

            var machine = await _context.Machines.FindAsync(machineId);
            var machineWarehouse = await _context.Warehouses.Where(p => p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

            if (machineWarehouse == default)
                throw new Exception("Machine warehouse not found - " + machine.MachineCode);

            if (productionOrder.Barcode != barcode)
                throw new Exception($"Production order barcode ({productionOrder.Barcode}) does not match with scanned barcode ({barcode})");

            var previousMachineWarehouse = (from pol in _context.ProductionOrderLines
                                            join ma in _context.Machines on pol.MachineId equals ma.MachineId
                                            join wa in _context.Warehouses on ma.MachineCode equals wa.WarehouseCode
                                            where pol.SequenceNo == productionOrderLine.SequenceNo + 1
                                                 && wa.CompanyId == productionOrder.CompanyId
                                                 && ma.CompanyId == productionOrder.CompanyId
                                                 && pol.ProductionOrderId == productionOrderLine.ProductionOrderId
                                            select wa).AsNoTracking().SingleOrDefault();

            if (previousMachineWarehouse == null)
                throw new Exception($"Previous machine warehouse not found.");

            var fromWarehouseProduct = await _context.WarehouseProducts.SingleOrDefaultAsync(p => p.WarehouseId == previousMachineWarehouse.WarehouseId
                                    && p.ProductId == productionOrder.ProductId && p.SerialNumber == productionOrder.Barcode);
            if (fromWarehouseProduct == null)
                throw new Exception($"Green Tyre Not Available in warehouse {previousMachineWarehouse.WarehouseCode}");

            //var fromWarehouseProduct = await _context.WarehouseProducts.Include(p => p.Warehouse)
            //            .Where(p => p.CompanyId == productionOrder.CompanyId && p.SerialNumber == barcode).FirstOrDefaultAsync();
            //if (fromWarehouseProduct == null)
            //    throw new Exception("Barcode does not exist in stock - " + barcode);

            var warehouseProduct = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.SerialNumber == barcode).FirstOrDefaultAsync();
            if (warehouseProduct != null)
                throw new Exception("Barcode already exists - " + barcode);

            fromWarehouseProduct.WarehouseId = machineWarehouse.WarehouseId;

            #region Insert stock transaction to TxnLineHistory
            var txnLineHistory = new TxnLineHistory
            {
                CompanyId = productionOrder.CompanyId,
                RefDocId = productionOrder.ProductionOrderId,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                RefDocNumber = productionOrder.DocNumber,
                SrcWarehouseId = fromWarehouseProduct.WarehouseId,
                DstWarehouseId = machineWarehouse.WarehouseId,
                ProductId = fromWarehouseProduct.ProductId,
                LotNumber = fromWarehouseProduct.LotNumber,
                BatchNumber = fromWarehouseProduct.BatchNumber,
                SerialNumber = fromWarehouseProduct.SerialNumber,
                UnitCost = fromWarehouseProduct.UnitCost,
                UnitOfMeasureId = fromWarehouseProduct.UnitOfMeasureId,
                Quantity = fromWarehouseProduct.OnHandQuantity
            };

            await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
            #endregion

            var warehouseProducts = from wp in _context.WarehouseProducts
                                    join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                                    where w.NatureEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseNature.FinishedGoodManufacturing
                                        && wp.OnHandQuantity > 0
                                    select wp;

            var productionOrderLineDetails = productionOrderLine.ProductionOrderLineDetails;
            foreach (var productionOrderLineDetail in productionOrderLineDetails)
            {
                var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);

                products.Add(product);

                var stockLines = warehouseProducts.Where(p => p.ProductId == productionOrderLineDetail.ProductId);
                long reqQty = productionOrderLineDetail.Quantity.Value;

                if (productionOrderLineDetail.Product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods)
                {
                    //SFG stock already in machine warehouse. So have to check the stock in machine warehouse
                    var toWarehouseProduct = _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId
                                                && p.ProductId == productionOrderLineDetail.ProductId);

                    var availableQty = toWarehouseProduct.Sum(p => p.OnHandQuantity ?? 0);
                    reqQty -= availableQty;
                }
                else
                {
                    decimal totalCost = 0;
                    foreach (var stockLine in stockLines)
                    {
                        long transferQty = 0;
                        if (stockLine.OnHandQuantity > reqQty)
                        {
                            stockLine.OnHandQuantity -= reqQty;
                            transferQty = reqQty;
                            reqQty = 0;
                        }
                        else
                        {
                            transferQty = stockLine.OnHandQuantity.Value;
                            reqQty -= stockLine.OnHandQuantity.Value;
                            stockLine.OnHandQuantity = 0;

                            _context.Remove(stockLine);
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        var toWarehouseProduct = _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId
                                                && p.ProductId == productionOrderLineDetail.ProductId
                                                && p.UnitCost == stockLine.UnitCost
                                                && p.UnitOfMeasureId == stockLine.UnitOfMeasureId);

                        if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                            toWarehouseProduct = toWarehouseProduct.Where(p => p.BatchNumber == stockLine.BatchNumber);
                        else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                        {
                            toWarehouseProduct = toWarehouseProduct.Where(p => p.SerialNumber == stockLine.SerialNumber);
                            if (toWarehouseProduct.Count() > 0)
                                throw new Exception($"Serial number - {stockLine.SerialNumber} already exists in warehouse - {machineWarehouse.WarehouseName}");
                        }

                        var toStockLine = await toWarehouseProduct.SingleOrDefaultAsync();
                        if (toStockLine == null)
                        {
                            toStockLine = new WarehouseProduct
                            {
                                CompanyId = machine.CompanyId,
                                WarehouseId = machineWarehouse.WarehouseId,
                                ProductId = productionOrderLineDetail.ProductId.Value,
                                BatchNumber = stockLine.BatchNumber,
                                SerialNumber = stockLine.SerialNumber,
                                UnitCost = stockLine.UnitCost,
                                UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                AllocatedQuantity = 0,
                                OnHandQuantity = transferQty,
                                PhysicalQuantity = transferQty,
                                CreationDate = DateTime.Now
                            };

                            _context.WarehouseProducts.Add(toStockLine);
                        }
                        else
                        {
                            toStockLine.OnHandQuantity += transferQty;
                            toStockLine.PhysicalQuantity += transferQty;
                        }

                        totalCost += transferQty * (toStockLine.UnitCost ?? 0);

                        #region Insert stock transaction to TxnLineHistory
                        txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = productionOrder.CompanyId,
                            RefDocId = productionOrder.ProductionOrderId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                            RefDocNumber = productionOrder.DocNumber,
                            SrcWarehouseId = stockLine.WarehouseId,
                            DstWarehouseId = machineWarehouse.WarehouseId,
                            ProductId = stockLine.ProductId,
                            LotNumber = stockLine.LotNumber,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            Quantity = transferQty
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        if (reqQty == 0)
                            break;
                    }

                    totalCosts.Add(productionOrderLineDetail.ProductId.Value, totalCost);
                }
                
                if (reqQty > 0)
                {
                    throw new Exception("Not enough stock for " + product.ProductDescription);
                }
            }

            

            await _context.SaveChangesAsync();
            transactionScope.Complete();
        }

        public async Task UpdateActualEndDateAsync(ProductionOrderLine productionOrderLine, string barcode)
        {
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<GeneralLedgerLine>();

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbProductionOrderLine = await _context.ProductionOrderLines
                        .Include(p => p.ProductionOrder)
                        .Include(p => p.ProductionOrderLineDetails)
                        .SingleAsync(p => p.ProductionOrderId == productionOrderLine.ProductionOrderId && p.MachineId == productionOrderLine.MachineId);

            if (dbProductionOrderLine.ActualEndDateTime == null)
            {
                dbProductionOrderLine.ActualEndDateTime = DateTime.Now;
                dbProductionOrderLine.Weight = productionOrderLine.Weight;
            }

            var machine = await _context.Machines.FindAsync(productionOrderLine.MachineId);
            var machineWarehouse = await _context.Warehouses.Where(p => p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

            if (machineWarehouse == default)
                throw new Exception("Machine warehouse not found - " + machine.MachineCode);

            var productionOrder = dbProductionOrderLine.ProductionOrder;
            if (productionOrder.Barcode != barcode)
                throw new Exception($"Production order barcode ({productionOrder.Barcode}) does not match with scanned barcode ({barcode})");

            var warehouseProduct = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.SerialNumber == barcode).FirstOrDefaultAsync();
            if (warehouseProduct != null)
                throw new Exception("Barcode already exists - " + barcode);

            var product = await _context.Products.FindAsync(productionOrder.ProductId);
            var allocatedEmployees = await GetAllocatedEmployeesAsync(dbProductionOrderLine);

            var actualMachineCost = ((machine.StandardRate ?? 0) / 60) * (decimal)(dbProductionOrderLine.ActualEndDateTime.Value - dbProductionOrderLine.ActualStartDateTime.Value).TotalMinutes;
            var actualLabourCost = ((machine.LabourRate ?? 0) / 60) * ((decimal)(dbProductionOrderLine.ActualEndDateTime.Value - dbProductionOrderLine.ActualStartDateTime.Value).TotalMinutes)
                                                  * allocatedEmployees.Where(e => !string.IsNullOrEmpty(e.ActualEmployee)).Count();

            var machineOverheads = await GetMachineOverheadsAsync(dbProductionOrderLine);
            var actualOverheadCost = machineOverheads.Sum(p => p.ActualOverheadCost);

            var totalCost = actualMachineCost + actualLabourCost + actualOverheadCost;
            warehouseProduct = new WarehouseProduct
            {
                CompanyId = machine.CompanyId,
                WarehouseId = machineWarehouse.WarehouseId,
                ProductId = productionOrder.ProductId.Value,
                BatchNumber = null,
                SerialNumber = barcode,
                UnitCost = totalCost,
                UnitOfMeasureId = product.DefaultUnitOfMeasureId.Value,
                AllocatedQuantity = 0,
                OnHandQuantity = 1,
                PhysicalQuantity = 1,
                CreationDate = DateTime.Now
            };

            _context.WarehouseProducts.Add(warehouseProduct);

            #region Insert stock transaction to TxnLineHistory
            var txnLineHistory = new TxnLineHistory
            {
                CompanyId = productionOrder.CompanyId,
                RefDocId = productionOrder.ProductionOrderId,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                RefDocNumber = productionOrder.DocNumber,
                SrcWarehouseId = warehouseProduct.WarehouseId,
                ProductId = warehouseProduct.ProductId,
                LotNumber = warehouseProduct.LotNumber,
                BatchNumber = warehouseProduct.BatchNumber,
                SerialNumber = warehouseProduct.SerialNumber,
                UnitCost = warehouseProduct.UnitCost,
                UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                Quantity = warehouseProduct.OnHandQuantity
            };

            await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
            #endregion

            await _context.SaveChangesAsync();

            decimal reducedStockTotalCost = await _productionOrderLineDetailsRepository.UpdateBarcodeAndQtyAsync(productionOrderLine.ProductionOrderLineDetails);

            

            transactionScope.Complete();
        }

        public async Task UpdateActualEndDateTS01Async(ProductionOrderLine productionOrderLine, string barcode)
        {
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<GeneralLedgerLine>();

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbProductionOrderLine = await _context.ProductionOrderLines
                        .Include(p => p.ProductionOrder)
                        .Include(p => p.ProductionOrderLineDetails)
                        .SingleAsync(p => p.ProductionOrderId == productionOrderLine.ProductionOrderId && p.MachineId == productionOrderLine.MachineId);

            if (dbProductionOrderLine.ActualEndDateTime == null)
            {
                dbProductionOrderLine.ActualEndDateTime = DateTime.Now;
                dbProductionOrderLine.Weight = productionOrderLine.Weight;
            }

            var machine = await _context.Machines.FindAsync(productionOrderLine.MachineId);
            var machineWarehouse = await _context.Warehouses.Where(p => p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

            if (machineWarehouse == default)
                throw new Exception("Machine warehouse not found - " + machine.MachineCode);

            var productionOrder = dbProductionOrderLine.ProductionOrder;
            if (productionOrder.Barcode != barcode)
                throw new Exception($"Production order barcode ({productionOrder.Barcode}) does not match with scanned barcode ({barcode})");

            var warehouseProduct = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.SerialNumber == barcode).FirstOrDefaultAsync();
            if (warehouseProduct == null)
                throw new Exception("Barcode doesn't exists - " + barcode);

            var allocatedEmployees = await GetAllocatedEmployeesAsync(dbProductionOrderLine);

            var actualMachineCost = ((machine.StandardRate ?? 0) / 60) * (decimal)(dbProductionOrderLine.ActualEndDateTime.Value - dbProductionOrderLine.ActualStartDateTime.Value).TotalMinutes;
            var actualLabourCost = ((machine.LabourRate ?? 0) / 60) * ((decimal)(dbProductionOrderLine.ActualEndDateTime.Value - dbProductionOrderLine.ActualStartDateTime.Value).TotalMinutes)
                                                  * allocatedEmployees.Where(e => !string.IsNullOrEmpty(e.ActualEmployee)).Count();

            var machineOverheads = await GetMachineOverheadsAsync(dbProductionOrderLine);
            var actualOverheadCost = machineOverheads.Sum(p => p.ActualOverheadCost);

            var totalCost = actualMachineCost + actualLabourCost + actualOverheadCost;

            #region Calculate used product cost
            foreach (var productionOrderLineDetail in productionOrderLine.ProductionOrderLineDetails)
            {
                if (productionOrderLineDetail.ActualQuantity == 0)
                    continue;

                machine = await _context.ProductionOrderLines.Include(p => p.Machine).Where(p => p.ProductionOrderLineId == productionOrderLineDetail.ProductionOrderLineId).Select(p => p.Machine).FirstAsync();
                machineWarehouse = await _context.Warehouses.Where(p => p.CompanyId == machine.CompanyId && p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

                if (machineWarehouse == default)
                    throw new Exception("Machine warehouse not found - " + machine.MachineCode);

                var dbProductionOrderLineDetail = await _context.ProductionOrderLineDetails.SingleOrDefaultAsync(p => p.ProductionOrderLineId == productionOrderLineDetail.ProductionOrderLineId && p.ProductId == productionOrderLineDetail.ProductId);
                var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);

                if (dbProductionOrderLineDetail != default)
                    productionOrderLineDetail.ActualQuantity = productionOrderLineDetail.ActualQuantity.HasValue ? productionOrderLineDetail.ActualQuantity.Value : dbProductionOrderLineDetail.Quantity;

                if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods)
                {
                    //if (String.IsNullOrEmpty(productionOrderLineDetail.Barcode))
                    //    throw new Exception($"Please enter a barcode for {product.ProductDescription}");

                    var warehouseProducts = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.ProductId == productionOrderLineDetail.ProductId).OrderBy(p => p.CreationDate).ToListAsync();
                    long reqQty = productionOrderLineDetail.ActualQuantity.Value;

                    long transferQty = 0;
                    foreach (var stockLine in warehouseProducts)
                    {
                        if (stockLine.OnHandQuantity > reqQty)
                        {
                            transferQty = reqQty;
                            reqQty = 0;
                        }
                        else
                        {
                            reqQty -= stockLine.OnHandQuantity.Value;
                            transferQty = stockLine.OnHandQuantity.Value;
                        }

                        totalCost += (transferQty * (stockLine.UnitCost ?? 0));

                        if (reqQty == 0)
                            break;
                    }
                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }
                }
                else
                {
                    var warehouseProducts = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.ProductId == productionOrderLineDetail.ProductId).ToListAsync();
                    long reqQty = productionOrderLineDetail.ActualQuantity.Value;

                    long transferQty = 0;
                    foreach (var stockLine in warehouseProducts)
                    {
                        if (stockLine.OnHandQuantity > reqQty)
                        {
                            transferQty = reqQty;
                            reqQty = 0;
                        }
                        else
                        {
                            reqQty -= stockLine.OnHandQuantity.Value;
                            transferQty = stockLine.OnHandQuantity.Value;
                        }

                        totalCost += (transferQty * (stockLine.UnitCost ?? 0));

                        if (reqQty == 0)
                            break;
                    }
                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }
                }
            }
            #endregion

            warehouseProduct.UnitCost += totalCost;

            await _context.SaveChangesAsync();

            decimal reducedStockTotalCost = await _productionOrderLineDetailsRepository.UpdateBarcodeAndQtyAsync(productionOrderLine.ProductionOrderLineDetails);

            

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.AllocatedEmployee>> GetAllocatedEmployeesAsync(ProductionOrderLine productionOrderLine)
        {
            var estimatedAllocatedEmployees = new List<Domain.Entities.Manufacturing.AllocatedEmployee>();
            var actualAllocatedEmployees = new List<Domain.Entities.Manufacturing.AllocatedEmployee>();

            TimeSpan morningShiftStart = TimeSpan.Parse("07:00"); // 7.00 AM
            TimeSpan morningShiftEnd = TimeSpan.Parse("19:00"); // 7.00 PM

            return estimatedAllocatedEmployees.Union(actualAllocatedEmployees).GroupBy(p => p.WorkstationCadreId).Select(p => p.First());
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.MachineOverhead>> GetMachineOverheadsAsync(ProductionOrderLine productionOrderLine)
        {
            var machineOverheads = new List<Domain.Entities.Manufacturing.MachineOverhead>();

            ProductionOrder productionOrder = productionOrderLine.ProductionOrder;
            BillOfOperation billOfOperation = await _context.BillOfOperations.FindAsync(productionOrder.BillOfOperationId.Value);
            Machine machine = productionOrderLine.Machine;

            foreach (MachineLine machineLine in machine.MachineLines)
            {
                SupportData overHeadInfo = machineLine.OverheadInformation;
                BillOfOperationLine billOfOperationLine = billOfOperation?.BillOfOperationLines?.FirstOrDefault(l => l.MachineId == machineLine.MachineId);

                var machineOverhead = new Domain.Entities.Manufacturing.MachineOverhead()
                {
                    OverheadName = overHeadInfo.SupportDataDescription,
                    ProductionOrderLineId = productionOrderLine.ProductionOrderLineId
                };

                machineOverhead.EstimatedOverheadCost = (machineLine.Amount ?? 0) / 60 * (billOfOperationLine?.StandardDuration ?? 0);

                if (productionOrder.BarcodeScannedStartDateTime.HasValue && productionOrderLine.ActualStartDateTime.HasValue && productionOrderLine.ActualEndDateTime.HasValue)
                    machineOverhead.ActualOverheadCost = (machineLine.Amount ?? 0) / 60 * (decimal)(productionOrderLine.ActualEndDateTime.Value - productionOrderLine.ActualStartDateTime.Value).TotalMinutes;

                if (productionOrder.BarcodeScannedStartDateTime.HasValue && !productionOrderLine.ActualStartDateTime.HasValue && productionOrderLine.ActualEndDateTime.HasValue)
                    machineOverhead.ActualOverheadCost = (machineLine.Amount ?? 0) / 60 * (decimal)(productionOrderLine.ActualEndDateTime.Value - productionOrder.BarcodeScannedStartDateTime.Value).TotalMinutes;

                machineOverheads.Add(machineOverhead);
            }

            return machineOverheads;
        }

    }
}
