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
    public class InternalReturnLineService : IInternalReturnLineService
    {
        private readonly IInternalReturnRepository _internalReturnRepository;
        private readonly IInternalReturnLinesRepository _internalReturnLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IUnitOfMeasuresRepository _unitOfMeasuresRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IMapper _mapper;

        public InternalReturnLineService(IInternalReturnRepository internalReturnRepository  
            , IInternalReturnLinesRepository internalReturnLinesRepository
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
            _internalReturnRepository = internalReturnRepository;
            _internalReturnLinesRepository = internalReturnLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InternalReturnLine>> GetAsync(int internalReturnId, int companyId)
        {
            IEnumerable<Model.InternalReturnLine> items = await _internalReturnLinesRepository.GetAsync(internalReturnId);
            IEnumerable<InternalReturnLine> dataItems = _mapper.Map<IEnumerable<InternalReturnLine>>(items);

            return dataItems;
        }

        public async Task<InternalReturnLine> AddInternalReturnLineAsync(InternalReturnLine internalReturnLine)
        {
            var product = await _productRepository.FindByIdAsync(internalReturnLine.ProductId.Value);
            var warehouse = await _warehouseRepository.FindByIdAsync(internalReturnLine.WarehouseId.Value);
            var productDetails = await _warehouseProductService.GetProductQuantityByWarehouseAndProduct(internalReturnLine.WarehouseId.Value, internalReturnLine.ProductId.Value);
            var docUnitOfMeasure = await _unitOfMeasuresRepository.FindByIdAsync(internalReturnLine.DocUnitOfMeasureId.Value);
            internalReturnLine.ProductName = product.ProductDescription;
            internalReturnLine.BaseUnitOfMeasureId = productDetails.BaseUOMId;
            internalReturnLine.BaseUnitOfMeasureName = productDetails.BaseUOMName;
            internalReturnLine.OnHandQuantity = productDetails.OnHandQuantity;
            internalReturnLine.WarehouseName = warehouse.WarehouseName;
            internalReturnLine.DocUnitOfMeasureName = docUnitOfMeasure.UnitOfMeasure1;
            return internalReturnLine;
        }
    }
}
