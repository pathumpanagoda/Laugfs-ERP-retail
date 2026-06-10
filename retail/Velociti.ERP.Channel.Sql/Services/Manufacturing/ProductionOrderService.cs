using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class ProductionOrderService : IProductionOrderService
    {
        private readonly IProductionOrdersRepository _productionOrdersRepository;
        private readonly IBillOfOperationsRepository _billOfOperationsRepository;
        private readonly IBillOfMaterialsRepository _billOfMaterialsRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMachinesRepository _machinesRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IBillOfOperationLineDetailsRepository _billOfOperationLineDetailsRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IInternalOrderLinesRepository _internalOrderLinesRepository;
        private readonly ISemiFinishedGoodsProductionPlansRepository _semiFinishedGoodsProductionPlansRepository;
        private readonly IMachineVisualPlanLinesRepository _machineVisualPlanLinesRepository;
        private readonly IMapper _mapper;

        public ProductionOrderService(IProductionOrdersRepository productionOrdersRepository
            , IBillOfOperationsRepository billOfOperationsRepository
            , IBillOfMaterialsRepository billOfMaterialsRepository
            , IWarehouseRepository warehouseRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IProductRepository productRepository
            , IMachinesRepository machinesRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IBillOfOperationLineDetailsRepository billOfOperationLineDetailsRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IInternalOrderLinesRepository internalOrderLinesRepository
            , ISemiFinishedGoodsProductionPlansRepository semiFinishedGoodsProductionPlansRepository
            , IMachineVisualPlanLinesRepository machineVisualPlanLinesRepository
            , IMapper mapper)
        {
            _productionOrdersRepository = productionOrdersRepository;
            _billOfOperationsRepository = billOfOperationsRepository;
            _billOfMaterialsRepository = billOfMaterialsRepository;
            _warehouseRepository = warehouseRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _productRepository = productRepository;
            _machinesRepository = machinesRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _billOfOperationLineDetailsRepository = billOfOperationLineDetailsRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _internalOrderLinesRepository = internalOrderLinesRepository;
            _semiFinishedGoodsProductionPlansRepository = semiFinishedGoodsProductionPlansRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductionOrder>> GetAllAsync(byte docTypeEnum, DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _productionOrdersRepository.GetAllAsync(docTypeEnum, startDate, endDate, companyId);

            return items;
        }

        public async Task<IEnumerable<ProductionOrder>> GetForSemiFinishedGoodsAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _productionOrdersRepository.GetForSemiFinishedGoodsAsync(startDate, endDate, companyId);

            return items;
        }

        public async Task<IEnumerable<ProductionOrder>> GetForBarcodePrintAsync(Module.DocumentType documentType, int companyId)
        {
            var records = await _productionOrdersRepository.GetForBarcodePrintAsync(documentType, companyId);

            return records;
        }

        public async Task<IEnumerable<ProductionOrder>> GetSemiFinishedGoodsForBarcodePrintAsync(int companyId)
        {
            var records = await _productionOrdersRepository.GetSemiFinishedGoodsForBarcodePrintAsync(companyId);

            return records;
        }

        public async Task<IEnumerable<ProductionOrder>> GetForOtherMachineTouchScreenIFunctionAsync(Module.DocumentType documentType, int machineId)
        {
            var records = await _productionOrdersRepository.GetForOtherMachineTouchScreenIFunctionAsync(documentType, machineId);

            return records;
        }

        public async Task<IEnumerable<ProductionOrder>> GetForOtherMachineTouchScreenIIFunctionAsync(int machineId)
        {
            var records = await _productionOrdersRepository.GetForOtherMachineTouchScreenIIFunctionAsync(machineId);

            return records;
        }

        public async Task SaveSemiFinishedGoodsOrderAsync(ProductionOrder productionOrder)
        {
            //using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            using var transactionScope = new TransactionScope(
                            TransactionScopeOption.Required,
                            new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted, Timeout = new TimeSpan(0, 30, 0) },
                            TransactionScopeAsyncFlowOption.Enabled);

            var boo = await _billOfOperationsRepository.FindByProductIdAsync(productionOrder.ProductId.Value);
            if (boo == null)
                throw new Exception("Bill of operation not found for the product.");

            var booFirstLine = boo.BillOfOperationLines.First(p => p.SequenceNo == 1);
            var machine = await _machinesRepository.FindByIdAsync(booFirstLine.MachineId.Value);
            var machineWarehouse = await _warehouseRepository.FindByCodeAndCompany(machine.MachineCode, machine.CompanyId.Value);
            if (machineWarehouse == null)
                throw new Exception("Machine warehouse not found: " + machine.MachineCode);

            //Task 1522 Step 01.01
            if (productionOrder.TypeEnum == (byte)ProductionOrder.Type.ReWork)
            {
                int quantity = productionOrder.Quantity.Value;
                for (int i = 1; i <= quantity; i++)
                {
                    decimal totalCost = 0;
                    var totalCosts = new Dictionary<int, decimal>();
                    var barcode = productionOrder.Barcode;
                    var parentProdOrder = await _productionOrdersRepository.FindByIdAsync(productionOrder.ProductionOrderId);
                    var semifinishedGoodProdPlan = await _semiFinishedGoodsProductionPlansRepository.FindByIdAsync(productionOrder.RefDocId.Value);
                    var internalOrderLine = await _internalOrderLinesRepository.GetByIdAsync(semifinishedGoodProdPlan.RefDocLineId.Value);

                    var bom = await _billOfMaterialsRepository.FindByIdAsync(internalOrderLine.BillOfMaterialId.Value);
                    if (bom == null)
                        throw new Exception("Bill of material not found for the product.");

                    var SFGRW_warehouse = await _warehouseRepository.FindByCodeAndCompany("SFGRW", machine.CompanyId.Value);
                    if (SFGRW_warehouse == null)
                        throw new Exception("SFGRW warehouse not found.");

                    #region Create production order
                    productionOrder.ProductionOrderId = default;
                    productionOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.ProductionOrder, productionOrder.CompanyId);
                    productionOrder.RefDocTypeEnum = (byte)Module.DocumentType.SemiFinishedGoodsProductionPlan;
                    productionOrder.StartDateTime = DateTime.Now;
                    productionOrder.ActualStartDateTime = DateTime.Now;
                    productionOrder.BillOfMaterialId = bom.BillOfMaterialId;
                    productionOrder.BillOfOperationId = boo.BillOfOperationId;
                    productionOrder.Quantity = (int)productionOrder.PlannedWeight;
                    productionOrder.ParentId = parentProdOrder.ProductionOrderId;
                    productionOrder.ProductionOrderLines = new List<ProductionOrderLine>();

                    var booLines = boo.BillOfOperationLines;
                    foreach (var booLine in booLines)
                    {
                        var productionOrderLine = new ProductionOrderLine
                        {
                            SequenceNo = booLine.SequenceNo,
                            MachineId = booLine.MachineId,
                            ActualStartDateTime = productionOrder.ActualStartDateTime,
                            MachineCost = 0,
                            OverheadCost = 0,
                            LabourCost = 0,
                            CreationDate = DateTime.Now
                        };

                        productionOrderLine.ProductionOrderLineDetails = new List<ProductionOrderLineDetail>();

                        var billOfOperationLineDetails = await _billOfOperationLineDetailsRepository.GetAsync(booLine.BillOfOperationLineId);
                        foreach (var billOfOperationLineDetail in billOfOperationLineDetails)
                        {
                            var productionOrderLineDetail = new ProductionOrderLineDetail
                            {
                                BillOfOperationLineDetailId = billOfOperationLineDetail.BillOfOperationLineDetailId,
                                ProductId = billOfOperationLineDetail.ProductId,
                                Quantity = productionOrder.Quantity * billOfOperationLineDetail.Quantity,
                                CreationDate = DateTime.Now
                            };

                            productionOrderLine.ProductionOrderLineDetails.Add(productionOrderLineDetail);
                        }

                        var machineLines = machine.MachineLines;
                        foreach (var machineLine in machineLines)
                        {
                            var productionOrderLineDetail = new ProductionOrderLineDetail
                            {
                                OverheadInformationId = machineLine.OverheadInformationId,
                                OverheadCost = 0,
                                CreationDate = DateTime.Now
                            };

                            productionOrderLine.ProductionOrderLineDetails.Add(productionOrderLineDetail);
                        }

                        productionOrder.ProductionOrderLines.Add(productionOrderLine);
                    }

                    productionOrder.ProductionOrderId = await _productionOrdersRepository.SaveSemiFinishedGoodsOrderAsync(_mapper.Map<Model.ProductionOrder>(productionOrder));
                    #endregion

                    #region Transfer Re-Work semi finished goods from the "Semi Finished Goods Rework" warehouse to the Machine warehouse
                    var stockLines = await _warehouseProductsRepository.GetWarehouseProductsByBatchNumber(SFGRW_warehouse.WarehouseId, productionOrder.ProductId.Value, barcode);
                    //var stockLines = await _warehouseProductsRepository.GetByWarehouseProducts(SFGRW_warehouse.WarehouseId, productionOrder.ProductId.Value);
                    //stockLines = stockLines.Where(p => p.BatchNumber == productionOrder.Barcode);


                    long reqQty = productionOrder.Quantity.Value;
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

                            await _warehouseProductsRepository.DeleteAsync(stockLine);
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        var warehouseProduct = await _warehouseProductsRepository.GetWarehouseProductByBatchNumberAndUnitCost(machineWarehouse.WarehouseId, productionOrder.ProductId.Value, barcode, stockLine.UnitCost.Value);
                        if (warehouseProduct == null)
                        {
                            warehouseProduct = new Model.WarehouseProduct
                            {
                                WarehouseId = machineWarehouse.WarehouseId,
                                CompanyId = productionOrder.CompanyId,
                                ProductId = stockLine.ProductId,
                                SerialNumber = stockLine.SerialNumber,
                                BatchNumber = stockLine.BatchNumber,
                                UnitCost = stockLine.UnitCost,
                                UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                AllocatedQuantity = 0,
                                OnHandQuantity = transferQty,
                                PhysicalQuantity = transferQty,
                                ProductExpiryDate = stockLine.ProductExpiryDate,
                                WarrantyDate = stockLine.WarrantyDate,
                                Grade = stockLine.Grade,
                                PalletCode = stockLine.PalletCode
                            };
                        }
                        else
                        {
                            warehouseProduct.OnHandQuantity += transferQty;
                        }

                        totalCost += (warehouseProduct.UnitCost ?? 0) * transferQty;

                        await _warehouseProductsRepository.SaveAsync(warehouseProduct);

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new Model.TxnLineHistory
                        {
                            CompanyId = productionOrder.CompanyId,
                            RefDocId = productionOrder.ProductionOrderId,
                            RefDocTypeEnum = (byte)Module.DocumentType.ProductionOrder,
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

                    totalCosts.Add(productionOrder.ProductId.Value, totalCost);

                    if (reqQty > 0)
                    {
                        var product = await _productRepository.FindByIdAsync(productionOrder.ProductId.Value);
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }
                    #endregion

                    #region Raw material stock transfer to machine warehouse
                    var bomLines = bom.BillOfMaterialLines;
                    foreach (var bomLine in bomLines)
                    {
                        totalCost = 0;
                        long? requiredQty = bomLine.Quantity;

                        var warehouseProdcts = await _warehouseProductsRepository.GetByWarehouseProducts(productionOrder.WarehouseId.Value, bomLine.ProductId.Value);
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

                                await _warehouseProductsRepository.DeleteAsync(stockLine);
                            }

                            if (stockLine.OnHandQuantity < 0)
                                throw new Exception("Stock cannot be minus");

                            var warehouseProduct = await _warehouseProductsRepository.GetByWarehouseProductByUnitCost(machineWarehouse.WarehouseId, stockLine.ProductId, stockLine.UnitCost ?? 0);

                            if (warehouseProduct == null)
                            {
                                warehouseProduct = new Model.WarehouseProduct
                                {
                                    WarehouseId = machineWarehouse.WarehouseId,
                                    CompanyId = productionOrder.CompanyId,
                                    ProductId = stockLine.ProductId,
                                    UnitCost = stockLine.UnitCost,
                                    UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                    AllocatedQuantity = 0,
                                    OnHandQuantity = transferQty,
                                    PhysicalQuantity = transferQty,
                                    ProductExpiryDate = stockLine.ProductExpiryDate,
                                    WarrantyDate = stockLine.WarrantyDate,
                                    Grade = stockLine.Grade,
                                    PalletCode = stockLine.PalletCode
                                };
                            }
                            else
                            {
                                warehouseProduct.OnHandQuantity += transferQty;
                            }

                            totalCost += (warehouseProduct.UnitCost ?? 0) * transferQty;

                            await _warehouseProductsRepository.SaveAsync(warehouseProduct);

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new Model.TxnLineHistory
                            {
                                CompanyId = productionOrder.CompanyId,
                                RefDocId = productionOrder.ProductionOrderId,
                                RefDocTypeEnum = (byte)Module.DocumentType.ProductionOrder,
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

                            if (requiredQty == 0)
                                break;
                        }

                        if (totalCosts.ContainsKey(bomLine.ProductId.Value))
                            totalCosts[bomLine.ProductId.Value] += totalCost;
                        else
                            totalCosts.Add(bomLine.ProductId.Value, totalCost);
                    }
                    #endregion

                    await AddGeneralLedgerLinesAsync(productionOrder, totalCosts);
                }
            }
            else
            {
                var bom = await _billOfMaterialsRepository.FindByIdAsync(boo.BillOfMaterialId.Value);
                if (bom == null)
                    throw new Exception("Bill of material not found for the product.");

                int quantity = productionOrder.Quantity.Value;
                for (int i = 1; i <= quantity; i++)
                {
                    var totalCosts = new Dictionary<int, decimal>();

                    #region Create production order
                    var prodOrder = new ProductionOrder();
                    prodOrder.ProductId = productionOrder.ProductId;
                    prodOrder.TypeEnum = productionOrder.TypeEnum;
                    prodOrder.CompanyId = productionOrder.CompanyId;
                    prodOrder.PlannedWeight = productionOrder.PlannedWeight;
                    prodOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.ProductionOrder, productionOrder.CompanyId);
                    prodOrder.RefDocTypeEnum = (byte)Module.DocumentType.SemiFinishedGoodsProductionPlanSummary;
                    prodOrder.RefDocId = productionOrder.RefDocId;
                    prodOrder.StartDateTime = DateTime.Now;
                    prodOrder.ActualStartDateTime = DateTime.Now;
                    prodOrder.BillOfMaterialId = bom.BillOfMaterialId;
                    prodOrder.BillOfOperationId = boo.BillOfOperationId;
                    prodOrder.Quantity = (int)productionOrder.PlannedWeight;
                    prodOrder.BomLevel = productionOrder.BomLevel;
                    prodOrder.ProductionOrderLines = new List<ProductionOrderLine>();

                    //var multiplyFactor = productionOrder.PlannedWeight / bom.Quantity;

                    var booLines = boo.BillOfOperationLines;
                    foreach (var booLine in booLines)
                    {
                        var productionOrderLine = new ProductionOrderLine
                        {
                            SequenceNo = booLine.SequenceNo,
                            MachineId = booLine.MachineId,
                            ActualStartDateTime = prodOrder.ActualStartDateTime,
                            MachineCost = 0,
                            OverheadCost = 0,
                            LabourCost = 0,
                            CreationDate = DateTime.Now
                        };

                        productionOrderLine.ProductionOrderLineDetails = new List<ProductionOrderLineDetail>();

                        var billOfOperationLineDetails = await _billOfOperationLineDetailsRepository.GetAsync(booLine.BillOfOperationLineId);
                        foreach (var billOfOperationLineDetail in billOfOperationLineDetails)
                        {
                            //string usedBatchNumber = null;
                            //var product = await _productRepository.FindByIdAsync(billOfOperationLineDetail.ProductId.Value);
                            //if (product.CategoryEnum == (byte)Product.Category.SemiFinishedGoods && prodOrder.BomLevel == 2)
                            //{
                            //    usedBatchNumber = productionOrder.Barcode;
                            //}
                            var multiplyFactor = billOfOperationLineDetail.Quantity / (decimal)bom.Quantity;

                            var productionOrderLineDetail = new ProductionOrderLineDetail
                            {
                                BillOfOperationLineDetailId = billOfOperationLineDetail.BillOfOperationLineDetailId,
                                ProductId = billOfOperationLineDetail.ProductId,
                                Quantity = Convert.ToInt64(prodOrder.Quantity * multiplyFactor),
                                //UsedBatchNumber = usedBatchNumber,
                                CreationDate = DateTime.Now
                            };

                            productionOrderLine.ProductionOrderLineDetails.Add(productionOrderLineDetail);
                        }

                        var machineLines = machine.MachineLines;
                        foreach (var machineLine in machineLines)
                        {
                            var productionOrderLineDetail = new ProductionOrderLineDetail
                            {
                                OverheadInformationId = machineLine.OverheadInformationId,
                                OverheadCost = 0,
                                CreationDate = DateTime.Now
                            };

                            productionOrderLine.ProductionOrderLineDetails.Add(productionOrderLineDetail);
                        }

                        prodOrder.ProductionOrderLines.Add(productionOrderLine);
                    }

                    prodOrder.ProductionOrderId = await _productionOrdersRepository.SaveSemiFinishedGoodsOrderAsync(_mapper.Map<Model.ProductionOrder>(prodOrder));
                    #endregion

                    #region Stock transfer to machine warehouse
                    
                    
                    var bomLines = bom.BillOfMaterialLines;
                    foreach (var bomLine in bomLines)
                    {
                        var multiplyFactor = bomLine.Quantity / (decimal)bom.Quantity;

                        var product = bomLine.Product;
                        long requiredQty = Convert.ToInt64(prodOrder.Quantity * multiplyFactor);
                        decimal totalCost = 0;

                        //Task 1893 - Point 3
                        if (product.CategoryEnum == (byte)Product.Category.SemiFinishedGoods && prodOrder.BomLevel == 2)
                        {
                            //var machineStockLines = await _warehouseProductsRepository.GetByWarehouseProducts(machineWarehouse.WarehouseId, bomLine.ProductId.Value);
                            //requiredQty = requiredQty - machineStockLines.Sum(p => p.OnHandQuantity ?? 0);

                            //if (requiredQty < 1)
                            //    continue;

                            var selectedSFGStock = await _warehouseProductsRepository.GetProductionStockLinesForTransferAsync(productionOrder.WarehouseId.Value, bomLine.ProductId.Value);

                            var stockLines = selectedSFGStock.OrderBy(p => p.CreationDate);
                            var onHandQty = stockLines.Sum(p => p.OnHandQuantity ?? 0);
                            if (requiredQty > onHandQty)
                            {
                                throw new Exception($"Not enough stock for {product.ProductDescription} (On hand:{onHandQty}, Required: {requiredQty})");
                            }

                            //if (String.IsNullOrEmpty(productionOrder.Barcode))
                            //    throw new Exception("Please enter a barcode");

                            //var barcodeProduct = await _productRepository.GetByBarcodeAsync(productionOrder.Barcode, prodOrder.CompanyId);
                            //if (barcodeProduct.ProductId != product.ProductId)
                            //    throw new Exception($"Barcode does not match with the required product: {product.ProductDescription}");

                            //var stockLines = await _warehouseProductsRepository.GetWarehouseProductsByBatchNumber(productionOrder.WarehouseId.Value, bomLine.ProductId.Value, productionOrder.Barcode);
                            //var onHandQty = stockLines.Sum(p => p.OnHandQuantity);

                            //if (requiredQty > onHandQty)
                            //{
                            //    throw new Exception($"Not enough stock for {product.ProductDescription} (On hand:{onHandQty}, Required: {requiredQty})");
                            //}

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

                                    await _warehouseProductsRepository.DeleteAsync(stockLine);
                                }

                                if (stockLine.OnHandQuantity < 0)
                                    throw new Exception("Stock cannot be minus");

                                totalCost += transferQty * (stockLine.UnitCost ?? 0);

                                var warehouseProduct = await _warehouseProductsRepository.GetWarehouseProductByBatchNumberAndUnitCost(machineWarehouse.WarehouseId, stockLine.ProductId, stockLine.BatchNumber, stockLine.UnitCost ?? 0);

                                if (warehouseProduct == null)
                                {
                                    warehouseProduct = new Model.WarehouseProduct
                                    {
                                        WarehouseId = machineWarehouse.WarehouseId,
                                        CompanyId = prodOrder.CompanyId,
                                        ProductId = stockLine.ProductId,
                                        SerialNumber = stockLine.SerialNumber,
                                        BatchNumber = stockLine.BatchNumber,
                                        UnitCost = stockLine.UnitCost,
                                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                        AllocatedQuantity = 0,
                                        OnHandQuantity = transferQty,
                                        PhysicalQuantity = transferQty,
                                        ProductExpiryDate = stockLine.ProductExpiryDate,
                                        WarrantyDate = stockLine.WarrantyDate,
                                        Grade = stockLine.Grade,
                                        PalletCode = stockLine.PalletCode,
                                        CreationDate = DateTime.Now
                                    };
                                }
                                else
                                {
                                    warehouseProduct.OnHandQuantity += transferQty;
                                }

                                await _warehouseProductsRepository.SaveAsync(warehouseProduct);

                                #region Insert stock transaction to TxnLineHistory
                                var txnLineHistory = new Model.TxnLineHistory
                                {
                                    CompanyId = prodOrder.CompanyId,
                                    RefDocId = prodOrder.ProductionOrderId,
                                    RefDocTypeEnum = (byte)Module.DocumentType.ProductionOrder,
                                    RefDocNumber = prodOrder.DocNumber,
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

                                if (requiredQty == 0)
                                    break;
                            }

                            if (totalCosts.ContainsKey(prodOrder.ProductId.Value))
                                totalCosts[prodOrder.ProductId.Value] += totalCost;
                            else
                                totalCosts.Add(prodOrder.ProductId.Value, totalCost);
                        }
                        else
                        {
                            var warehouseProdcts = await _warehouseProductsRepository.GetByWarehouseProducts(productionOrder.WarehouseId.Value, bomLine.ProductId.Value);
                            var onHandQty = warehouseProdcts.Sum(p => p.OnHandQuantity ?? 0);

                            if (requiredQty > onHandQty)
                            {
                                throw new Exception($"Not enough stock for {product.ProductDescription} (On hand:{onHandQty}, Required: {requiredQty})");
                            }

                            foreach (var stockLine in warehouseProdcts)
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

                                    await _warehouseProductsRepository.DeleteAsync(stockLine);
                                }

                                if (stockLine.OnHandQuantity < 0)
                                    throw new Exception("Stock cannot be minus");

                                totalCost += transferQty * (stockLine.UnitCost ?? 0);

                                var warehouseProduct = await _warehouseProductsRepository.GetByWarehouseProductByUnitCost(machineWarehouse.WarehouseId, stockLine.ProductId, stockLine.UnitCost ?? 0);

                                if (warehouseProduct == null)
                                {
                                    warehouseProduct = new Model.WarehouseProduct
                                    {
                                        WarehouseId = machineWarehouse.WarehouseId,
                                        CompanyId = prodOrder.CompanyId,
                                        ProductId = stockLine.ProductId,
                                        SerialNumber = stockLine.SerialNumber,
                                        BatchNumber = stockLine.BatchNumber,
                                        UnitCost = stockLine.UnitCost,
                                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                        AllocatedQuantity = 0,
                                        OnHandQuantity = transferQty,
                                        PhysicalQuantity = transferQty,
                                        ProductExpiryDate = stockLine.ProductExpiryDate,
                                        WarrantyDate = stockLine.WarrantyDate,
                                        Grade = stockLine.Grade,
                                        PalletCode = stockLine.PalletCode,
                                        CreationDate = DateTime.Now
                                    };
                                }
                                else
                                {
                                    warehouseProduct.OnHandQuantity += transferQty;
                                }

                                await _warehouseProductsRepository.SaveAsync(warehouseProduct);

                                #region Insert stock transaction to TxnLineHistory
                                var txnLineHistory = new Model.TxnLineHistory
                                {
                                    CompanyId = prodOrder.CompanyId,
                                    RefDocId = prodOrder.ProductionOrderId,
                                    RefDocTypeEnum = (byte)Module.DocumentType.ProductionOrder,
                                    RefDocNumber = prodOrder.DocNumber,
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

                                if (requiredQty == 0)
                                    break;
                            }

                            if (totalCosts.ContainsKey(bomLine.ProductId.Value))
                                totalCosts[bomLine.ProductId.Value] += totalCost;
                            else
                                totalCosts.Add(bomLine.ProductId.Value, totalCost);
                        }
                    }
                    #endregion

                    await AddGeneralLedgerLinesAsync(prodOrder, totalCosts);
                }
            }

            transactionScope.Complete();
        }

        private async Task AddGeneralLedgerLinesAsync(ProductionOrder prodOrder, Dictionary<int, decimal> totalCosts)
        {
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            // Production Inventory

            var productionInventoryGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            IEnumerable<Model.Product> products = await _productRepository.GetByIdsAsync(totalCosts.Keys);


            generalLedgerLines.AddRange(productionInventoryGeneralLedgerLines.GroupBy(li => li.ChartOfAccountId).Select(g => new Model.GeneralLedgerLine
            {
                ChartOfAccountId = g.Key,
                OriginalAmount = g.Sum(p => p.OriginalAmount),
                IsCr = true,
            }));

            // Production WIP

            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

            if (creditTotal != debitTotal)
                throw new Exception("Unbalanced Ledger.");

            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = prodOrder.CompanyId;
                li.Date = DateTime.Now;
                li.CreationDate = DateTime.Now;
                li.CurrencyId = baseCurrencyId;
                li.ExchangeRate = 1;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
                li.LinkTxnId = prodOrder.ProductionOrderId;
                li.LinkTxnDocNumber = prodOrder.DocNumber;
                li.LinkTxnDocType = (byte)Module.DocumentType.CompoundProductionOrder;
                li.ModifiedUserId = prodOrder.ModifiedUserId;
                li.Notes = prodOrder.Barcode;
            });
        }

        public async Task ConfirmAsync(ProductionOrder productionOrder)
        {
            await _productionOrdersRepository.ConfirmAsync(_mapper.Map<Model.ProductionOrder>(productionOrder));
        }

        public async Task UpdateBarcodePrintDateAsync(int id)
        {
            await _productionOrdersRepository.UpdateBarcodePrintDateAsync(id);
        }

        public async Task ScrapProductionOrderAsync(ProductionOrderLine productionOrderLine)
        {
            await _productionOrdersRepository.ScrapProductionOrderAsync(productionOrderLine);
        }

        //For Profile Builder TS
        public async Task DisposeFinishedGoodsAsync(List<int> productionOrderLineIds)
        {
            await _productionOrdersRepository.DisposeFinishedGoodsAsync(productionOrderLineIds);
        }

        //For Profile Builder TS
        public async Task ScrapFinishedGoodsAsync(List<int> productionOrderLineIds)
        {
            await _productionOrdersRepository.ScrapFinishedGoodsAsync(productionOrderLineIds);
        }

        public async Task SaveProductionStockLineAsync(int warehouseId, string barcode)
        {
            await _productionOrdersRepository.SaveProductionStockLineAsync(warehouseId, barcode);
        }

        public async Task DeleteProductionStockLineAsync(int warehouseProductId)
        {
            await _productionOrdersRepository.DeleteProductionStockLineAsync(warehouseProductId);
        }

        public async Task DeleteAsync(int id, int userId)
        {
            var record = await _productionOrdersRepository.FindByIdAsync(id);

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _machineVisualPlanLinesRepository.DeleteAsync(record.RefDocId.Value);
            await _semiFinishedGoodsProductionPlansRepository.DeleteAsync(record.RefDocId.Value);
            await _productionOrdersRepository.DeleteByRefDocumentIdAsync(record.RefDocId.Value, (Module.DocumentType)record.RefDocTypeEnum);
            transactionScope.Complete();
        }
    }
}
