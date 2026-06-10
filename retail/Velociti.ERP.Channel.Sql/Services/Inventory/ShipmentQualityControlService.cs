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
    public class ShipmentQualityControlService : IShipmentQualityControlService
    {
        private readonly IShipmentQualityControlsRepository _shipmentQualityControlsRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IShipmentCostRepository _shipmentCostRepository;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly IShipmentQualityControlReturnsRepository _shipmentQualityControlReturnsRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLineRepository;
        private readonly IGoodsDispatchNoteRepository _goodsDispatchNoteRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IShipmentQualityControlLinesRepository _shipmentQualityControlLinesRepository;
        private readonly IAppSettingsRepository _appSettingsRepository;
        private readonly IMapper _mapper;

        public ShipmentQualityControlService(IShipmentQualityControlsRepository shipmentQualityControlsRepository
                                            , IDocCodeConfigRepository docCodeConfigRepository
                                            , IAuditLogRepository auditLogRepository
                                            , IShipmentCostRepository shipmentCostRepository
                                            , IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                            , IShipmentQualityControlReturnsRepository shipmentQualityControlReturnsRepository
                                            , IPurchaseOrderRepository purchaseOrderRepository
                                            , IPurchaseOrderLinesRepository purchaseOrderLineRepository
                                            , IGoodsDispatchNoteRepository goodsDispatchNoteRepository
                                            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
                                            , IShipmentQualityControlLinesRepository shipmentQualityControlLinesRepository
                                            , IAppSettingsRepository appSettingsRepository
                                            , IMapper mapper)
        {
            _shipmentQualityControlsRepository = shipmentQualityControlsRepository;
            _shipmentQualityControlLinesRepository = shipmentQualityControlLinesRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _shipmentCostRepository = shipmentCostRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _shipmentQualityControlReturnsRepository = shipmentQualityControlReturnsRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseOrderLineRepository = purchaseOrderLineRepository;
            _goodsDispatchNoteRepository = goodsDispatchNoteRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _appSettingsRepository = appSettingsRepository;
            _mapper = mapper;
        }

        public async Task<ShipmentQualityControl> FindByIdAsync(int id)
        {
            var item = await _shipmentQualityControlsRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<ShipmentQualityControl>(item);

            return dataItem;
        }

        public async Task<IEnumerable<ShipmentQualityControl>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _shipmentQualityControlsRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(ShipmentQualityControl shipmentQualityControl)
        {
            foreach (var line in shipmentQualityControl.shipmentQualityControlLines)
            {
                if (line.Quantity < line.RejectedQuantity)
                    throw new Exception("Invalid rejected quantity.");
                if (line.RejectReasonId.HasValue && line.RejectedQuantity == 0)
                    throw new Exception("Invalid rejected quantity.");
                if (!line.RejectReasonId.HasValue && line.RejectedQuantity > 0)
                    throw new Exception("Invalid rejected reason.");
            }

            await _shipmentQualityControlsRepository.SaveAsync(_mapper.Map<Model.ShipmentQualityControl>(shipmentQualityControl));
        }

        public async Task SubmitAsync(int id, int modifiedUserId)
        {
            int baseCurrencyId = 79;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            Model.ShipmentQualityControl shipmentQualityControl = await _shipmentQualityControlsRepository.GetByIdWithLinesAsync(id);
            var appSettings = await _appSettingsRepository.GetAllAsync(shipmentQualityControl.CompanyId.Value);

            bool taxInclusivePricing = false;
            taxInclusivePricing = appSettings.TaxInclusivePricing ?? false;

            if (shipmentQualityControl.StatusEnum == (byte)ShipmentQualityControl.Status.Submitted)
                return;

            shipmentQualityControl.ModifiedUserId = modifiedUserId;

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.GoodsReceiveNote goodsReceiveNote = await _goodsReceivedNotesRepository.GetByIdWithLinesAsync(shipmentQualityControl.GoodsReceiveNoteId.Value);
            byte? refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;
            bool isZeroCost = false;
            if (refDocTypeEnum == (byte)Module.DocumentType.SalesReturn)
            {
            }

            await _shipmentQualityControlsRepository.SubmitAsync(shipmentQualityControl, isZeroCost);


            if (taxInclusivePricing && refDocTypeEnum == (byte)Module.DocumentType.SalesReturn)
                goodsReceiveNote.FinalValue = goodsReceiveNote.GoodsReceiveNoteLines.Sum(li => li.NetValue ?? 0) - (goodsReceiveNote.DocDiscValue ?? 0);
            else
                goodsReceiveNote.FinalValue = goodsReceiveNote.GoodsReceiveNoteLines.Sum(li => li.NetValue ?? 0) + goodsReceiveNote.GoodsReceiveNoteLines.Sum(li => li.TaxValue ?? 0) - (goodsReceiveNote.DocDiscValue ?? 0);


            if (refDocTypeEnum == (byte)Module.DocumentType.GoodsDispatchNotes)
            {
                Model.GoodsDispatchNote goodsDispatchNote = await _goodsDispatchNoteRepository.GetGoodsDispatchNoteByDocNumber(goodsReceiveNote.CompanyId.Value
                                                                                                                              , goodsReceiveNote.RefDocNumber);

                if (goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.ExchangeOrder ||
                    goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.OutboundLoanRequest ||
                    goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.InboundSubContractOrder)
                    refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;
            }

            

            

            

            

            

            

            

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    li.CompanyId = shipmentQualityControl.CompanyId;
                    li.DepartmentId = shipmentQualityControl.DepartmentId;
                    li.CreationDate = DateTime.Now;
                    li.Date = shipmentQualityControl.DocDate;
                    li.ModifiedUserId = modifiedUserId;
                    li.SupplierId = shipmentQualityControl.SupplierId;
                    li.CustomerId = shipmentQualityControl.CustomerId;
                    li.LinkTxnId = shipmentQualityControl.ShipmentQualityControlId;
                    li.LinkTxnDocNumber = shipmentQualityControl.DocNumber;
                    li.LinkTxnDocType = (byte)Module.DocumentType.ShipmentQC;
                    li.LinkSourceDocType = refDocTypeEnum;
                    li.CurrencyId = goodsReceiveNote.CurrencyId;
                    li.ExchangeRate = goodsReceiveNote.ExchangeRate;
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    //li.OriginalAmountInDocCurrency = Math.Round(li.OriginalAmount, 2);
                    li.OriginalAmount = goodsReceiveNote.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (goodsReceiveNote.ExchangeRate ?? 0)) : li.OriginalAmount;
                    //li.OriginalAmount = goodsReceiveNote.CurrencyId != baseCurrencyId ? Math.Round((li.OriginalAmount * (goodsReceiveNote.ExchangeRate ?? 0)), 2) : Math.Round(li.OriginalAmount, 2);
                    li.BalanceAmount = li.OriginalAmount;
                    //li.BalanceAmount = Math.Round(li.OriginalAmount, 2); 
                });

                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                //decimal creditTotal = generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount);
                //decimal debitTotal = generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount);

                if (creditTotal != debitTotal)
                {
                    throw new Exception("Unbalanced Ledger.");
                }
                    
            }

            transactionScope.Complete();

            await _shipmentQualityControlReturnsRepository.GenerateAsync(id, modifiedUserId);
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            await _shipmentQualityControlsRepository.CancelAsync(id, modifiedUserId);
        }

        public async Task ReverseAsync(int id, int modifiedUserId)
        {
            await _shipmentQualityControlsRepository.ReverseAsync(id, modifiedUserId);
        }

        public async Task<int> SubmitForCostingAsync(int id, int modifiedUserId)
        {
            int baseCurrencyId = 79; // LKR
            byte? refDocTypeEnum = null;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var shipmentCost = new Model.ShipmentCost();
            var costingWarehouses = new List<Model.CostingWarehous>();

           // await _goodsReceivedNotesRepository.UpdateGRNValuesByShipmentCostingAsync(id, modifiedUserId);
            
            await _shipmentQualityControlReturnsRepository.GenerateAsync(id, modifiedUserId);

            Model.ShipmentQualityControl shipmentQualityControl = await _shipmentQualityControlsRepository.GetByIdToConvertAsync(id);
            var appSettings = await _appSettingsRepository.GetAllAsync(shipmentQualityControl.CompanyId.Value);

            if (shipmentQualityControl.StatusEnum == (byte)ShipmentQualityControl.Status.SubmittedForCosting)
                return (await _shipmentCostRepository.GetByShipmentQualityControlIdAsync(shipmentQualityControl.ShipmentQualityControlId)).ShipmentCostId;

            Model.GoodsReceiveNote goodsReceiveNote = await _goodsReceivedNotesRepository.GetByIdWithLinesAsync(shipmentQualityControl.GoodsReceiveNoteId.Value);
            refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;

            if (refDocTypeEnum == (byte)Module.DocumentType.GoodsDispatchNotes)
            {
                Model.GoodsDispatchNote goodsDispatchNote = await _goodsDispatchNoteRepository.GetGoodsDispatchNoteByDocNumber(goodsReceiveNote.CompanyId.Value
                                                                                                                              , goodsReceiveNote.RefDocNumber);

                if (goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.ExchangeOrder)
                    refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;
            }
            bool isZeroCost = false;
            if (refDocTypeEnum == (byte)Module.DocumentType.SalesReturn)
            {

            }
            await _goodsReceivedNotesRepository.UpdateGRNValuesByShipmentCostingAsync(id, modifiedUserId, isZeroCost);


            IEnumerable<Model.GoodsReceiveNoteLine> goodsReceiveNoteLines = goodsReceiveNote.GoodsReceiveNoteLines;

            var productLines = shipmentQualityControl.ShipmentQualityControlLines.GroupBy(l => new { ProductId = l.ProductId, DocUnitOfMeasureId = l.DocUnitOfMeasureId }).Select(l => new
            {
                ProductId = l.Key.ProductId,
                DocUnitOfMeasureId = l.Key.DocUnitOfMeasureId,
                Quantity = l.Sum(li => (li.Quantity ?? 0) - (li.RejectedQuantity ?? 0))
            });

            shipmentCost.FinalValue = 0;
            foreach (var pl in productLines)
            {
                Model.GoodsReceiveNoteLine goodsReceiveNoteLine = goodsReceiveNoteLines.Single(l => l.ProductId == pl.ProductId);

                //var productUOM = await _productUnitOfMeasuresRepository.GetAsync(pl.ProductId.Value, pl.DocUnitOfMeasureId.Value);

               // int qty = Convert.ToInt32(pl.Quantity * (productUOM.Conversion ?? 0));

                var costingWarehouse = new Model.CostingWarehous
                {
                    ProductId = pl.ProductId,
                    GoodsReceiveNoteLineId = goodsReceiveNoteLine.GoodsReceiveNoteLineId,
                    Quantity = pl.Quantity,
                    CreatedUserId = modifiedUserId,
                    ModifiedUserId = modifiedUserId,
                    UnitPrice = goodsReceiveNoteLine.Price * (goodsReceiveNote.ExchangeRate ?? 1),
                    DiscountPct = goodsReceiveNoteLine.DiscountPct,
                    TaxGroupId = goodsReceiveNoteLine.TaxGroupId,
                    DiscountValue = goodsReceiveNoteLine.DiscountValue * (goodsReceiveNote.ExchangeRate ?? 1),
                    GrossValue = goodsReceiveNoteLine.GrossValue * (goodsReceiveNote.ExchangeRate ?? 1),
                    NetValue = goodsReceiveNoteLine.NetValue * (goodsReceiveNote.ExchangeRate ?? 1),
                    TaxValue = (goodsReceiveNoteLine.TaxValue ?? 0) * (goodsReceiveNote.ExchangeRate ?? 1),
                    ApportionedValue = 0,
                    CreationDate = DateTime.Now
                };

                //costingWarehouse.GrossValue = costingWarehouse.Quantity * costingWarehouse.UnitPrice ?? 0;
                //decimal discount = goodsReceiveNoteLine.DiscountPct > 0 ? (costingWarehouse.GrossValue * (goodsReceiveNoteLine.DiscountPct / 100)).Value : 0;
                //costingWarehouse.DiscountValue = discount;
                //costingWarehouse.NetValue = costingWarehouse.GrossValue - discount;

                //var taxValue = await _taxGroupService.CalculateTaxValueAsync(costingWarehouse.TaxGroupId, costingWarehouse.NetValue.Value);
                //costingWarehouse.TaxValue = taxValue;
                costingWarehouse.SubTotal = costingWarehouse.NetValue + costingWarehouse.TaxValue;
                costingWarehouse.FinalValue = costingWarehouse.SubTotal;

                costingWarehouses.Add(costingWarehouse);

                shipmentCost.FinalValue += costingWarehouse.FinalValue;
            }

            shipmentCost.CreationDate = DateTime.Now;
            shipmentCost.StatusEnum = (byte)ShipmentCost.Status.New;
            shipmentCost.DocDate = DateTime.Now;
            shipmentCost.CompanyId = shipmentQualityControl.CompanyId;
            shipmentCost.RefDocNumber = shipmentQualityControl.DocNumber;
            shipmentCost.ModifiedUserId = modifiedUserId;
            shipmentCost.CreatedUserId = modifiedUserId;
            shipmentCost.CostingWarehous = costingWarehouses;
            shipmentCost.ShipmentQualityControlId = shipmentQualityControl.ShipmentQualityControlId;
            shipmentCost.AssetTypeEnum = shipmentQualityControl.AssetTypeEnum;

            

            

            

            

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    li.CompanyId = shipmentQualityControl.CompanyId;
                    li.CreationDate = DateTime.Now;
                    li.Date = shipmentQualityControl.DocDate;
                    li.ModifiedUserId = modifiedUserId;
                    li.SupplierId = shipmentQualityControl.SupplierId;
                    li.CustomerId = shipmentQualityControl.CustomerId;
                    li.LinkTxnId = shipmentQualityControl.ShipmentQualityControlId;
                    li.LinkTxnDocNumber = shipmentQualityControl.DocNumber;
                    li.LinkTxnDocType = (byte)Module.DocumentType.ShipmentQC;
                    li.LinkSourceDocType = refDocTypeEnum;
                    li.CurrencyId = goodsReceiveNote.CurrencyId;
                    li.ExchangeRate = goodsReceiveNote.ExchangeRate;
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    li.OriginalAmount = goodsReceiveNote.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (goodsReceiveNote.ExchangeRate ?? 0)) : li.OriginalAmount;
                    li.BalanceAmount = li.OriginalAmount;
                });

                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            shipmentCost.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.ShipmentCosting, shipmentCost.CompanyId.Value);
            await _shipmentCostRepository.SaveAsync(shipmentCost);

            await _shipmentQualityControlsRepository.SubmitForCostingAsync(id, modifiedUserId);

            await _auditLogRepository.SaveAsync(shipmentQualityControl.DocNumber
                                                , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                                                , Domain.Entities.Common.AuditLog.SUBMIT_FOR_COSTING
                                                , shipmentQualityControl.CompanyId.Value
                                                , modifiedUserId);

            await _auditLogRepository.SaveAsync(shipmentCost.DocNumber
                                                , Domain.Entities.Administration.Module.DocumentType.ShipmentCosting
                                                , Domain.Entities.Common.AuditLog.CREATE
                                                , shipmentCost.CompanyId.Value
                                                , modifiedUserId);

            transactionScope.Complete();

            return shipmentCost.ShipmentCostId;
        }

        public async Task ReverseForCostingAsync(int id, int modifiedUserId)
        {
            await _shipmentQualityControlsRepository.ReverseForCostingAsync(id, modifiedUserId);
        }


    }
}
