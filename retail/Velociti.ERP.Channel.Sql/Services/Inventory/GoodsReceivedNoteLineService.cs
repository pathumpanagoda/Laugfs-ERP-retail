using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using System.Linq;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class GoodsReceivedNoteLineService : IGoodsReceivedNoteLineService
    {
        private readonly IGoodsReceivedNoteLinesRepository _goodsReceivedNoteLinesRepository;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;  
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IMapper _mapper;

        public GoodsReceivedNoteLineService(IGoodsReceivedNoteLinesRepository goodsReceivedNoteLinesRepository 
            , IGoodsReceivedNotesRepository goodsReceivedNotesRepository
            , IPurchaseOrderLinesRepository purchaseOrderLinesRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IMapper mapper)
        {
            _goodsReceivedNoteLinesRepository = goodsReceivedNoteLinesRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GoodsReceiveNoteLine>> GetAsync(int grnId, int companyId)
        {
            var items = await _goodsReceivedNoteLinesRepository.GetAsync(grnId);
            var warehouseProducts = await _warehouseProductsRepository.GetAllAsync(companyId);
            var grn = await _goodsReceivedNotesRepository.FindByIdAsync(grnId);
            var grnLines = await _goodsReceivedNoteLinesRepository.GetSubmittedGoodsReceiveNoteLinesByPurchaseOrderIdAsync(grn.PurchaseOrderId);
            var isDisableTaxGroup = false;

            var dataItems = _mapper.Map<IEnumerable<GoodsReceiveNoteLine>>(items);

            foreach (var line in dataItems)
            {
                if (grn.RefDocNumber != null)
                {
                    if (grn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SalesReturn
                        || grn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                        || grn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.OutboundSubContractOrder)
                    {
                        isDisableTaxGroup = true;
                    }
                }

                if (line.TaxGroupId.HasValue && line.TaxValue == default && line.NetValue.HasValue)

                line.IsDisableTaxGroup = isDisableTaxGroup;
                line.AllocatedQuantity = warehouseProducts.Where(p => p.ProductId == line.ProductId).Sum(p => Convert.ToInt64(p.AllocatedQuantity ?? 0));
                line.OnHandQuantity = warehouseProducts.Where(p => p.ProductId == line.ProductId).Sum(p => Convert.ToInt64(p.OnHandQuantity ?? 0));
                line.TotalReceivedQuantity = grnLines.Where(p => p.ProductId == line.ProductId).Sum(p => p.ReceivedQuantity ?? 0);

                if(line.DocUnitOfMeasureId.HasValue)
                {
                    var reqProductUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);
                    line.OnHandQuantity = line.OnHandQuantity / reqProductUOM.Conversion;
                }
                
            }

            return dataItems;
        }

        public async Task UpdateAsync(GoodsReceiveNoteLine goodsReceiveNoteLine)
        {
            await _goodsReceivedNoteLinesRepository.UpdateAsync(_mapper.Map<Model.GoodsReceiveNoteLine>(goodsReceiveNoteLine));
        }

        public async Task DeleteAsync(int id)
        {
            await _goodsReceivedNoteLinesRepository.DeleteAsync(id);
        }
    }
}
