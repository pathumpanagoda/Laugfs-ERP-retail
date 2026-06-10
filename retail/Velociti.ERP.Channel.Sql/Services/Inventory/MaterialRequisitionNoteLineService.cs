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
    public class MaterialRequisitionNoteLineService : IMaterialRequisitionNoteLineService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMaterialRequisitionNoteLinesRepository _materialRequisitionNoteLinesRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IInternalDispatchLineRepository _internalDispatchLineRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IMapper _mapper;

        public MaterialRequisitionNoteLineService(IMaterialRequisitionNoteLinesRepository materialRequisitionNoteLinesRepository
            , IProductRepository productRepository
            , IWarehouseProductService warehouseProductService
            , IInternalDispatchLineRepository internalDispatchLineRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _warehouseProductService = warehouseProductService;
            _materialRequisitionNoteLinesRepository = materialRequisitionNoteLinesRepository;
            _internalDispatchLineRepository = internalDispatchLineRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MaterialRequisitionNoteLine>> GetAsync(int mrnId, int companyId)
        {
            var items = await _materialRequisitionNoteLinesRepository.GetAsync(mrnId);
            var dataItems = _mapper.Map<IEnumerable<MaterialRequisitionNoteLine>>(items);

            IEnumerable<Model.InternalDispatchLine> internalDispatchLinesRelatedToMRN = await _internalDispatchLineRepository.GetAllLinesRelatedToMRNByMRNIdAsync(mrnId);
            
            foreach (var row in dataItems)
            {
                var productQty = await _warehouseProductService.GetProductQuantity(companyId, row.ProductId.Value);

                row.OnHandQuantity = Convert.ToInt32(productQty.OnHandQuantity);
                row.BalanceQuantity = row.Quantity.Value - internalDispatchLinesRelatedToMRN.Where(l => l.ProductId == row.ProductId).Sum(l => l.Quantity ?? 0);
            }

            return dataItems;
        }

        public async Task<MaterialRequisitionNoteLine> AddMaterialRequisitionNoteLineAsync(MaterialRequisitionNoteLine materialRequisitionNoteLine)
        {
            var product = await _productRepository.FindByIdAsync(materialRequisitionNoteLine.ProductId.Value);
            var productDetails = await _warehouseProductService.GetProductQuantityByWarehouseAndProduct(materialRequisitionNoteLine.DeliveryWarehouseId.Value, materialRequisitionNoteLine.ProductId.Value);

            materialRequisitionNoteLine.ProductName = product.ProductDescription;
            materialRequisitionNoteLine.BaseUnitOfMeasureId = productDetails.BaseUOMId;
            materialRequisitionNoteLine.BaseUnitOfMeasureName = productDetails.BaseUOMName;
            materialRequisitionNoteLine.OnHandQuantity = productDetails.OnHandQuantity;
            materialRequisitionNoteLine.AllocatedQuantity = productDetails.AllocatedQuantity;

            return materialRequisitionNoteLine;
        }
    }
}
