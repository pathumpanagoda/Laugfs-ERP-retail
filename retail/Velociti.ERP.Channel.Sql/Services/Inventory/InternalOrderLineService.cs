using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class InternalOrderLineService : IInternalOrderLineService
    {
        private readonly IInternalOrderRepository _internalOrderRepository;
        private readonly IInternalOrderLinesRepository _internalOrderLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IUnitOfMeasuresRepository _unitOfMeasuresRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IMapper _mapper;

        public InternalOrderLineService(IInternalOrderRepository internalOrderRepository  
            , IInternalOrderLinesRepository internalOrderLinesRepository
            , IProductRepository productRepository
            , IUnitOfMeasuresRepository unitOfMeasuresRepository
            , IWarehouseRepository warehouseRepository
            , IWarehouseProductService warehouseProductService
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _warehouseRepository = warehouseRepository;
            _warehouseProductService = warehouseProductService;
            _unitOfMeasuresRepository = unitOfMeasuresRepository;
            _internalOrderRepository = internalOrderRepository;
            _internalOrderLinesRepository = internalOrderLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InternalOrderLine>> GetAsync(int internalOrderId, int companyId)
        {
            IEnumerable<Model.InternalOrderLine> items = await _internalOrderLinesRepository.GetAsync(internalOrderId);
            IEnumerable<InternalOrderLine> dataItems = _mapper.Map<IEnumerable<InternalOrderLine>>(items);

            return dataItems;
        }

        public async Task<InternalOrderLine> AddInternalOrderLineAsync(InternalOrderLine internalOrderLine)
        {
            var product = await _productRepository.FindByIdAsync(internalOrderLine.ProductId.Value);
            var warehouse = await _warehouseRepository.FindByIdAsync(internalOrderLine.WarehouseId.Value);
            var productDetails = await _warehouseProductService.GetProductQuantityByWarehouseAndProduct(internalOrderLine.WarehouseId.Value, internalOrderLine.ProductId.Value);
            var docUnitOfMeasure = await _unitOfMeasuresRepository.FindByIdAsync(internalOrderLine.DocUnitOfMeasureId.Value);
            internalOrderLine.ProductName = product.ProductDescription;
            internalOrderLine.BaseUnitOfMeasureId = productDetails.BaseUOMId;
            internalOrderLine.BaseUnitOfMeasureName = productDetails.BaseUOMName;
            internalOrderLine.OnHandQuantity = productDetails.OnHandQuantity;
            internalOrderLine.WarehouseName = warehouse.WarehouseName;
            internalOrderLine.DocUnitOfMeasureName = docUnitOfMeasure.UnitOfMeasure1;
            return internalOrderLine;
        }
    }
}
