using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ShipmentCostService : IShipmentCostService
    {
        private readonly IMapper _mapper;
        private readonly IShipmentCostRepository _shipmentCostRepository;
        private readonly IShipmentCostLineRepository _shipmentCostLineRepository;
        private readonly ICostingWarehouseRepository _costingWarehouseRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IGoodsDispatchNoteRepository _goodsDispatchNoteRepository;
        private readonly IAppSettingsRepository _appSettingsRepository;

        public ShipmentCostService(IMapper mapper
                                  , IShipmentCostRepository shipmentCostRepository
                                  , IShipmentCostLineRepository shipmentCostLineRepository
                                  , ICostingWarehouseRepository costingWarehouseRepository
                                  , IWarehouseProductsRepository warehouseProductsRepository
                                  , IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                  , IAuditLogRepository auditLogRepository
                                  , IPurchaseOrderLinesRepository purchaseOrderLinesRepository
                                  , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
                                  , IGoodsDispatchNoteRepository goodsDispatchNoteRepository
                                  , IAppSettingsRepository appSettingsRepository)
        {
            _mapper = mapper;
            _shipmentCostRepository = shipmentCostRepository;
            _shipmentCostLineRepository = shipmentCostLineRepository;
            _costingWarehouseRepository = costingWarehouseRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _auditLogRepository = auditLogRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _goodsDispatchNoteRepository = goodsDispatchNoteRepository;
            _appSettingsRepository = appSettingsRepository;
        }

        public async Task<ShipmentCost> GetByIdAsync(int shipmentCostId)
        {
            var shipmentCost = _mapper.Map<ShipmentCost>(await _shipmentCostRepository.GetByIdAsync(shipmentCostId));
            if (shipmentCost != null && shipmentCost.CostingWarehous.Count() != 0)
            {
                foreach (var item in shipmentCost.CostingWarehous)
                {

                }
            }

            return shipmentCost;
        }

        public async Task<IEnumerable<ShipmentCost>> GetAllAsync(int companyId, int userId, DateTime start, DateTime end)
        {
            return _mapper.Map<IEnumerable<ShipmentCost>>(await _shipmentCostRepository.GetAllAsync(companyId, userId, start, end));
        }

        public async Task SaveAsync(ShipmentCost shipmentCost)
        {
            if (shipmentCost.CostingWarehous.Count() == 0)
                throw new Exception("Cannot save without lines.");

            if ((shipmentCost.ApportionmentEnum == (byte)ShipmentCost.Apportionment.ManualPercentageBased
                || shipmentCost.ApportionmentEnum == (byte)ShipmentCost.Apportionment.ManualValueBased) && shipmentCost.TotalAllocatedCharges > 0)
            {
                decimal apportionedValueTotal = shipmentCost.CostingWarehous.Sum(wh => wh.ApportionedValue ?? 0);

                if (shipmentCost.TotalAllocatedCharges != apportionedValueTotal)
                    throw new Exception("Apportioned value total should be equal to the total allocated charges.");
            }

            var shipmentCostModel = _mapper.Map<Model.ShipmentCost>(shipmentCost);

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _shipmentCostRepository.SaveAsync(shipmentCostModel);
            await _costingWarehouseRepository.UpdateRangeAsync(shipmentCostModel.CostingWarehous, shipmentCost.ModifiedUserId);

            await _auditLogRepository.SaveAsync(shipmentCost.DocNumber
                                              , Module.DocumentType.ShipmentCosting
                                              , Domain.Entities.Common.AuditLog.UPDATE
                                              , shipmentCost.CompanyId.Value
                                              , shipmentCost.ModifiedUserId.Value);

            transactionScope.Complete();
        }

        public async Task CancelAsync(ShipmentCost shipmentCost)
        {
            await _shipmentCostRepository.CancelAsync(_mapper.Map<Model.ShipmentCost>(shipmentCost));

            await _auditLogRepository.SaveAsync(shipmentCost.DocNumber
                                              , Module.DocumentType.ShipmentCosting
                                              , Domain.Entities.Common.AuditLog.CANCEL
                                              , shipmentCost.CompanyId.Value
                                              , shipmentCost.ModifiedUserId.Value);
        }

        public async Task SubmitAsync(ShipmentCost shipmentCost)
        {
            IEnumerable<Model.CostingWarehous> costingWarehouses = await _costingWarehouseRepository.GetByHeaderAsync(shipmentCost.ShipmentCostId);
            List<Model.GoodsReceiveNoteLine> goodsReceiveNoteLines = costingWarehouses.Select(wh => wh.GoodsReceiveNoteLine).ToList();
            Model.ShipmentCost shipmentCostInDb = await _shipmentCostRepository.GetByIdWithLinesAsync(shipmentCost.ShipmentCostId);
            var appSettings = await _appSettingsRepository.GetAllAsync(shipmentCostInDb.CompanyId.Value);

            if (shipmentCostInDb.StatusEnum == (byte)ShipmentCost.Status.Submitted)
                throw new Exception("Already submitted.");

            var goodsReceiveNoteLineDetails = new List<Model.GoodsReceiveNoteLineDetail>();
            var warehouseProductsToSave = new List<Model.WarehouseProduct>();
            var warehouseIds = new List<int?>();
            var productIds = new List<int?>();
            int grnId = goodsReceiveNoteLines.First().GoodsReceiveNoteId.Value;
            var goodsReceiveNote = await _goodsReceivedNotesRepository.FindByIdAsync(grnId);
            byte? refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;
            bool isZeroCost = false;
            if (refDocTypeEnum == (byte)Module.DocumentType.SalesReturn)
            {

            }

            var costingLines = shipmentCostInDb.ShipmentCostLines;
            if (costingLines.Count() == 0)
                throw new Exception("Cannot submit without costing lines.");
            if (costingWarehouses.Count() == 0)
                throw new Exception("Cannot submit without allocation lines.");

            if (shipmentCost.ApportionmentEnum == (byte)ShipmentCost.Apportionment.ManualPercentageBased
                || shipmentCost.ApportionmentEnum == (byte)ShipmentCost.Apportionment.ManualValueBased)
            {
                if (shipmentCost.TotalAllocatedCharges > 0)
                {
                    decimal apportionedValueTotal = costingWarehouses.Sum(wh => wh.ApportionedValue ?? 0);

                    if (shipmentCost.TotalAllocatedCharges != apportionedValueTotal)
                        throw new Exception("Apportioned value total should be equal to the total allocated charges.");
                }
            }


            goodsReceiveNoteLines.ForEach(li =>
            {
                goodsReceiveNoteLineDetails.AddRange(li.GoodsReceiveNoteLineDetails);
                warehouseIds.AddRange(li.GoodsReceiveNoteLineDetails.Select(ld => ld.WarehouseId));
                productIds.Add(li.ProductId);
            });

            var warehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(productIds, warehouseIds);

            foreach (var ld in goodsReceiveNoteLineDetails)
            {
                Model.CostingWarehous costingWarehouse = costingWarehouses.First(wh => wh.GoodsReceiveNoteLineId == ld.GoodsReceiveNoteLineId);
                Model.GoodsReceiveNoteLine grnLine = costingWarehouse.GoodsReceiveNoteLine;
                Model.Product product = costingWarehouse.Product;

                var productUOM = await _productUnitOfMeasuresRepository.GetAsync(grnLine.ProductId.Value, (int)(grnLine.DocUnitOfMeasureId ?? grnLine.BaseUnitOfMeasureId));

                decimal cost = Convert.ToDecimal(Math.Round(((double)grnLine.NetValue / (double)grnLine.QcpassedQuantity), 2));
                decimal newCost = Convert.ToDecimal(Math.Round(((double)costingWarehouse.FinalValue / (double)grnLine.QcpassedQuantity), 2));

                cost = Math.Round(cost / productUOM.Conversion.Value, 2);
                newCost = Math.Round(newCost / productUOM.Conversion.Value, 2);

                if (isZeroCost)
                    newCost = 0;

                long? quantity = Convert.ToInt64(costingWarehouse.Quantity * (productUOM.Conversion ?? 0));
                if (quantity <= 0)
                    throw new Exception("Invalid Qty");

                if (shipmentCost.AssetTypeEnum.HasValue && shipmentCost.AssetTypeEnum != (byte)PurchaseOrder.AssetType.NA) //fixed asset GRN logic
                {
                    var poLine = _purchaseOrderLinesRepository.GetByGoodsReceivedNoteLineIdAsync(grnLine.GoodsReceiveNoteLineId);
                    if (poLine == null)
                        throw new Exception("Fixed asset PO line not found");

                    int? fixedAssetGroupId = shipmentCost.AssetTypeEnum == (byte)PurchaseOrder.AssetType.AssetPurchase ? poLine.FixedAssetGroupId
                                                                                                                       : poLine.FixedAsset?.AssetGroupId;

                    if (poLine.IsIndividualRegistryMech.HasValue && poLine.IsIndividualRegistryMech.Value)
                    {
                        for (int i = 1; i <= quantity; i++)
                        {
                            var fixedAsset = new Model.FixedAsset
                            {
                                CompanyId = shipmentCost.CompanyId.Value,
                                FixedAssetName = product.ProductDescription,
                                AssetGroupId = fixedAssetGroupId,
                                Quantity = 1,
                                PerUnitCost = newCost
                            };

                        }
                    }
                    else
                    {
                        var fixedAsset = new Model.FixedAsset
                        {
                            CompanyId = shipmentCost.CompanyId.Value,
                            FixedAssetName = product.ProductDescription,
                            AssetGroupId = fixedAssetGroupId,
                            Quantity = quantity,
                            PerUnitCost = newCost
                        };

                    }
                }
                else
                {
                    var filteredWarehouseProducts = warehouseProducts.Where(wp => wp.WarehouseId == ld.WarehouseId
                                                                           && wp.ProductId == grnLine.ProductId
                                                                           && wp.UnitCost == newCost
                                                                           && wp.UnitOfMeasureId == grnLine.BaseUnitOfMeasureId);

                    if (product.NatureEnum == (byte)Product.Nature.Batch)
                        filteredWarehouseProducts = filteredWarehouseProducts.Where(wp => wp.BatchNumber == ld.BatchNumber);
                    else if (product.NatureEnum == (byte)Product.Nature.Serial)
                    {
                        var duplicateSerialStock = warehouseProducts.Where(p => p.CompanyId == shipmentCost.CompanyId && p.SerialNumber == ld.SerialNumber);
                        if (duplicateSerialStock.Count() > 0)
                            throw new Exception("Serial number already used in stock - " + ld.SerialNumber);
                    }

                    var whProduct = filteredWarehouseProducts.SingleOrDefault();


                    if (whProduct != null)
                    {
                        whProduct.OnHandQuantity += quantity;
                        whProduct.PhysicalQuantity += quantity;
                        whProduct.UnitCost = newCost;
                        whProduct.ModifiedUserId = shipmentCost.ModifiedUserId;
                    }
                    else
                    {
                        whProduct = new Model.WarehouseProduct
                        {
                            WarehouseId = ld.WarehouseId.Value,
                            CompanyId = shipmentCost.CompanyId,
                            ProductId = grnLine.ProductId.Value,
                            LotNumber = ld.LotNumber,
                            BatchNumber = ld.BatchNumber,
                            SerialNumber = ld.SerialNumber,
                            UnitCost = newCost,
                            UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
                            AllocatedQuantity = 0,
                            OnHandQuantity = quantity,
                            PhysicalQuantity = quantity,
                            WarrantyDate = ld.WarrantyDate,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = shipmentCost.ModifiedUserId
                        };
                    }

                    if (whProduct.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    warehouseProductsToSave.Add(whProduct);
                }
            }

            var generalLedgerLines = await GetGeneralLedgerLines(goodsReceiveNote, shipmentCostInDb, shipmentCost.ModifiedUserId, isZeroCost);

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _warehouseProductsRepository.UpdateRangeAsync(warehouseProductsToSave);

            goodsReceiveNote.ModifiedUserId = shipmentCost.ModifiedUserId;
            await _goodsReceivedNotesRepository.CompleteAsync(goodsReceiveNote);

            if (generalLedgerLines.Count() > 0)
            {
                foreach (var li in generalLedgerLines)
                {
                    li.DepartmentId = shipmentCostInDb.DepartmentId;
                    li.Notes = shipmentCostInDb.ReferenceNumber;
                }

            }


            await _shipmentCostRepository.SubmitAsync(_mapper.Map<Model.ShipmentCost>(shipmentCost));

            await _auditLogRepository.SaveAsync(shipmentCost.DocNumber
                                               , Module.DocumentType.ShipmentCosting
                                               , Domain.Entities.Common.AuditLog.SUBMIT
                                               , shipmentCost.CompanyId.Value
                                               , shipmentCost.ModifiedUserId.Value);

            transactionScope.Complete();
        }

        public async Task ReverseAsync(int id, int modifiedUserId)
        {
            await _shipmentCostRepository.ReverseAsync(id, modifiedUserId);
        }
        public async Task<int> ConvertShipmentCostLinesToPaymentAdviceAsync(ShipmentCostLinesToConvert shipmentCostLinesToConvert)
        {
            IEnumerable<Model.ShipmentCostLine> shipmentCostLines = await _shipmentCostLineRepository.GetByShipmentCostLineIds(shipmentCostLinesToConvert.ShipmentCostLineIds);
            Model.ShipmentCostLine shipmentCostLine = shipmentCostLines.First();

            var paymentAdvice = new Model.PaymentAdvice
            {
                RefDocNumber = shipmentCostLine.ShipmentCost.DocNumber,
                Amount = shipmentCostLines.Sum(li => li.ChargeValue ?? 0),
                CurrencyId = shipmentCostLine.CurrencyId,
                DocDate = DateTime.Now,
                CreatedUserId = shipmentCostLinesToConvert.ModifiedUserId,
                CompanyId = shipmentCostLinesToConvert.CompanyId,
                CreationDate = DateTime.Now,
                ExchangeRate = shipmentCostLine.ExchangeRate,
                ShipmentCostId = shipmentCostLine.ShipmentCostId,
                ModifiedUserId = shipmentCostLinesToConvert.ModifiedUserId
            };

            shipmentCostLines.ToList().ForEach(item =>
            {
                var paymentAdviceLine = new Model.PaymentAdviceLine
                {
                    Amount = item.ChargeValue,
                    ShipmentCostLineId = item.ShipmentCostLineId,
                    CreationDate = DateTime.Now,
                    CreatedUserId = shipmentCostLinesToConvert.ModifiedUserId
                };

                paymentAdvice.PaymentAdviceLines.Add(paymentAdviceLine);
            });


            return paymentAdvice.PaymentAdviceId;
        }

        private async Task<IEnumerable<Model.GeneralLedgerLine>> GetGeneralLedgerLines(Model.GoodsReceiveNote goodsReceiveNote, Model.ShipmentCost shipmentCost, int? modifiedUserId, bool isZeroCost)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            byte? refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;

            if (refDocTypeEnum == (byte)Module.DocumentType.GoodsDispatchNotes)
            {
                Model.GoodsDispatchNote goodsDispatchNote = await _goodsDispatchNoteRepository.GetGoodsDispatchNoteByDocNumber(goodsReceiveNote.CompanyId.Value
                                                                                                                               , goodsReceiveNote.RefDocNumber);

                if (goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.ExchangeOrder)
                    refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;
            }

            if (refDocTypeEnum == (byte)Module.DocumentType.SalesReturn && isZeroCost)
            {

            }
            else
            {
                
            }
            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = shipmentCost.CompanyId;
                li.CreationDate = DateTime.Now;
                li.Date = shipmentCost.DocDate;
                li.ModifiedUserId = modifiedUserId;
                li.SupplierId = goodsReceiveNote.SupplierId;
                li.CustomerId = goodsReceiveNote.CustomerId;
                li.LinkTxnId = shipmentCost.ShipmentCostId;
                li.LinkTxnDocNumber = shipmentCost.DocNumber;
                li.LinkTxnDocType = (byte)Module.DocumentType.ShipmentCosting;
                li.LinkSourceDocType = refDocTypeEnum;
                li.CurrencyId = 79;
                li.ExchangeRate = 1;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.OriginalAmount = li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
            });

            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount));
            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount));

            if (creditTotal != debitTotal)
                throw new Exception("Unbalanced Ledger.");

            return generalLedgerLines;
        }
    }
}
