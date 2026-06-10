using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseRequisitionNoteLineService : IPurchaseRequisitionNoteLineService
    {
        private readonly IPurchaseRequisitionNoteLinesRepository _purchaseRequisitionNoteLinesRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IMapper _mapper;

        public PurchaseRequisitionNoteLineService(IPurchaseRequisitionNoteLinesRepository purchaseRequisitionNoteLinesRepository
            , IWarehouseProductService warehouseProductService
            , IMapper mapper)
        {
            _warehouseProductService = warehouseProductService;
            _purchaseRequisitionNoteLinesRepository = purchaseRequisitionNoteLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseRequisitionNoteLine>> GetAsync(int purchaseRequisitionNoteId)
        {
            IEnumerable<Model.PurchaseRequisitionNoteLine> items = await _purchaseRequisitionNoteLinesRepository.GetAsync(purchaseRequisitionNoteId);
            IEnumerable<PurchaseRequisitionNoteLine> dataItems = _mapper.Map<IEnumerable<PurchaseRequisitionNoteLine>>(items);

            foreach (var row in dataItems)
            {
                //    if (row.ProductId.HasValue)
                //    {
                //        var productQty = await _warehouseProductService.GetProductQuantity(default, row.ProductId.Value);

                //        row.AllocatedQuantity = productQty?.AllocatedQuantity ?? 0;
                //        row.OnHandQuantity = productQty?.OnHandQuantity ?? 0;
                //        row.OnShipmentQuantity = productQty?.OnShipmentQuantity ?? 0;
                //    }
                //    else
                //    {
                //        row.AllocatedQuantity = 0;
                //        row.OnHandQuantity = 0;
                //        row.OnShipmentQuantity = 0;
                //    }

                //    row.StatusName = row.StatusEnum == (byte)PurchaseOrder.Status.ReachedPort ? "Reached Port" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Shipped ? "Shipped" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Closed ? "Closed" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Confirmed ? "Confirmed" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Cancelled ? "Cancelled" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Converted ? "Converted" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Reversed ? "Reversed" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.Submitted ? "Submitted" :
                //                     row.StatusEnum == (byte)PurchaseOrder.Status.New ? "New" : string.Empty;
                //row.AllocatedQuantity = row.Quantity.HasValue ? (long?)row.Quantity.Value : 0;
                row.AllocatedQuantity = !string.IsNullOrWhiteSpace(row.WarrantyPeriod) &&
                        long.TryParse(row.WarrantyPeriod, out var warrantyQuantity)
    ? warrantyQuantity
    : row.Quantity.HasValue
        ? (long?)row.Quantity.Value
        : 0;
                row.OnHandQuantity = row.Quantity.HasValue ? (long?)row.Quantity.Value : 0;
                row.OnShipmentQuantity = 0;
                row.StatusName = "New";
            }

            return dataItems;
        }

        public async Task<IEnumerable<PurchaseRequisitionNoteLine>> GetSubmittedLinesAsync(int companyId)
        {
            IEnumerable<Model.PurchaseRequisitionNoteLine> items = await _purchaseRequisitionNoteLinesRepository.GetSubmittedLinesAsync(companyId);
            IEnumerable<PurchaseRequisitionNoteLine> dataItems = _mapper.Map<IEnumerable<PurchaseRequisitionNoteLine>>(items);

            return dataItems;
        }

        public async Task UpdateClosedDateAsync(List<int> prnlineIds, int userId)
        {
            await _purchaseRequisitionNoteLinesRepository.UpdateClosedDateAsync(prnlineIds, userId);
        }
    }
}
