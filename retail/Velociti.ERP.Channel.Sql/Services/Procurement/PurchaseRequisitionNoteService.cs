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
    public class PurchaseRequisitionNoteService : IPurchaseRequisitionNoteService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfMeasuresRepository _unitOfMeasuresRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IPurchaseRequisitionNotesRepository _purchaseRequisitionNotesRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IMapper _mapper;

        public PurchaseRequisitionNoteService(IProductRepository productRepository
            , IUnitOfMeasuresRepository unitOfMeasuresRepository
            , IWarehouseRepository warehouseRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IPurchaseRequisitionNotesRepository purchaseRequisitionNotesRepository
            , IPurchaseOrderLinesRepository purchaseOrderLinesRepository
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _unitOfMeasuresRepository = unitOfMeasuresRepository;
            _warehouseRepository = warehouseRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _purchaseRequisitionNotesRepository = purchaseRequisitionNotesRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _mapper = mapper;
        }

        public async Task<PurchaseRequisitionNote> FindByIdAsync(int id)
        {
            var item = await _purchaseRequisitionNotesRepository.FindByIdAsync(id);

            if (item == null)
            {
                // Optionally, log this event
                throw new Exception($"PurchaseRequisitionNote with ID {id} not found.");
                // Or better: return null and handle it at controller level
            }

            var dataItem = _mapper.Map<PurchaseRequisitionNote>(item);

            return dataItem;
        }

        public async Task<PurchaseRequisitionNoteLine> AddPurchaseRequisitionNoteLineAsync(PurchaseRequisitionNoteLine purchaseRequisitionNoteLine)
        {
            //var product = await _productRepository.FindByIdAsync(purchaseRequisitionNoteLine.ProductId.Value);
            //var baseUOM = await _unitOfMeasuresRepository.FindByIdAsync(product.DefaultUnitOfMeasureId.Value);
            //var uom = await _unitOfMeasuresRepository.FindByIdAsync(purchaseRequisitionNoteLine.DocUnitOfMeasureId.Value);
            //var warehouseProducts = await _warehouseProductsRepository.GetByProductAsync(product.CompanyId.Value, purchaseRequisitionNoteLine.ProductId.Value);
            //var purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(new List<int?>(purchaseRequisitionNoteLine.ProductId.Value));

            //purchaseRequisitionNoteLine.ProductName = product.ProductDescription; 
            //purchaseRequisitionNoteLine.BaseUnitOfMeasureId = baseUOM.UnitOfMeasureId;
            //purchaseRequisitionNoteLine.BaseUnitOfMeasureName = baseUOM.UnitOfMeasure1;
            //purchaseRequisitionNoteLine.DocUnitOfMeasureName = uom.UnitOfMeasure1; 

            //if(purchaseRequisitionNoteLine.WarehouseId.HasValue)
            //{
            //    var warehouse = await _warehouseRepository.FindByIdAsync(purchaseRequisitionNoteLine.WarehouseId.Value);
            //    purchaseRequisitionNoteLine.WarehouseName = warehouse.WarehouseName;
            //}
            
            //purchaseRequisitionNoteLine.AllocatedQuantity = warehouseProducts.ToList().Sum(p => p.AllocatedQuantity) ?? default;
            //purchaseRequisitionNoteLine.OnHandQuantity = warehouseProducts.ToList().Sum(p => p.OnHandQuantity) ?? default;
            //purchaseRequisitionNoteLine.OnShipmentQuantity = purchaseOrderLines.Sum(ol => ol.Quantity) ?? default;

            return purchaseRequisitionNoteLine;
        }

        public async Task<IEnumerable<PurchaseRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _purchaseRequisitionNotesRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(PurchaseRequisitionNote purchaseRequisitionNote)
        {
            await _purchaseRequisitionNotesRepository.SaveAsync(_mapper.Map<Model.PurchaseRequisitionNote>(purchaseRequisitionNote));
        }

        public async Task CancelAsync(int purchaseRequisitionNoteId, int modifiedUserId, string remarks = null)
        {
            await _purchaseRequisitionNotesRepository.CancelAsync(purchaseRequisitionNoteId, modifiedUserId, remarks);
        }

        public async Task SubmitAsync(int purchaseRequisitionNoteId, int modifiedUserId)
        {
            await _purchaseRequisitionNotesRepository.SubmitAsync(purchaseRequisitionNoteId, modifiedUserId);
        }

        public async Task ReverseAsync(int purchaseRequisitionNoteId, int? modifiedUserId)
        {
            await _purchaseRequisitionNotesRepository.ReverseAsync(purchaseRequisitionNoteId, modifiedUserId);
        }
    }
}
