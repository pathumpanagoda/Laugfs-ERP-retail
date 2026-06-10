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
    public class OutboundLoanLineService : IOutboundLoanLineService
    {
        private readonly IMapper mapper;
        private readonly IWarehouseProductsRepository warehouseProductsRepository;
        private readonly IOutboundLoanLineRepository outBoundLoanLineRepository;

        public OutboundLoanLineService(IMapper mapper, IWarehouseProductsRepository warehouseProductsRepository, IOutboundLoanLineRepository outBoundLoanLineRepository)
        {
            this.mapper = mapper;
            this.warehouseProductsRepository = warehouseProductsRepository;
            this.outBoundLoanLineRepository = outBoundLoanLineRepository;
        }
        public async Task<IEnumerable<LoanOrderLine>> GetByHeaderIdAsync(int companyId, int inboundLoanOrderId)
        {
            IEnumerable<LoanOrderLine> dataItems = this.mapper.Map<IEnumerable<LoanOrderLine>>(await this.outBoundLoanLineRepository.GetByHeaderIdAsync(inboundLoanOrderId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await this.warehouseProductsRepository.GetAllAsync(companyId);
            // IEnumerable<Model.LoanOrderLine> purchaseOrderLines = await this.inboundLoanLineRepository.FindByProductIds(dataItems.Select(ol => ol.ProductId));

            dataItems.ToList().ForEach(ol =>
            {
                ol.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.OnHandQuantity) ?? default;
                ol.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.AllocatedQuantity) ?? default;
                ol.UnitCost = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0;
                ol.TotalCost = (warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0) * ol.Quantity;
            });

            return dataItems;
        }
    }
}
