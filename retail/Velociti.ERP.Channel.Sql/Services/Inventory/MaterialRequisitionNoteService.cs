using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class MaterialRequisitionNoteService : IMaterialRequisitionNoteService
    {
        private readonly IMaterialRequisitionNotesRepository _materialRequisitionNotesRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IInternalDispatchRepository _internalDispatchRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IMapper _mapper;

        public MaterialRequisitionNoteService(IMapper mapper
            , IMaterialRequisitionNotesRepository materialRequisitionNotesRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IInternalDispatchRepository internalDispatchRepository
            , IAuditLogRepository auditLogRepository
            , IWarehouseProductService warehouseProductService)
        {
            _materialRequisitionNotesRepository = materialRequisitionNotesRepository;
            _mapper = mapper;
            _docCodeConfigRepository = docCodeConfigRepository;
            _internalDispatchRepository = internalDispatchRepository;
            _auditLogRepository = auditLogRepository;
            _warehouseProductService = warehouseProductService;
        }

        public async Task<MaterialRequisitionNote> FindByIdAsync(int id)
        {
            var item = await _materialRequisitionNotesRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<MaterialRequisitionNote>(item);

            return dataItem;
        }

        public async Task<IEnumerable<MaterialRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _materialRequisitionNotesRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(MaterialRequisitionNote materialRequisitionNote)
        {
            await _materialRequisitionNotesRepository.SaveAsync(_mapper.Map<Model.MaterialRequisitionNote>(materialRequisitionNote));
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            await _materialRequisitionNotesRepository.CancelAsync(id, modifiedUserId);
        }

        public async Task SubmitAsync(int id, int modifiedUserId)
        {
            await _materialRequisitionNotesRepository.SubmitAsync(id, modifiedUserId);
        }

        public async Task CompleteAsync(int id, int modifiedUserId)
        {
            await _materialRequisitionNotesRepository.CompleteAsync(id, modifiedUserId);
        }

        public async Task<int> ConvertToPRNAsync(int id, int modifiedUserId)
        {
            return await _materialRequisitionNotesRepository.ConvertToPRNAsync(id, modifiedUserId);
        }

        public async Task<int> ConvertToIDAsync(int id, int modifiedUserId)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.MaterialRequisitionNote materialRequisitionNote = await _materialRequisitionNotesRepository.GetByIdWithLinesAsync(id);
            materialRequisitionNote.ModifiedUserId = modifiedUserId;

            var existingInternalDispatches = await _internalDispatchRepository.GetByRefDocNumberAsync(materialRequisitionNote.DocNumber);
            var existingInternalDispatchLines = new List<Model.InternalDispatchLine>();
            foreach(var exInternalDispath in  existingInternalDispatches)
            {
                existingInternalDispatchLines.AddRange(exInternalDispath.InternalDispatchLines);
            }

            Model.InternalDispatch internalDispatch = _mapper.Map<Model.InternalDispatch>(materialRequisitionNote);

            //only copy stock on hand mrn lines to internal dispatch
            var mrnLines = materialRequisitionNote.MaterialRequisitionNoteLines;
            var stockAvailableMRNLines = new List<Model.MaterialRequisitionNoteLine>();
            foreach (var mrnLine in mrnLines)
            {
                var alreadyConvertedQty = existingInternalDispatchLines.Where(p => p.ProductId == mrnLine.ProductId).Sum(p => p.Quantity);

                var warehouseProducts = await _warehouseProductService.GetProductQuantity(materialRequisitionNote.CompanyId.Value, mrnLine.ProductId.Value);
                var totalOnhandQty = warehouseProducts.OnHandQuantityLong;
                var balanceQty = mrnLine.Quantity - alreadyConvertedQty;

                if (balanceQty > 0 && totalOnhandQty > 0)
                {
                    var internalDispatchLine = new Model.InternalDispatchLine
                    {
                        DeliveryWarehouseId = mrnLine.DeliveryWarehouseId,
                        ProductId = mrnLine.ProductId,
                        BaseUnitOfMeasureId = mrnLine.BaseUnitOfMeasureId,
                        DocUnitOfMeasureId = mrnLine.DocUnitOfMeasureId,
                        Quantity = 0,// totalOnhandQty >= balanceQty ? balanceQty : Convert.ToInt32(totalOnhandQty),
                        RequestedQuantity = mrnLine.Quantity,
                        Remarks = mrnLine.Remarks,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    internalDispatch.InternalDispatchLines.Add(internalDispatchLine);
                    stockAvailableMRNLines.Add(mrnLine);
                }
            }

            if (internalDispatch.InternalDispatchLines.Count == 0)
                //throw new Exception("No lines to convert.");
                throw new Exception("Not enough stock in warehouse to convert.");
            if (stockAvailableMRNLines.Count == 0)
                throw new Exception("There is not enough stock to create an internal dispatch.");

            internalDispatch.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.InternalDispatch, materialRequisitionNote.CompanyId.Value);
            internalDispatch.RefDocNumber = materialRequisitionNote.DocNumber;
            internalDispatch.SubmittedDate = null;

            await _internalDispatchRepository.SaveAsync(internalDispatch);

            materialRequisitionNote.StatusEnum = (byte)MaterialRequisitionNote.Status.ConvertedToID;
            materialRequisitionNote.ModifiedUserId = modifiedUserId;
             
            await _materialRequisitionNotesRepository.ConvertToIDAsync(materialRequisitionNote);

            await _auditLogRepository.SaveAsync(materialRequisitionNote.DocNumber, Module.DocumentType.MRN, AuditLog.CONVERT, materialRequisitionNote.CompanyId.Value, modifiedUserId);

            transactionScope.Complete();

            return internalDispatch.InternalDispatchId;
        }

        public async Task ReverseAsync(int id, int? modifiedUserId)
        {
            await _materialRequisitionNotesRepository.ReverseAsync(id, modifiedUserId);
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.MaterialRequisitionNote> items = await _materialRequisitionNotesRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListByStatusAsync(int companyId, byte statusEnum)
        {
            IEnumerable<Model.MaterialRequisitionNote> items = await _materialRequisitionNotesRepository.GetByStatusAsync(companyId, statusEnum);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }
    }
}
