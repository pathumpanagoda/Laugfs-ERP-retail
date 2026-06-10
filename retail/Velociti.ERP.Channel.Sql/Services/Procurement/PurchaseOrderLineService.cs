using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseOrderLineService : IPurchaseOrderLineService
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IQuotationRepository _quotationRepository;
        private readonly IPurchaseRequisitionNoteLinesRepository _purchaseRequisitionNoteLinesRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IGoodsReceivedNoteLinesRepository _goodsReceivedNoteLinesRepository;
        private readonly IMapper _mapper;

        public PurchaseOrderLineService(IPurchaseOrderRepository purchaseOrderRepository
            , IPurchaseOrderLinesRepository purchaseOrderLinesRepository
            , IWarehouseProductService warehouseProductService
            , IQuotationRepository quotationRepository
            , IPurchaseRequisitionNoteLinesRepository purchaseRequisitionNoteLinesRepository
            , IGoodsReceivedNoteLinesRepository goodsReceivedNoteLinesRepository
            , IMapper mapper)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _warehouseProductService = warehouseProductService;
            _quotationRepository = quotationRepository;
            _purchaseRequisitionNoteLinesRepository = purchaseRequisitionNoteLinesRepository;
            _goodsReceivedNoteLinesRepository = goodsReceivedNoteLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseOrderLine>> GetAsync(int purchaseOrderId, int companyId)
        {
            string refDocNumber = String.Empty;
            var purchaseOrder = await _purchaseOrderRepository.FindByIdAsync(purchaseOrderId);
            if(purchaseOrder.QuotationId.HasValue)
            {
                var quotation = await _quotationRepository.FindByIdAsync(purchaseOrder.QuotationId.Value);
                refDocNumber = quotation.DocNumber;
            }

            var grnLines = await _goodsReceivedNoteLinesRepository.GetByPurchaseOrderIdAsync(purchaseOrderId);

            IEnumerable<Model.PurchaseOrderLine> items = await _purchaseOrderLinesRepository.GetAsync(purchaseOrderId);
            IEnumerable<PurchaseOrderLine> dataItems = _mapper.Map<IEnumerable<PurchaseOrderLine>>(items);
            foreach(var line in dataItems)
            {
                if(String.IsNullOrEmpty(refDocNumber) && line.PurchaseRequisitionNoteLineId.HasValue)
                {
                    var prnLine = await _purchaseRequisitionNoteLinesRepository.FindByIdAsync(line.PurchaseRequisitionNoteLineId.Value);
                    refDocNumber = prnLine.PurchaseRequisitionNote.DocNumber;
                }

                var stockDetails = await _warehouseProductService.GetProductQuantity(companyId, line.ProductId.Value);

                var lastPurchasedetails = await _purchaseOrderLinesRepository.GetLastPurchaseDetailsByProductAsync(line.ProductId.Value);

                line.RefDocNumber = refDocNumber;
                line.AllocatedQuantity = stockDetails.AllocatedQuantity;
                line.OnHandQuantity = Convert.ToInt32(stockDetails.OnHandQuantity);
                line.OnShipmentQuantity = stockDetails.OnShipmentQuantity;
                line.BalanceQuantity = line.OnHandQuantity - line.AllocatedQuantity;
                line.RegistrationName = stockDetails.RegistrationName;
                line.LastPurchasePrice = lastPurchasedetails != null ? lastPurchasedetails.Price : null;
                line.QCPassedQuantity = grnLines.Where(p => p.ProductId == line.ProductId).Sum(p => p.QcpassedQuantity);
            }

            return dataItems;
        }

        public async Task SaveAsync(PurchaseOrderLine purchaseOrderLine)
        {
            var dataItem = _mapper.Map<Model.PurchaseOrderLine>(purchaseOrderLine);
            await _purchaseOrderLinesRepository.SaveAsync(dataItem);
        }

        public async Task DeleteAsync(int id)
        {
            await _purchaseOrderLinesRepository.DeleteAsync(id);
        }

        public async Task<PurchaseOrderLine> GetLastPurchaseDetailsByProduct(int productId)
        {
            Model.PurchaseOrderLine purchaseOrderLine = await _purchaseOrderLinesRepository.GetLastPurchaseDetailsByProductAsync(productId);

            return _mapper.Map<PurchaseOrderLine>(purchaseOrderLine);
        }
    }
}
