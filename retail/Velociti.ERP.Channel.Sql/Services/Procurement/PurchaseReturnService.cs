using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseReturnService : IPurchaseReturnService
    {
        private readonly IMapper _mapper;
        private readonly IPurchaseReturnRepository _purchaseReturnRepository;
        private readonly IPurchaseReturnLineRepository _purchaseReturnLineRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IWarehouseProductsRepository _warehouseProductRepository;
        private readonly IProductRepository _productRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly IGoodsReceivedNoteLinesRepository _goodsReceiveNoteLinesRepository;
        private readonly IGoodsReceiveNoteLineDetailsRepository _goodsReceiveNoteLineDetailsRepository;

        public PurchaseReturnService(IMapper mapper, IPurchaseReturnRepository purchaseReturnRepository, IPurchaseReturnLineRepository purchaseReturnLineRepository
                                     , IPurchaseOrderLinesRepository purchaseOrderLinesRepository, IWarehouseProductsRepository warehouseProductRepository
                                     , IProductRepository productRepository, IDocCodeConfigRepository docCodeConfigRepository, IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                     , IGoodsReceivedNoteLinesRepository goodsReceivedNoteLinesRepository, IGoodsReceiveNoteLineDetailsRepository goodsReceiveNoteLineDetailsRepository)
        {
            _mapper = mapper;
            _purchaseReturnLineRepository = purchaseReturnLineRepository;
            _purchaseReturnRepository = purchaseReturnRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _warehouseProductRepository = warehouseProductRepository;
            _productRepository = productRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _goodsReceiveNoteLinesRepository = goodsReceivedNoteLinesRepository;
            _goodsReceiveNoteLineDetailsRepository = goodsReceiveNoteLineDetailsRepository;
        }

        public async Task<IEnumerable<PurchaseReturn>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            return _mapper.Map<IEnumerable<PurchaseReturn>>(await _purchaseReturnRepository.GetAllAsync(companyId, startDate, endDate));
        }

        public async Task<PurchaseReturn> GetByIdAsync(int purchaseReturnId)
        {
            PurchaseReturn purchaseReturn = _mapper.Map<PurchaseReturn>(await _purchaseReturnRepository.GetByIdAsync(purchaseReturnId));
            purchaseReturn.PurchaseReturnLines = _mapper.Map<IEnumerable<PurchaseReturnLine>>(await _purchaseReturnLineRepository.GetByHeaderIdAsync(purchaseReturnId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetAllAsync(purchaseReturn.CompanyId.Value);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(purchaseReturn.PurchaseReturnLines.Select(ol => ol.ProductId));

            purchaseReturn.PurchaseReturnLines.ToList().ForEach(rl =>
            {
                rl.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == rl.ProductId && wp.WarehouseId == rl.WarehouseId).Sum(wp => wp.OnHandQuantity) ?? default;
                rl.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == rl.ProductId && wp.WarehouseId == rl.WarehouseId).Sum(wp => wp.AllocatedQuantity) ?? default;
                rl.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == rl.ProductId).Sum(pol => pol.Quantity) ?? default;
            });

            return purchaseReturn;
        }

        public async Task SaveAsync(PurchaseReturn purchaseReturn)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.PurchaseReturn mappedPurchaseReturn = _mapper.Map<Model.PurchaseReturn>(purchaseReturn);

            mappedPurchaseReturn.GrossValue = mappedPurchaseReturn.PurchaseReturnLines.Sum(rl => (decimal)rl.NetValue);
            mappedPurchaseReturn.NetValue = mappedPurchaseReturn.GrossValue - ((decimal)mappedPurchaseReturn.SupplierDiscount + (decimal)mappedPurchaseReturn.AdditionalCharges);

            if (purchaseReturn.PurchaseReturnId == default)
            {
                mappedPurchaseReturn.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.PurchaseReturn, purchaseReturn.CompanyId.Value);
                mappedPurchaseReturn.CreationDate = DateTime.Now;
                mappedPurchaseReturn.StatusEnum = (byte)PurchaseReturn.Status.New;
            }
            else
            {
                Model.PurchaseReturn purchaseReturnModel = await _purchaseReturnRepository.GetByIdAsync(purchaseReturn.PurchaseReturnId);
                IEnumerable<Model.PurchaseReturnLine> purchaseReturnLines = await _purchaseReturnLineRepository.GetByHeaderIdAsync(purchaseReturn.PurchaseReturnId);
                IEnumerable<int> currentLineIds = purchaseReturn.PurchaseReturnLines.Where(rl => rl.PurchaseReturnLineId != default).Select(rl => rl.PurchaseReturnLineId);

                IEnumerable<Model.PurchaseReturnLine> linesToRemove = purchaseReturnLines.Where(rl => !currentLineIds.Contains(rl.PurchaseReturnLineId));
                IEnumerable<Model.PurchaseReturnLine> linesToAdd = mappedPurchaseReturn.PurchaseReturnLines.Where(rl => rl.PurchaseReturnLineId == default);

                await _purchaseReturnLineRepository.RemoveRangeAsync(linesToRemove.Select(rl => rl.PurchaseReturnLineId));

                await _purchaseReturnLineRepository.AddRangeAsync(linesToAdd);
            }

            await _purchaseReturnRepository.SaveAsync(mappedPurchaseReturn);

            transactionScope.Complete();
        }

        public async Task ReverseAsync(PurchaseReturn purchaseReturn)
        {
            await _purchaseReturnRepository.ReverseAsync(purchaseReturn.PurchaseReturnId, purchaseReturn.ModifiedUserId);
        }

        public async Task SubmitAsync(PurchaseReturn purchaseReturn)
        {
            await _purchaseReturnRepository.SubmitAsync(purchaseReturn.PurchaseReturnId, purchaseReturn.ModifiedUserId);
        }

        public async Task CancelAsync(PurchaseReturn purchaseReturn)
        {
            await _purchaseReturnRepository.CancelAsync(purchaseReturn.PurchaseReturnId, purchaseReturn.ModifiedUserId);
        }

        public async Task<PurchaseReturn> GetByGRNIdAsync(int grnId, int companyId)
        {
            Model.GoodsReceiveNote goodsReceiveNote = await _goodsReceivedNotesRepository.FindByIdAsync(grnId);

            IEnumerable<PurchaseReturnLine> purchaseReturnLines = await GetPurchaseReturnLines(grnId, companyId);

            return new PurchaseReturn
            {
                CurrencyId = goodsReceiveNote.CurrencyId,
                ExchangeRate = goodsReceiveNote.ExchangeRate,
                SupplierId = goodsReceiveNote.SupplierId,
                SupplierDiscount = goodsReceiveNote.DocDiscValue,
                GrossValue = goodsReceiveNote.GrossValueTotal,
                LineDiscTotal = goodsReceiveNote.LineDiscTotal,
                NetValue = goodsReceiveNote.NetValue,
                PurchaseReturnLines = purchaseReturnLines
            };
        }

        private async Task<IEnumerable<PurchaseReturnLine>> GetPurchaseReturnLines(int grnId, int companyId)
        {
            var purchaseReturnLines = new List<PurchaseReturnLine>();

            IEnumerable<Model.GoodsReceiveNoteLine> goodsReceiveNoteLines = await _goodsReceiveNoteLinesRepository.GetAsync(grnId);
            IEnumerable<Model.GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails = await _goodsReceiveNoteLineDetailsRepository.GetByLineIds(goodsReceiveNoteLines.Select(l => l.GoodsReceiveNoteLineId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetAllAsync(companyId);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(goodsReceiveNoteLines.Select(ol => ol.ProductId));

            goodsReceiveNoteLines.ToList().ForEach(grnl =>
            {
                var purchaseReturnLine = new PurchaseReturnLine()
                {
                    BaseUOMId = grnl.BaseUnitOfMeasureId,
                    BaseUOMName = grnl.BaseUnitOfMeasure.UnitOfMeasure1,
                    Price = grnl.Price ?? default,
                    ProductId = grnl.ProductId,
                    ProductName = grnl.Product.ProductDescription,
                    ProductCode = grnl.Product.ProductCode,
                    SupplierDiscount = grnl.DiscountValue ?? default,
                    WarehouseId = goodsReceiveNoteLineDetails.FirstOrDefault(ld => ld.GoodsReceiveNoteLineId == grnl.GoodsReceiveNoteLineId)?.WarehouseId
                };

                #region Get quantity that was passed from QC
                decimal quantity = 0;

                goodsReceiveNoteLineDetails.Where(ld => ld.GoodsReceiveNoteLineId == grnl.GoodsReceiveNoteLineId).ToList().ForEach(ld => {
                    IEnumerable<Model.ShipmentQualityControlLine> shipmentQualityControlLines = ld.ShipmentQualityControlLines.Where(sqcl => sqcl.ProductId == grnl.ProductId);

                    quantity += shipmentQualityControlLines.Sum(sqcl => sqcl.Quantity - sqcl.RejectedQuantity ?? 0);
                });

                purchaseReturnLine.Quantity = quantity;
                purchaseReturnLine.GrossValue = quantity * (grnl.Price ?? 0);
                purchaseReturnLine.DiscountValue = purchaseReturnLine.GrossValue * (grnl.DiscountPct ?? 0);
                purchaseReturnLine.NetValue = purchaseReturnLine.GrossValue - purchaseReturnLine.DiscountValue ?? 0;
                #endregion

                IEnumerable<Model.WarehouseProduct> filteredWarehouseProducts = warehouseProducts.Where(wp => wp.ProductId == purchaseReturnLine.ProductId && wp.WarehouseId == purchaseReturnLine.WarehouseId);

                purchaseReturnLine.OnHandQuantity = filteredWarehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default;
                purchaseReturnLine.AllocatedQuantity = filteredWarehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default;
                purchaseReturnLine.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == purchaseReturnLine.ProductId).Sum(pol => pol.Quantity) ?? default;

                purchaseReturnLines.Add(purchaseReturnLine);
            });

            return purchaseReturnLines;
        }
    }
}