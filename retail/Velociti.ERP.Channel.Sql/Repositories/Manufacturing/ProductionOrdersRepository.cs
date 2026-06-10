using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class ProductionOrdersRepository : IProductionOrdersRepository
    {
        private readonly IProductRepository _productRepository;
        private readonly IMaterialRequisitionPlansRepository _materialRequisitionPlansRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IMachinesRepository _machinesRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IInternalOrderLinesRepository _internalOrderLinesRepository;
        private readonly ISemiFinishedGoodsProductionPlansRepository _semiFinishedGoodsProductionPlansRepository;
        private readonly IBillOfOperationsRepository _billOfOperationsRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IBillOfMaterialsRepository _billOfMaterialsRepository;
        private readonly IMachineVisualPlanLinesRepository _machineVisualPlanLinesRepository;
        private readonly MarangoniERPContext _context;

        public ProductionOrdersRepository(MarangoniERPContext context
                , IProductRepository productRepository
                , IMaterialRequisitionPlansRepository materialRequisitionPlansRepository
                , IDocCodeConfigRepository docCodeConfigRepository
                , IMachinesRepository machinesRepository
                , ITxnLineHistoryRepository txnLineHistoryRepository
                , IWarehouseRepository warehouseRepository
                , IInternalOrderLinesRepository internalOrderLinesRepository
                , ISemiFinishedGoodsProductionPlansRepository semiFinishedGoodsProductionPlansRepository
                , IBillOfOperationsRepository billOfOperationsRepository
                , IWarehouseProductsRepository warehouseProductsRepository
                , IBillOfMaterialsRepository billOfMaterialsRepository
                , IMachineVisualPlanLinesRepository machineVisualPlanLinesRepository)
        {
            _context = context;
            _productRepository = productRepository;
            _materialRequisitionPlansRepository = materialRequisitionPlansRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _machinesRepository = machinesRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _warehouseRepository = warehouseRepository;
            _internalOrderLinesRepository = internalOrderLinesRepository;
            _semiFinishedGoodsProductionPlansRepository = semiFinishedGoodsProductionPlansRepository;
            _billOfOperationsRepository = billOfOperationsRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _billOfMaterialsRepository = billOfMaterialsRepository;
            _machineVisualPlanLinesRepository = machineVisualPlanLinesRepository;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetAllAsync(byte docTypeEnum, DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = await (from po in _context.ProductionOrders
                                join pol in (from li in _context.ProductionOrderLines
                                             group li by li.ProductionOrderId into g
                                             select new
                                             {
                                                 ProductionOrderId = g.Key,
                                                 BarcodeScannedStartDateTime = g.Min(p => p.BarcodeScannedStartDateTime),
                                                 ActualStartDateTime = g.Min(p => p.ActualStartDateTime),
                                                 ActualCompletedDateTime = g.Max(p => p.ActualEndDateTime)
                                             }) on po.ProductionOrderId equals pol.ProductionOrderId
                                join p in _context.Products on po.ProductId equals p.ProductId
                                join ca in _context.SupportDatas on po.CancelledActivityId equals ca.SupportDataId into ca_join
                                from ca in ca_join.DefaultIfEmpty()
                                where po.CompanyId == companyId
                                   && po.StartDateTime >= startDate
                                   && po.StartDateTime < endDate
                                   && po.RefDocTypeEnum == docTypeEnum
                                select new Domain.Entities.Manufacturing.ProductionOrder
                                {
                                    ProductionOrderId = po.ProductionOrderId,
                                    CompanyId = po.CompanyId,
                                    DocNumber = po.DocNumber,
                                    RefDocId = po.RefDocId,
                                    RefDocType = docTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine ? "Finished Goods" : "Semi-Finished Goods",
                                    RefDocTypeEnum = po.RefDocTypeEnum,
                                    TypeEnum = po.TypeEnum,
                                    TypeText = po.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToOrder ? "Make To Order"
                                       : po.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToStock ? "Make To Stock"
                                       : po.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork ? "Re-Work" : "-",
                                    ProductCode = p.ProductCode,
                                    ProductDescription = p.ProductDescription,
                                    StartDateTime = po.StartDateTime,
                                    EndDateTime = po.EndDateTime,
                                    BarcodeScannedStartDateTime = pol.BarcodeScannedStartDateTime,
                                    ActualStartDateTime = pol.ActualStartDateTime,
                                    ActualEndDateTime = pol.ActualCompletedDateTime,
                                    Barcode = po.Barcode,
                                    Quantity = po.Quantity,
                                    PlannedWeight = po.PlannedWeight,
                                    ActualWeight = po.ActualWeight,
                                    StatusEnum = po.StatusEnum,
                                    ScrappedReason = ca.SupportDataDescription
                                }).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForSemiFinishedGoodsAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = await (from po in _context.ProductionOrders
                                join pol in (from li in _context.ProductionOrderLines
                                             group li by li.ProductionOrderId into g
                                             select new
                                             {
                                                 ProductionOrderId = g.Key,
                                                 BarcodeScannedStartDateTime = g.Min(p => p.BarcodeScannedStartDateTime),
                                                 ActualStartDateTime = g.Min(p => p.ActualStartDateTime),
                                                 ActualCompletedDateTime = g.Max(p => p.ActualEndDateTime)
                                             }) on po.ProductionOrderId equals pol.ProductionOrderId
                                join p in _context.Products on po.ProductId equals p.ProductId
                                join ca in _context.SupportDatas on po.CancelledActivityId equals ca.SupportDataId into ca_join
                                from ca in ca_join.DefaultIfEmpty()
                                where po.CompanyId == companyId
                                   && po.StartDateTime >= startDate
                                   && po.StartDateTime < endDate
                                   && (po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                                        || po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlanSummary)
                                select new Domain.Entities.Manufacturing.ProductionOrder
                                {
                                    ProductionOrderId = po.ProductionOrderId,
                                    CompanyId = po.CompanyId,
                                    DocNumber = po.DocNumber,
                                    RefDocId = po.RefDocId,
                                    RefDocType = "Semi-Finished Goods",
                                    RefDocTypeEnum = po.RefDocTypeEnum,
                                    TypeEnum = po.TypeEnum,
                                    TypeText = po.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToOrder ? "Make To Order"
                                       : po.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToStock ? "Make To Stock"
                                       : po.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork ? "Re-Work" : "-",
                                    ProductCode = p.ProductCode,
                                    ProductDescription = p.ProductDescription,
                                    StartDateTime = po.StartDateTime,
                                    EndDateTime = po.EndDateTime,
                                    BarcodeScannedStartDateTime = pol.BarcodeScannedStartDateTime,
                                    ActualStartDateTime = pol.ActualStartDateTime,
                                    ActualEndDateTime = pol.ActualCompletedDateTime,
                                    Barcode = po.Barcode,
                                    Quantity = po.Quantity,
                                    PlannedWeight = po.PlannedWeight,
                                    ActualWeight = po.ActualWeight,
                                    StatusEnum = po.StatusEnum,
                                    ScrappedReason = ca.SupportDataDescription
                                }).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetSemiFinishedGoodsForBarcodePrintAsync(int companyId)
        {
            var actualEndDateTimeStartDate = DateTime.Now.AddHours(-2);

            var result = (from po in _context.ProductionOrders
                          join p in _context.Products on po.ProductId equals p.ProductId
                          where po.ActualStartDateTime != null
                            && (po.ActualEndDateTime == null || po.ActualEndDateTime > actualEndDateTimeStartDate)
                            && po.CompanyId == companyId
                            && (po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                                        || po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlanSummary)
                          select new Domain.Entities.Manufacturing.ProductionOrder
                          {
                              ProductionOrderId = po.ProductionOrderId,
                              DocNumber = po.DocNumber,
                              ProductCode = p.ProductCode,
                              ProductDescription = p.ProductDescription,
                              Barcode = po.Barcode,
                              StatusEnum = po.StatusEnum,
                              ActualWeight = po.ActualWeight ?? 0,
                              BomLevel = po.Bomlevel,
                              CreationDate = po.CreationDate
                          }).ToListAsync();

            return await result;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForBarcodePrintAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId)
        {
            var actualEndDateTimeStartDate = DateTime.Now.AddHours(-2);

            var result = (from po in _context.ProductionOrders
                          join p in _context.Products on po.ProductId equals p.ProductId
                          where po.ActualStartDateTime != null
                            && (po.ActualEndDateTime == null || po.ActualEndDateTime > actualEndDateTimeStartDate)
                            && po.CompanyId == companyId
                            && po.RefDocTypeEnum == (byte)documentType
                          select new Domain.Entities.Manufacturing.ProductionOrder
                          {
                              ProductionOrderId = po.ProductionOrderId,
                              DocNumber = po.DocNumber,
                              ProductCode = p.ProductCode,
                              ProductDescription = p.ProductDescription,
                              Barcode = po.Barcode,
                              StatusEnum = po.StatusEnum,
                              ActualWeight = po.ActualWeight ?? 0,
                              BomLevel = po.Bomlevel
                          }).ToListAsync();

            return await result;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForOtherMachineTouchScreenIFunctionAsync(Domain.Entities.Administration.Module.DocumentType documentType,
            int machineId)
        {
            DateTime startDate = DateTime.Today;

            startDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0);
            startDate = startDate.AddHours(-12);
            DateTime endDate = startDate.AddHours(24);

            //DateTime startDate = DateTime.Today;//.AddHours(7);
            //DateTime endDate = startDate.AddDays(1); //.AddHours(12);

            //TimeSpan morningShiftStart = TimeSpan.Parse("07:00"); // 7.00 AM
            //TimeSpan morningShiftEnd = TimeSpan.Parse("19:00"); // 7.00 PM

            //if(DateTime.Now.Hour < 7)
            //{
            //    startDate = startDate.AddDays(-1);
            //}

            //TimeSpan timeOfDay = DateTime.Now.TimeOfDay;
            //if (timeOfDay >= morningShiftStart && timeOfDay <= morningShiftEnd)
            //{
            //    startDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, 7, 0, 0);
            //    endDate = startDate.AddHours(12);
            //}
            //else
            //{
            //    startDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, 19, 0, 0);
            //    endDate = startDate.AddHours(12);
            //}

            var result = (from po in _context.ProductionOrders
                          join ppl in _context.ProductionPlanLines on new { A = (int)po.RefDocId, B = (byte)po.RefDocTypeEnum }
                            equals new { A = ppl.ProductionPlanLineId, B = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine }
                          join ma in _context.Machines on ppl.MachineId equals ma.MachineId
                          join p in _context.Products on po.ProductId equals p.ProductId
                          join pol in _context.ProductionOrderLines on po.ProductionOrderId equals pol.ProductionOrderId
                          join boo in _context.BillOfOperations on po.BillOfOperationId equals boo.BillOfOperationId
                          join bol in _context.BillOfOperationLines on new { A = boo.BillOfOperationId, B = machineId }
                            equals new { A = bol.BillOfOperationId, B = (int)bol.MachineId }
                          where pol.ActualStartDateTime == null
                             && pol.MachineId == machineId
                             && pol.StartDateTime >= startDate
                             && pol.StartDateTime <= endDate
                             && po.RefDocTypeEnum == (byte)documentType
                          select new Domain.Entities.Manufacturing.ProductionOrder
                          {
                              ProductionOrderId = po.ProductionOrderId,
                              DocNumber = po.DocNumber,
                              ProductCode = p.ProductCode,
                              ProductDescription = p.ProductDescription,
                              Barcode = po.Barcode,
                              StatusEnum = po.StatusEnum,
                              StartDateTime = pol.StartDateTime,
                              MachineName = ma.MachineName,
                              CumWeight = bol.CumWeight
                          }).Distinct().ToListAsync();

            return await result;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForOtherMachineTouchScreenIIFunctionAsync(int machineId)
        {
            DateTime startDate = DateTime.Today;

            startDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0);
            startDate = startDate.AddHours(-12);
            DateTime endDate = startDate.AddHours(24);

            var result = (from po in _context.ProductionOrders
                          join p in _context.Products on po.ProductId equals p.ProductId
                          join pol in _context.ProductionOrderLines on po.ProductionOrderId equals pol.ProductionOrderId
                          join ppl in _context.ProductionPlanLines on new { A = (int)po.RefDocId, B = (byte)po.RefDocTypeEnum }
                            equals new { A = ppl.ProductionPlanLineId, B = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine }
                          join ma in _context.Machines on ppl.MachineId equals ma.MachineId
                          join boo in _context.BillOfOperations on po.BillOfOperationId equals boo.BillOfOperationId
                          join bol in _context.BillOfOperationLines on new { A = boo.BillOfOperationId, B = machineId }
                            equals new { A = bol.BillOfOperationId, B = (int)bol.MachineId }
                          where pol.ActualEndDateTime == null
                             && pol.MachineId == machineId
                             && pol.StartDateTime >= startDate
                             && pol.StartDateTime <= endDate
                          select new Domain.Entities.Manufacturing.ProductionOrder
                          {
                              ProductionOrderId = po.ProductionOrderId,
                              DocNumber = po.DocNumber,
                              ProductCode = p.ProductCode,
                              ProductDescription = p.ProductDescription,
                              Barcode = po.Barcode,
                              StatusEnum = po.StatusEnum,
                              StartDateTime = pol.StartDateTime,
                              MachineName = ma.MachineName,
                              CumWeight = bol.CumWeight
                          }).Distinct().ToListAsync();

            return await result;
        }

        public async Task<int> SaveSemiFinishedGoodsOrderAsync(ProductionOrder productionOrder)
        {
            productionOrder.CreationDate = DateTime.Now;

            _context.ProductionOrders.Add(productionOrder);

            await _context.SaveChangesAsync();

            return productionOrder.ProductionOrderId;
        }

        public async Task SaveAsync(ProductionOrder productionOrder)
        {
            //using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            productionOrder.CreationDate = DateTime.Now;

            _context.ProductionOrders.Add(productionOrder);
            await _context.SaveChangesAsync();

            #region Update Material Requisition Plan
            foreach (var line in productionOrder.ProductionOrderLines)
            {
                var lineDetails = line.ProductionOrderLineDetails;
                foreach (var lineDetail in lineDetails)
                {
                    var product = await _productRepository.FindByIdAsync(lineDetail.ProductId.Value);
                    if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.RawMaterials)
                    {
                        var mrp = await _materialRequisitionPlansRepository.FindByDateAndProductAsync(productionOrder.StartDateTime.Value, product.ProductId, productionOrder.TypeEnum.Value, productionOrder.CompanyId);
                        if (mrp == null)
                        {
                            mrp = new MaterialRequisitionPlan
                            {
                                CompanyId = productionOrder.CompanyId,
                                DocDate = productionOrder.StartDateTime.Value.Date,
                                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.MaterialRequisitionPlan, productionOrder.CompanyId),
                                ProductId = product.ProductId,
                                RequiredQuantity = lineDetail.Quantity,
                                ProductionQuantity = lineDetail.Quantity,
                                CreationDate = DateTime.Now,
                                CreatedUserId = productionOrder.CreatedUserId
                            };

                            //var mrpLine = new MaterialRequisitionPlanLine
                            //{
                            //    RefDocLineId = lineDetail.ProductionOrderLineDetailId,
                            //    ProductId = lineDetail.ProductId,
                            //    RequiredQuantity = lineDetail.Quantity,
                            //    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder
                            //};

                            //mrp.MaterialRequisitionPlanLines.Add(mrpLine);

                            _context.MaterialRequisitionPlans.Add(mrp);
                        }
                        else
                        {
                            //var mrpLine = await _context.MaterialRequisitionPlanLines.SingleOrDefaultAsync(p => p.RefDocLineId == lineDetail.ProductionOrderLineDetailId);
                            //if (mrpLine == null)
                            //{
                            //    mrpLine = new MaterialRequisitionPlanLine
                            //    {
                            //        MaterialRequisitionPlanId = mrp.MaterialRequisitionPlanId,
                            //        RefDocLineId = lineDetail.ProductionOrderLineDetailId,
                            //        ProductId = lineDetail.ProductId,
                            //        RequiredQuantity = lineDetail.Quantity,
                            //        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder
                            //    };

                            //    _context.MaterialRequisitionPlanLines.Add(mrpLine);

                            //    mrp.RequiredQuantity += mrpLine.RequiredQuantity;
                            //}
                            //else
                            //{
                            //    mrp.RequiredQuantity -= mrpLine.RequiredQuantity;
                            //    mrpLine.RequiredQuantity = lineDetail.Quantity;
                            //    mrp.RequiredQuantity += mrpLine.RequiredQuantity;
                            //}

                            mrp.RequiredQuantity += lineDetail.Quantity;
                        }
                    }
                }

            }

            await _context.SaveChangesAsync();
            #endregion

            //transactionScope.Complete();
        }

        public async Task ConfirmAsync(ProductionOrder productionOrder)
        {
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<GeneralLedgerLine>();
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.ProductionOrders.Include(p => p.Product).Include(p => p.ProductionOrderLines)
                   .ThenInclude(p => p.ProductionOrderLineDetails).FirstAsync(p => p.ProductionOrderId == productionOrder.ProductionOrderId);

            if (record.ActualEndDateTime.HasValue)
                throw new Exception("Production order already completed.");

            record.ActualWeight = productionOrder.ActualWeight;
            record.ActualEndDateTime = DateTime.Now;

            TimeSpan morningShiftStart = TimeSpan.Parse("07:00"); // 7.00 AM
            TimeSpan morningShiftEnd = TimeSpan.Parse("19:00"); // 7.00 PM

            byte shiftEnum;
            TimeSpan timeOfDay = record.ActualStartDateTime.Value.TimeOfDay;

            if (record.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                || record.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlanSummary)
            {
                decimal totalCostOriginalAmount = 0;
                //Task 1522 Step 02.01
                if (record.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork)
                {
                    var parentProductionOrder = await _context.ProductionOrders.FindAsync(record.ParentId);

                    var boo = await _billOfOperationsRepository.FindByProductIdAsync(record.ProductId.Value);
                    var booFirstLine = boo.BillOfOperationLines.First(p => p.SequenceNo == 1);
                    var machine = await _machinesRepository.FindByIdAsync(booFirstLine.MachineId.Value);
                    var machineWarehouse = await _warehouseRepository.FindByCodeAndCompany(machine.MachineCode, machine.CompanyId.Value);

                    var semifinishedGoodProdPlan = await _semiFinishedGoodsProductionPlansRepository.FindByIdAsync(record.RefDocId.Value);
                    var internalOrderLine = await _internalOrderLinesRepository.GetByIdAsync(semifinishedGoodProdPlan.RefDocLineId.Value);

                    decimal totalCost = 0;
                    #region Reduce Re-Work semi finished goods from the Machine warehouse
                    var stockLines = await _warehouseProductsRepository.GetWarehouseProductsByBatchNumber(machineWarehouse.WarehouseId, record.ProductId.Value, parentProductionOrder.Barcode);
                    long reqQty = record.Quantity.Value;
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

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = record.CompanyId,
                            RefDocId = record.ProductionOrderId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                            RefDocNumber = record.DocNumber,
                            SrcWarehouseId = machineWarehouse.WarehouseId,
                            ProductId = stockLine.ProductId,
                            LotNumber = stockLine.LotNumber,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            Quantity = -transferQty
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        totalCost += (transferQty * (stockLine.UnitCost ?? 0));

                        if (reqQty == 0)
                            break;
                    }

                    if (reqQty > 0)
                    {
                        var product = await _productRepository.FindByIdAsync(record.ProductId.Value);
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }
                    #endregion

                    #region Raw material stock reduce from machine warehouse
                    var bom = await _billOfMaterialsRepository.FindByIdAsync(internalOrderLine.BillOfMaterialId.Value);


                    var bomLines = bom.BillOfMaterialLines;
                    foreach (var bomLine in bomLines)
                    {
                        long? requiredQty = bomLine.Quantity;

                        var warehouseProdcts = await _warehouseProductsRepository.GetByWarehouseProducts(machineWarehouse.WarehouseId, bomLine.ProductId.Value);
                        var onHandQty = warehouseProdcts.Sum(p => p.OnHandQuantity);

                        if (requiredQty > onHandQty)
                        {
                            var product = await _productRepository.FindByIdAsync(bomLine.ProductId.Value);

                            throw new Exception($"Not enough stock for {product.ProductDescription} (On hand:{onHandQty}, Required: {requiredQty})");
                        }

                        foreach (var stockLine in warehouseProdcts)
                        {
                            long transferQty = 0;
                            if (stockLine.OnHandQuantity > requiredQty)
                            {
                                transferQty = requiredQty.Value;
                                requiredQty = 0;
                                stockLine.OnHandQuantity -= transferQty;
                            }
                            else
                            {
                                transferQty = stockLine.OnHandQuantity.Value;
                                requiredQty -= transferQty;
                                stockLine.OnHandQuantity = 0;

                                _context.Remove(stockLine);
                            }

                            if (stockLine.OnHandQuantity < 0)
                                throw new Exception("Stock cannot be minus");

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new TxnLineHistory
                            {
                                CompanyId = record.CompanyId,
                                RefDocId = record.ProductionOrderId,
                                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                                RefDocNumber = record.DocNumber,
                                SrcWarehouseId = machineWarehouse.WarehouseId,
                                ProductId = stockLine.ProductId,
                                LotNumber = stockLine.LotNumber,
                                BatchNumber = stockLine.BatchNumber,
                                SerialNumber = stockLine.SerialNumber,
                                UnitCost = stockLine.UnitCost,
                                UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                Quantity = -transferQty
                            };

                            await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                            #endregion

                            totalCost += (transferQty * (stockLine.UnitCost ?? 0));

                            if (requiredQty == 0)
                                break;
                        }
                    }
                    #endregion

                    #region Machine cost calculation
                    var productionOrderLines = record.ProductionOrderLines;
                    foreach (var line in productionOrderLines)
                    {
                        line.ActualEndDateTime = record.ActualEndDateTime;

                        machine = await _machinesRepository.FindByIdAsync(line.MachineId.Value);

                        var totalMinutes = (decimal)(line.ActualEndDateTime - line.ActualStartDateTime).Value.TotalMinutes;
                        line.MachineCost = Math.Round((machine.StandardRate ?? 0) / 60 * totalMinutes, 2);

                        line.OverheadCost = 0;
                        var overheadLines = await _context.ProductionOrderLineDetails.Where(p => p.ProductionOrderLineId == line.ProductionOrderLineId && p.OverheadInformationId != null).ToListAsync();
                        foreach (var overheadLine in overheadLines)
                        {
                            var machineLine = machine.MachineLines.First(p => p.OverheadInformationId == overheadLine.OverheadInformationId);
                            overheadLine.OverheadCost = Math.Round((machineLine.Amount ?? 0) / 60 * totalMinutes, 2);

                            line.OverheadCost += overheadLine.OverheadCost;
                        }

                        totalCost += (line.MachineCost.Value + line.LabourCost.Value + line.OverheadCost.Value);
                    }
                    #endregion

                    totalCostOriginalAmount = totalCost;

                    #region Add semi finished good stock to SFGQC warehouse
                    totalCost = Math.Round(totalCost / record.ActualWeight.Value, 2);
                    var SFGQC_warehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == record.CompanyId && p.WarehouseCode == "SFGQC");

                    var warehouseProduct = await _context.WarehouseProducts.Where(p => p.WarehouseId == SFGQC_warehouse.WarehouseId && p.ProductId == record.ProductId
                                    && p.BatchNumber == record.Barcode && p.UnitCost == totalCost).SingleOrDefaultAsync();
                    if (warehouseProduct == null)
                    {
                        warehouseProduct = new WarehouseProduct();
                        warehouseProduct.CompanyId = record.CompanyId;
                        warehouseProduct.WarehouseId = SFGQC_warehouse.WarehouseId;
                        warehouseProduct.ProductId = record.ProductId.Value;
                        warehouseProduct.BatchNumber = record.Barcode;
                        warehouseProduct.UnitCost = totalCost;
                        warehouseProduct.UnitOfMeasureId = record.Product.DefaultUnitOfMeasureId.Value;
                        warehouseProduct.AllocatedQuantity = 0;
                        warehouseProduct.OnHandQuantity = (long)record.ActualWeight;
                        warehouseProduct.PhysicalQuantity = (long)record.ActualWeight;
                        warehouseProduct.CreationDate = DateTime.Now;

                        _context.WarehouseProducts.Add(warehouseProduct);
                    }
                    else
                    {
                        warehouseProduct.OnHandQuantity += (long)record.ActualWeight;
                    }
                    #endregion
                }
                else
                {
                    decimal totalCost = 0;
                    var productionOrderLines = record.ProductionOrderLines;
                    foreach (var line in productionOrderLines)
                    {
                        line.ActualEndDateTime = record.ActualEndDateTime;

                        var machine = await _machinesRepository.FindByIdAsync(line.MachineId.Value);

                        var totalMinutes = (decimal)(line.ActualEndDateTime - line.ActualStartDateTime).Value.TotalMinutes;
                        line.MachineCost = Math.Round((machine.StandardRate ?? 0) / 60 * totalMinutes, 2);

                        line.OverheadCost = 0;
                        var overheadLines = await _context.ProductionOrderLineDetails.Where(p => p.ProductionOrderLineId == line.ProductionOrderLineId && p.OverheadInformationId != null).ToListAsync();
                        foreach (var overheadLine in overheadLines)
                        {
                            var machineLine = machine.MachineLines.First(p => p.OverheadInformationId == overheadLine.OverheadInformationId);
                            overheadLine.OverheadCost = Math.Round((machineLine.Amount ?? 0) / 60 * totalMinutes, 2);

                            line.OverheadCost += overheadLine.OverheadCost;
                        }

                        totalCost += (line.MachineCost.Value + line.LabourCost.Value + line.OverheadCost.Value);

                        #region Reduce raw material stock
                        var bom = await _billOfMaterialsRepository.FindByIdAsync(record.BillOfMaterialId.Value);

                        var sfgWarehouse = await _context.Warehouses.SingleAsync(p => p.CompanyId == machine.CompanyId && p.WarehouseCode == "SFGM");
                        var machineWarehouse = await _warehouseRepository.FindByCodeAndCompany(machine.MachineCode, machine.CompanyId.Value);
                        var productLineDetails = line.ProductionOrderLineDetails.Where(p => p.ProductId != null);
                        foreach (var productionOrderLineDetail in productLineDetails)
                        {
                            var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);

                            var multiplyFactor = productionOrderLineDetail.Quantity / (decimal)bom.Quantity;
                            long reqQty = Convert.ToInt64(record.Quantity * multiplyFactor);

                            if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods && record.Bomlevel == 2)
                            {
                                var selectedSFGStock = await _warehouseProductsRepository.GetProductionStockLinesForTransferAsync(machineWarehouse.WarehouseId, productionOrderLineDetail.ProductId.Value);
                                var selectedSFGStockBatchNumbers = selectedSFGStock.Select(p => p.BatchNumber);

                                var stockLines = from wp in _context.WarehouseProducts
                                                 where wp.WarehouseId == machineWarehouse.WarehouseId
                                                     && wp.ProductId == productionOrderLineDetail.ProductId
                                                     && selectedSFGStockBatchNumbers.Contains(wp.BatchNumber)
                                                     && wp.OnHandQuantity > 0
                                                 orderby wp.CreationDate
                                                 select wp;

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

                                    #region Insert stock transaction to TxnLineHistory
                                    var txnLineHistory = new TxnLineHistory
                                    {
                                        CompanyId = record.CompanyId,
                                        RefDocId = record.ProductionOrderId,
                                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                                        RefDocNumber = record.DocNumber,
                                        SrcWarehouseId = stockLine.WarehouseId,
                                        ProductId = stockLine.ProductId,
                                        LotNumber = stockLine.LotNumber,
                                        BatchNumber = stockLine.BatchNumber,
                                        SerialNumber = stockLine.SerialNumber,
                                        UnitCost = stockLine.UnitCost,
                                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                        Quantity = -transferQty
                                    };

                                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                    #endregion

                                    totalCost += (transferQty * (stockLine.UnitCost ?? 0));

                                    if (reqQty == 0)
                                        break;
                                }
                            }
                            else
                            {
                                var stockLines = from wp in _context.WarehouseProducts
                                                 where wp.WarehouseId == machineWarehouse.WarehouseId
                                                     && wp.ProductId == productionOrderLineDetail.ProductId
                                                     && (productionOrderLineDetail.UsedBatchNumber == null || wp.BatchNumber == productionOrderLineDetail.UsedBatchNumber)
                                                     && wp.OnHandQuantity > 0
                                                 select wp;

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

                                    #region Insert stock transaction to TxnLineHistory
                                    var txnLineHistory = new TxnLineHistory
                                    {
                                        CompanyId = record.CompanyId,
                                        RefDocId = record.ProductionOrderId,
                                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                                        RefDocNumber = record.DocNumber,
                                        SrcWarehouseId = stockLine.WarehouseId,
                                        ProductId = stockLine.ProductId,
                                        LotNumber = stockLine.LotNumber,
                                        BatchNumber = stockLine.BatchNumber,
                                        SerialNumber = stockLine.SerialNumber,
                                        UnitCost = stockLine.UnitCost,
                                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                        Quantity = -transferQty
                                    };

                                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                    #endregion

                                    totalCost += (transferQty * (stockLine.UnitCost ?? 0));

                                    if (reqQty == 0)
                                        break;
                                }
                            }

                            if (reqQty > 0)
                            {
                                throw new Exception("Not enough stock for " + product.ProductDescription);
                            }
                        }
                        #endregion
                    }

                    totalCostOriginalAmount = totalCost;

                    //Task 1893 - Point 4
                    if (record.Bomlevel == 1)
                    {
                        #region Add semi finished good stock to SFGM warehouse
                        var weightInDefaultUOM = record.ActualWeight.Value * 1000;
                        totalCost = Math.Round(totalCost / weightInDefaultUOM, 2);
                        var SFGM_warehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == record.CompanyId && p.WarehouseCode == "SFGM");

                        var warehouseProduct = await _context.WarehouseProducts.Where(p => p.WarehouseId == SFGM_warehouse.WarehouseId && p.ProductId == record.ProductId
                                        && p.BatchNumber == record.Barcode && p.UnitCost == totalCost).SingleOrDefaultAsync();
                        if (warehouseProduct == null)
                        {
                            warehouseProduct = new WarehouseProduct();
                            warehouseProduct.CompanyId = record.CompanyId;
                            warehouseProduct.WarehouseId = SFGM_warehouse.WarehouseId;
                            warehouseProduct.ProductId = record.ProductId.Value;
                            warehouseProduct.BatchNumber = record.Barcode;
                            warehouseProduct.UnitCost = totalCost;
                            warehouseProduct.UnitOfMeasureId = record.Product.DefaultUnitOfMeasureId.Value;
                            warehouseProduct.AllocatedQuantity = 0;
                            warehouseProduct.OnHandQuantity = (long)weightInDefaultUOM;
                            warehouseProduct.PhysicalQuantity = (long)weightInDefaultUOM;
                            warehouseProduct.CreationDate = DateTime.Now;

                            _context.WarehouseProducts.Add(warehouseProduct);
                        }
                        else
                        {
                            warehouseProduct.OnHandQuantity += (long)weightInDefaultUOM;
                        }
                        #endregion
                    }
                    else if (record.Bomlevel == 2)
                    {
                        #region Add semi finished good stock to SFGQC warehouse
                        var weightInDefaultUOM = record.ActualWeight.Value * 1000;
                        totalCost = Math.Round(totalCost / weightInDefaultUOM, 2);
                        var SFGQC_warehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == record.CompanyId && p.WarehouseCode == "SFGQC");

                        var warehouseProduct = await _context.WarehouseProducts.Where(p => p.WarehouseId == SFGQC_warehouse.WarehouseId && p.ProductId == record.ProductId
                                        && p.BatchNumber == record.Barcode && p.UnitCost == totalCost).SingleOrDefaultAsync();
                        if (warehouseProduct == null)
                        {
                            warehouseProduct = new WarehouseProduct();
                            warehouseProduct.CompanyId = record.CompanyId;
                            warehouseProduct.WarehouseId = SFGQC_warehouse.WarehouseId;
                            warehouseProduct.ProductId = record.ProductId.Value;
                            warehouseProduct.BatchNumber = record.Barcode;
                            warehouseProduct.UnitCost = totalCost;
                            warehouseProduct.UnitOfMeasureId = record.Product.DefaultUnitOfMeasureId.Value;
                            warehouseProduct.AllocatedQuantity = 0;
                            warehouseProduct.OnHandQuantity = (long)weightInDefaultUOM;
                            warehouseProduct.PhysicalQuantity = (long)weightInDefaultUOM;
                            warehouseProduct.CreationDate = DateTime.Now;

                            _context.WarehouseProducts.Add(warehouseProduct);
                        }
                        else
                        {
                            warehouseProduct.OnHandQuantity += (long)weightInDefaultUOM;
                        }
                        #endregion
                    }

                }

                
            }

            await _context.SaveChangesAsync();
            transactionScope.Complete();
        }

        public async Task UpdateBarcodePrintDateAsync(int id)
        {
            var record = await _context.ProductionOrders.Include(p => p.ProductionOrderLines).FirstAsync(p => p.ProductionOrderId == id);
            record.BarcodePrintedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteByRefDocumentIdAsync(int refDocId, Domain.Entities.Administration.Module.DocumentType documentType)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var productionOrder = await _context.ProductionOrders.Include(p => p.ProductionOrderLines).SingleOrDefaultAsync(p => p.RefDocId == refDocId && p.RefDocTypeEnum == (byte)documentType);
            if (productionOrder != null)
            {

                var productionPlanLine = await _context.ProductionPlanLines.FirstOrDefaultAsync(p => p.ProductionPlanLineId == productionOrder.RefDocId);
                
            }

            transactionScope.Complete();
        }

        public async Task ScrapProductionOrderAsync(Domain.Entities.Manufacturing.ProductionOrderLine productionOrderLine)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var productionOrder = await _context.ProductionOrders.FindAsync(productionOrderLine.ProductionOrderId);
            var productionPlanLine = await _context.ProductionPlanLines.Include(p => p.ProductionPlan).SingleAsync(p => p.ProductionPlanLineId == productionOrder.RefDocId);
            var productionPlan = productionPlanLine.ProductionPlan;

            if (productionOrder.Barcode != productionOrderLine.Barcode)
                throw new Exception($"Production order barcode ({productionOrder.Barcode}) does not match with scanned barcode ({productionOrderLine.Barcode})");

            var machine = await _context.Machines.FindAsync(productionOrderLine.MachineId);
            var machineWarehouse = await _context.Warehouses.Where(p => p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

            if (machineWarehouse == default)
                throw new Exception("Machine warehouse not found - " + machine.MachineCode);

            var warehouseProduct = await _context.WarehouseProducts.SingleOrDefaultAsync(p => p.CompanyId == productionOrder.CompanyId && p.SerialNumber == productionOrder.Barcode);
            if (warehouseProduct == null)
                throw new Exception("Barcode does not exist in machine warehouse");

            var SCRAP_warehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == productionOrder.CompanyId && p.WarehouseCode == "SCRAP");
            if (SCRAP_warehouse == null)
                throw new Exception("SCRAP warehouse not found.");

            #region Insert stock transactions to TxnLineHistory
            var fromTxnLineHistory = new TxnLineHistory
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
                Quantity = -warehouseProduct.OnHandQuantity
            };

            await _txnLineHistoryRepository.SaveAsync(fromTxnLineHistory);

            var toTxnLineHistory = new TxnLineHistory
            {
                CompanyId = productionOrder.CompanyId,
                RefDocId = productionOrder.ProductionOrderId,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                RefDocNumber = productionOrder.DocNumber,
                SrcWarehouseId = SCRAP_warehouse.WarehouseId,
                ProductId = warehouseProduct.ProductId,
                LotNumber = warehouseProduct.LotNumber,
                BatchNumber = warehouseProduct.BatchNumber,
                SerialNumber = warehouseProduct.SerialNumber,
                UnitCost = warehouseProduct.UnitCost,
                UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                Quantity = warehouseProduct.OnHandQuantity
            };

            await _txnLineHistoryRepository.SaveAsync(toTxnLineHistory);
            #endregion

            warehouseProduct.WarehouseId = SCRAP_warehouse.WarehouseId;

            var machineComponents = await _context.MachineProductComponents.Where(p => p.MachineId == machine.MachineId && p.ProductId == productionOrder.ProductId).ToListAsync();
            var componentUnitCost = (warehouseProduct.UnitCost ?? 0) / machineComponents.Sum(p => p.Quantity ?? 0);
            foreach (var component in machineComponents)
            {
                var wp = await _context.WarehouseProducts.SingleOrDefaultAsync(p => p.WarehouseId == machineWarehouse.WarehouseId
                            && p.ProductId == component.ComponentId.Value && p.UnitCost == componentUnitCost && p.UnitOfMeasureId == component.DefaultUnitOfMeasureId);

                if (wp == null)
                {
                    wp = new WarehouseProduct
                    {
                        WarehouseId = machineWarehouse.WarehouseId,
                        CompanyId = productionOrder.CompanyId,
                        ProductId = component.ComponentId.Value,
                        UnitCost = Math.Round(componentUnitCost, 2),
                        UnitOfMeasureId = component.DefaultUnitOfMeasureId.Value,
                        AllocatedQuantity = 0,
                        OnHandQuantity = component.Quantity,
                        PhysicalQuantity = 0,
                        CreationDate = DateTime.Now
                    };

                    _context.WarehouseProducts.Add(wp);
                }
                else
                {
                    wp.OnHandQuantity += component.Quantity;
                }

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = productionOrder.CompanyId,
                    RefDocId = productionOrder.ProductionOrderId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                    RefDocNumber = productionOrder.DocNumber,
                    SrcWarehouseId = wp.WarehouseId,
                    ProductId = wp.ProductId,
                    LotNumber = wp.LotNumber,
                    BatchNumber = wp.BatchNumber,
                    SerialNumber = wp.SerialNumber,
                    UnitCost = wp.UnitCost,
                    UnitOfMeasureId = wp.UnitOfMeasureId,
                    Quantity = wp.OnHandQuantity
                };

                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                #endregion
            }

            if (productionPlanLine.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InternalOrder)
            {
                var internalOrderLine = await _context.InternalOrderLines.FindAsync(productionPlanLine.RefDocLineId);
                if (internalOrderLine != default)
                    internalOrderLine.BalanceQuantity += 1;
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task<ProductionOrder> GetFromRefDocAsync(int refDocId, byte refDocTypeEnum)
        {
            var record = await _context.ProductionOrders.SingleAsync(p => p.RefDocId == refDocId && p.RefDocTypeEnum == refDocTypeEnum);

            return record;
        }

        public async Task<ProductionOrder> FindByIdAsync(int id)
        {
            var record = await _context.ProductionOrders.FindAsync(id);

            return record;
        }

        //For Profile Builder TS
        public async Task DisposeFinishedGoodsAsync(List<int> productionOrderLineIds)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (var productionOrderLineId in productionOrderLineIds)
            {
                var productionOrderLine = await _context.ProductionOrderLines.Include(p => p.ProductionOrder).SingleAsync(p => p.ProductionOrderLineId == productionOrderLineId);
                productionOrderLine.ActualStartDateTime = null;
                productionOrderLine.ActualEndDateTime = null;

                var productionPlanLine = await _context.ProductionPlanLines.SingleAsync(p => p.ProductionPlanCode == productionOrderLine.ProductionOrder.DocNumber);
                productionPlanLine.ActualStartDateTime = null;
                productionPlanLine.ActualEndDateTime = null;

                var profileBuildingLine = await _context.ProfileBuildingLines.Include(p => p.ProfileBuilding).SingleOrDefaultAsync(p => p.ProductionOrderLineId == productionOrderLineId);

                if (profileBuildingLine != default)
                {
                    profileBuildingLine.StartDate = null;
                    profileBuildingLine.EndDate = null;

                    profileBuildingLine.ProfileBuilding.ProducedQty -= 1;
                }

                var machine = await _context.Machines.FindAsync(productionOrderLine.MachineId);
                var warehouse = await _context.Warehouses.SingleAsync(p => p.CompanyId == machine.CompanyId && p.WarehouseCode == machine.MachineCode);

                var kneederMachine = await _context.Machines.SingleOrDefaultAsync(p => p.CompanyId == machine.CompanyId && p.MachineName == "Kneeder");
                if (kneederMachine == default)
                    throw new Exception("Kneeder machine not found");
                var kneederWarehouse = await _context.Warehouses.SingleAsync(p => p.CompanyId == kneederMachine.CompanyId && p.WarehouseCode == kneederMachine.MachineCode);

                var warehouseProduct = await _context.WarehouseProducts.SingleAsync(p => p.WarehouseId == warehouse.WarehouseId
                            && p.SerialNumber == productionOrderLine.ProductionOrder.Barcode);

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = machine.CompanyId,
                    RefDocId = productionOrderLine.ProductionOrder.ProductionOrderId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                    SrcWarehouseId = warehouseProduct.WarehouseId,
                    ProductId = warehouseProduct.ProductId,
                    LotNumber = warehouseProduct.LotNumber,
                    BatchNumber = warehouseProduct.BatchNumber,
                    SerialNumber = warehouseProduct.SerialNumber,
                    UnitCost = warehouseProduct.UnitCost,
                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                    Quantity = warehouseProduct.OnHandQuantity
                };
                #endregion

                txnLineHistory.DstWarehouseId = kneederWarehouse.WarehouseId;
                _context.TxnLineHistories.Add(txnLineHistory);

                warehouseProduct.WarehouseId = kneederWarehouse.WarehouseId;

                await _context.SaveChangesAsync();
            }

            transactionScope.Complete();
        }

        //For Profile Builder TS
        public async Task ScrapFinishedGoodsAsync(List<int> productionOrderLineIds)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (var productionOrderLineId in productionOrderLineIds)
            {
                var productionOrderLine = await _context.ProductionOrderLines.Include(p => p.ProductionOrder).SingleAsync(p => p.ProductionOrderLineId == productionOrderLineId);
                productionOrderLine.ActualStartDateTime = null;
                productionOrderLine.ActualEndDateTime = null;

                var productionPlanLine = await _context.ProductionPlanLines.SingleAsync(p => p.ProductionPlanCode == productionOrderLine.ProductionOrder.DocNumber);
                productionPlanLine.ActualStartDateTime = null;
                productionPlanLine.ActualEndDateTime = null;

                var profileBuildingLine = await _context.ProfileBuildingLines.Include(p => p.ProfileBuilding).SingleOrDefaultAsync(p => p.ProductionOrderLineId == productionOrderLineId);

                if (profileBuildingLine != default)
                {
                    profileBuildingLine.StartDate = null;
                    profileBuildingLine.EndDate = null;

                    profileBuildingLine.ProfileBuilding.ProducedQty -= 1;
                }

                var machine = await _context.Machines.FindAsync(productionOrderLine.MachineId);
                var warehouse = await _context.Warehouses.SingleAsync(p => p.CompanyId == machine.CompanyId && p.WarehouseCode == machine.MachineCode);

                var scrapWarehouse = await _context.Warehouses.SingleAsync(p => p.CompanyId == machine.CompanyId && p.WarehouseCode == "SCRAP");

                var warehouseProduct = await _context.WarehouseProducts.SingleAsync(p => p.WarehouseId == warehouse.WarehouseId
                            && p.SerialNumber == productionOrderLine.ProductionOrder.Barcode);

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = machine.CompanyId,
                    RefDocId = productionOrderLine.ProductionOrder.ProductionOrderId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                    SrcWarehouseId = warehouseProduct.WarehouseId,
                    ProductId = warehouseProduct.ProductId,
                    LotNumber = warehouseProduct.LotNumber,
                    BatchNumber = warehouseProduct.BatchNumber,
                    SerialNumber = warehouseProduct.SerialNumber,
                    UnitCost = warehouseProduct.UnitCost,
                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                    Quantity = warehouseProduct.OnHandQuantity
                };
                #endregion

                txnLineHistory.DstWarehouseId = scrapWarehouse.WarehouseId;
                _context.TxnLineHistories.Add(txnLineHistory);

                warehouseProduct.WarehouseId = scrapWarehouse.WarehouseId;

                await _context.SaveChangesAsync();
            }

            transactionScope.Complete();
        }

        public async Task SaveProductionStockLineAsync(int warehouseId, string barcode)
        {
            var warehouse = await _warehouseRepository.FindByIdAsync(warehouseId);

            var warehouseProducts = await _warehouseProductsRepository.GetByBarcodeAsync(warehouseId, barcode);
            if (warehouseProducts.Count() == 0)
                throw new Exception($"Batch number {barcode} not in warehouse {warehouse.WarehouseName}");

            var stockLine = warehouseProducts.Single();
            if (stockLine.OnHandQuantity == 0)
                throw new Exception($"Stock is zero for batch number {barcode}");

            var prodWarehouseProduct = await _context.ProductionWarehouseProducts.SingleOrDefaultAsync(p => p.WarehouseProductId == stockLine.WarehouseProductId);

            if (prodWarehouseProduct == default)
            {
                prodWarehouseProduct = new ProductionWarehouseProduct()
                {
                    WarehouseProductId = stockLine.WarehouseProductId,
                    BatchNumber = stockLine.BatchNumber,
                    CreationDate = DateTime.Now
                };

                _context.ProductionWarehouseProducts.Add(prodWarehouseProduct);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProductionStockLineAsync(int warehouseProductId)
        {
            var prodWarehouseProduct = await _context.ProductionWarehouseProducts.FindAsync(warehouseProductId);
            if (prodWarehouseProduct != default)
            {
                _context.ProductionWarehouseProducts.Remove(prodWarehouseProduct);
                await _context.SaveChangesAsync();
            }

        }
    }
}
