using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class SubContractOrderLineService : ISubContractOrderLineService
    {
        private readonly ISubContractOrderLineRepository _subContractOrderLineRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IWarehouseProductsRepository _warehouseProductRepository;

        private readonly IMapper _mapper;

        public SubContractOrderLineService(IWarehouseProductsRepository warehouseProductsRepository, ISubContractOrderLineRepository subContractOrderLineRepository
                                           , IPurchaseOrderLinesRepository purchaseOrderLinesRepository, IMapper mapper)
        {
            _subContractOrderLineRepository = subContractOrderLineRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _warehouseProductRepository = warehouseProductsRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SubContractOrderLine>> GetByHeaderIdAsync(int companyId, int subcontractOrderId)
        {
            IEnumerable<SubContractOrderLine> dataItems = _mapper.Map<IEnumerable<SubContractOrderLine>>(await _subContractOrderLineRepository.GetByHeaderIdAsync(subcontractOrderId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetByProductIdsAsync(dataItems.Select(ol => ol.ProductId));
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(dataItems.Select(ol => ol.ProductId));

            dataItems.ToList().ForEach(ol =>
            {
                ol.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.OnHandQuantity) ?? default;
                ol.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.AllocatedQuantity) ?? default;
                ol.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == ol.ProductId).Sum(pol => pol.Quantity) ?? default;
            });

            return dataItems;
        }
    }
}
