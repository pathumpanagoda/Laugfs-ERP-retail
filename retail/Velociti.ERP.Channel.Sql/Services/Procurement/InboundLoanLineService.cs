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
    public class InboundLoanLineService : IInboundLoanLineService
    {
        private readonly IMapper mapper;
        private readonly IWarehouseProductsRepository warehouseProductsRepository;
        private readonly IInboundLoanLineRepository inboundLoanLineRepository;
        private readonly IPurchaseOrderLinesRepository purchaseOrderLinesRepository;

        public InboundLoanLineService(IMapper mapper, IWarehouseProductsRepository warehouseProductsRepository
            , IInboundLoanLineRepository inboundLoanLineRepository
            , IPurchaseOrderLinesRepository purchaseOrderLinesRepository)
        {
            this.mapper = mapper;
            this.warehouseProductsRepository = warehouseProductsRepository;
            this.inboundLoanLineRepository = inboundLoanLineRepository;
            this.purchaseOrderLinesRepository = purchaseOrderLinesRepository;
        }
        public async Task<IEnumerable<LoanOrderLine>> GetByHeaderIdAsync(int companyId, int inboundLoanOrderId)
        {
            IEnumerable<LoanOrderLine> dataItems = this.mapper.Map<IEnumerable<LoanOrderLine>>(await this.inboundLoanLineRepository.GetByHeaderIdAsync(inboundLoanOrderId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await this.warehouseProductsRepository.GetAllAsync(companyId);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await this.purchaseOrderLinesRepository.FindByProductIds(dataItems.Select(ol => ol.ProductId));

            dataItems.ToList().ForEach(ol => 
            {
                ol.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.OnHandQuantity) ?? default;
                ol.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.AllocatedQuantity) ?? default;
                ol.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == ol.ProductId).Sum(pol => pol.Quantity) ?? default;
                //ol.UnitCost = warehouseProducts.FirstOrDefault()?.UnitCost;
            });

            return dataItems;
        }
    }
}
