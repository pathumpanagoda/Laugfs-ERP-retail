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
    public class ExchangeOrderLineService : IExchangeOrderLineService
    {
        private readonly IExchangeOrderLineRepository _exchangeOrderLineRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IWarehouseProductsRepository _warehouseProductRepository;

        private readonly IMapper _mapper;

        public ExchangeOrderLineService(IWarehouseProductsRepository warehouseProductsRepository, IExchangeOrderLineRepository exchangeOrderLineRepository
                                           , IPurchaseOrderLinesRepository purchaseOrderLinesRepository, IMapper mapper)
        {
            _exchangeOrderLineRepository = exchangeOrderLineRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _warehouseProductRepository = warehouseProductsRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ExchangeOrderLine>> GetByHeaderIdAsync(int companyId, int exchangeOrderId)
        {
            IEnumerable<ExchangeOrderLine> dataItems = _mapper.Map<IEnumerable<ExchangeOrderLine>>(await _exchangeOrderLineRepository.GetByHeaderIdAsync(exchangeOrderId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetByProductIdsAsync(dataItems.Select(eol => eol.ProductId));
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(dataItems.Select(ol => ol.ProductId));

            dataItems.ToList().ForEach(ol =>
            {
                ol.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.OnHandQuantity) ?? default;
                ol.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.AllocatedQuantity) ?? default;
                ol.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == ol.ProductId).Sum(pol => pol.Quantity) ?? default;
                ol.UnitCost = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).FirstOrDefault()?.UnitCost;
            });

            return dataItems;
        }
    }
}
