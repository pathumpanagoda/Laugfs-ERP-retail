using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class InternalDispatchLineService : IInternalDispatchLineService
    {
        private readonly IMapper _mapper;
        private readonly IInternalDispatchLineRepository _internalDispatchLineRepository;
        private readonly IInternalDispatchLineDetailRepository _internalDispatchLineDetailRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;

        public InternalDispatchLineService(IMapper mapper, IInternalDispatchLineRepository internalDispatchLineRepository, IInternalDispatchLineDetailRepository internalDispatchLineDetailRepository
                                           , IWarehouseProductsRepository warehouseProductsRepository)
        {
            _mapper = mapper;
            _internalDispatchLineRepository = internalDispatchLineRepository;
            _internalDispatchLineDetailRepository = internalDispatchLineDetailRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
        }

        public async Task<IEnumerable<InternalDispatchLine>> GetByHeaderIdAsync(int internalDispatchId)
        {
            IEnumerable<Model.InternalDispatchLine> internalDispatchLines = await _internalDispatchLineRepository.GetByHeaderIdAsync(internalDispatchId);
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(internalDispatchLines.Select(idl => idl.ProductId)
                                                                                                                                       , internalDispatchLines.Select(idl => idl.DeliveryWarehouseId));
            
            IEnumerable<Model.InternalDispatchLine> internalDispatchLinesRelatedToMRN = await _internalDispatchLineRepository.GetAllLinesRelatedToMRNByHeaderIdAsync(internalDispatchId);

            List<InternalDispatchLine> internalDispatchLinesViewModel = _mapper.Map<List<InternalDispatchLine>>(internalDispatchLines);

            internalDispatchLinesViewModel.ForEach(idl =>
            {
                IEnumerable<Model.WarehouseProduct> warehouseProductList = warehouseProducts.Where(wp => wp.WarehouseId == idl.DeliveryWarehouseId
                                                                                                                        && wp.ProductId == idl.ProductId);

                idl.OnHandQuantity = warehouseProductList.Sum(wp => wp.OnHandQuantity ?? 0);
                idl.BalanceQuantity = idl.RequestedQuantity.Value - internalDispatchLinesRelatedToMRN.Where(l => l.ProductId == idl.ProductId)
                                                                                                     .Sum(l => l.Quantity ?? 0);
            });

            return internalDispatchLinesViewModel;
        }

        public async Task SaveAsync(InternalDispatchLine internalDispatchLine)
        {
            if (internalDispatchLine.ProductNatureEnum == (byte)Product.Nature.Serial || internalDispatchLine.ProductNatureEnum == (byte)Product.Nature.Batch)
            {
                internalDispatchLine.Quantity = internalDispatchLine.InternalDispatchLineDetails.Sum(ld => ld.Quantity ?? 0);

                if (internalDispatchLine.Quantity > internalDispatchLine.RequestedQuantity)
                    throw new Exception("Issuing quantity cannot be greater than requested quantity.");
                if (internalDispatchLine.InternalDispatchLineDetails.Any(ld => ld.Quantity.HasValue && ld.Quantity.Value > ld.OnHandQuantity))
                    throw new Exception("Issuing quantity cannot be greater than on hand quantity.");

                using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                Model.InternalDispatchLine internalDispatchLineModel = _mapper.Map<Model.InternalDispatchLine>(internalDispatchLine);
                internalDispatchLineModel.InternalDispatchLineDetails = new List<Model.InternalDispatchLineDetail>();

                await _internalDispatchLineRepository.SaveAsync(internalDispatchLineModel);

                IEnumerable<Model.InternalDispatchLineDetail> internalDispatchLineDetails = await _internalDispatchLineDetailRepository.GetByHeaderIdAsync(internalDispatchLine.InternalDispatchLineId);

                if (internalDispatchLine.ProductNatureEnum == (byte)Product.Nature.Serial)
                {

                    IEnumerable<string> selectedSerialNumbers = internalDispatchLine.InternalDispatchLineDetails.Select(ld => ld.SerialNumber);
                    IEnumerable<string> existingSerialNunbers = internalDispatchLineDetails.Select(ld => ld.SerialNumber);

                    // remove line details if user has not selected existing product serial numbers
                    IEnumerable<Model.InternalDispatchLineDetail> linesToRemove = internalDispatchLineDetails.Where(ld => !selectedSerialNumbers.Contains(ld.SerialNumber));

                    await _internalDispatchLineDetailRepository.RemoveRangeAsync(linesToRemove);

                    // add line details if product serial number not exists in table
                    IEnumerable<Model.InternalDispatchLineDetail> linesToAdd = _mapper.Map<IEnumerable<Model.InternalDispatchLineDetail>>(
                                                                               internalDispatchLine.InternalDispatchLineDetails
                                                                               .Where(ld => !existingSerialNunbers.Contains(ld.SerialNumber)));

                    await _internalDispatchLineDetailRepository.UpdateRangeAsync(linesToAdd);
                }
                else
                {
                    IEnumerable<string> selectedBatchNumbers = internalDispatchLine.InternalDispatchLineDetails.Select(ld => ld.BatchNumber);
                    IEnumerable<string> existingBatchNunbers = internalDispatchLineDetails.Select(ld => ld.BatchNumber);

                    IEnumerable<Model.InternalDispatchLineDetail> linesToRemove = internalDispatchLineDetails.Where(ld => !selectedBatchNumbers.Contains(ld.BatchNumber));

                    await _internalDispatchLineDetailRepository.RemoveRangeAsync(linesToRemove);

                    await _internalDispatchLineDetailRepository.UpdateRangeAsync(_mapper.Map<IEnumerable<Model.InternalDispatchLineDetail>>(internalDispatchLine.InternalDispatchLineDetails));
                }

                transactionScope.Complete();
            }
            else
            {
                IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByWarehouseProducts(internalDispatchLine.DeliveryWarehouseId.Value
                                                                                                                                  , internalDispatchLine.ProductId.Value);
                IEnumerable<Model.InternalDispatchLine> internalDispatchLinesRelatedToMRN = await _internalDispatchLineRepository.GetAllLinesRelatedToMRNByHeaderIdAsync(internalDispatchLine.InternalDispatchId.Value);

                decimal balanceQuantity = internalDispatchLine.RequestedQuantity.Value - internalDispatchLinesRelatedToMRN.Where(idl => idl.ProductId == internalDispatchLine.ProductId)
                                                                                                                      .Sum(idl => idl.Quantity ?? 0);

                long onHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity ?? 0);

                if (internalDispatchLine.Quantity > balanceQuantity)
                    throw new Exception("Issuing quantity cannot be greater than balance quantity.");

                if (internalDispatchLine.Quantity > onHandQuantity)
                    throw new Exception("Issuing quantity cannot be greater than on hand quantity.");

                await _internalDispatchLineRepository.SaveAsync(_mapper.Map<Model.InternalDispatchLine>(internalDispatchLine));
            }
        }

        public async Task DeleteAsync(InternalDispatchLine internalDispatchLine)
        {
            await _internalDispatchLineRepository.DeleteAsync(_mapper.Map<Model.InternalDispatchLine>(internalDispatchLine));
        }

        public async Task<IEnumerable<InternalDispatchLineSummary>> GetByLineIdAsync(int internalDispatchId)
        {
            return await _internalDispatchLineRepository.GetByLineIdAsync(internalDispatchId);
        }
    }
}
