using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Manufacturing;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class BillOfOperationService : IBillOfOperationService
    {
        private readonly IBillOfOperationsRepository _billOfOperationsRepository;
        private readonly IBillOfMaterialLinesRepository _billOfMaterialLinesRepository;
        private readonly IProductRepository _productRepository;

        private readonly IMapper _mapper;

        public BillOfOperationService(IBillOfOperationsRepository billOfOperationsRepository
            , IBillOfMaterialLinesRepository billOfMaterialLinesRepository
            , IProductRepository productRepository
            , IMapper mapper)
        {
            _billOfOperationsRepository = billOfOperationsRepository;
            _billOfMaterialLinesRepository = billOfMaterialLinesRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.BillOfOperation> items = await _billOfOperationsRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetBillOfOperationsShortListAsync(int companyId)  
        {
            IEnumerable<Model.BillOfOperation> items = await _billOfOperationsRepository.GetActiveBillOfOperationsAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<BillOfOperation> FindByIdAsync(int id)
        {
            var item = await _billOfOperationsRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<BillOfOperation>(item);

            return dataItem;
        }
        public async Task<IEnumerable<BillOfOperation>> GetActiveAllAsync(int companyId)
        {
            var items = await _billOfOperationsRepository.GetActiveAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<BillOfOperation>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<BillOfOperation>> GetAllAsync(int companyId, int userId)  
        {
            var items = await _billOfOperationsRepository.GetAllAsync(companyId, userId);

            return items;
        }
        public async Task SaveAsync(BillOfOperation billOfOperation)
        {
            Model.BillOfOperation boo = new Model.BillOfOperation
            {
                BillOfOperationId = billOfOperation.BillOfOperationId,
                CompanyId = billOfOperation.CompanyId,
                Boocode = billOfOperation.Boocode,
                Boodescription = billOfOperation.Boodescription,
                CategoryEnum = billOfOperation.CategoryEnum,
                ProductId = billOfOperation.ProductId,
                BillOfMaterialId = billOfOperation.BillOfMaterialId,
                CreationDate = DateTime.Now,
                CreatedUserId = billOfOperation.ModifiedUserId,
                ModifiedUserId = billOfOperation.ModifiedUserId
            };

            boo.BillOfOperationLines = new List<Model.BillOfOperationLine>();
            List<Model.BillOfOperationLineDetail> lineDetails = new List<Model.BillOfOperationLineDetail>();

            foreach (var line in billOfOperation.BillOfOperationLines)
            {
                var billOfOperationLine = new Model.BillOfOperationLine
                {
                    BillOfOperationLineId = line.BillOfOperationLineId,
                    MachineId = line.MachineId,
                    SequenceNo = line.SequenceNo,
                    StandardDuration = line.StandardDuration,
                    HandlingTime = line.HandlingTime,
                    SecondaryMachineId = line.SecondaryMachineId,
                    SecondaryMachineHandlingTime = line.SecondaryHandlingTime,
                    SecondaryMachineStandardDuration = line.SecondaryStandardDuration,
                    CumWeight = line.CumWeight,
                    CreatedUserId = boo.CreatedUserId,
                    CreationDate = DateTime.Now,
                    ModifiedUserId = boo.ModifiedUserId
                };

                billOfOperationLine.BillOfOperationLineDetails = new List<Model.BillOfOperationLineDetail>();
                foreach (var lineDetail in line.BillOfOperationLineDetails)
                {
                    var booLineDetail = new Model.BillOfOperationLineDetail
                    {
                        BillOfOperationLineDetailId = lineDetail.BillOfOperationLineDetailId,
                        ProductId = lineDetail.ProductId,
                        TypeEnum = lineDetail.TypeEnum,
                        Quantity = lineDetail.Quantity,
                        AllocatedPct = lineDetail.AllocatedPct,
                        CreatedUserId = boo.CreatedUserId,
                        CreationDate = DateTime.Now,
                        ModifiedUserId = boo.ModifiedUserId
                    };

                    billOfOperationLine.BillOfOperationLineDetails.Add(booLineDetail);
                    lineDetails.Add(booLineDetail);
                }

                boo.BillOfOperationLines.Add(billOfOperationLine);
            }

            IEnumerable<Model.BillOfMaterialLine> billOfMaterialLines = await _billOfMaterialLinesRepository.GetLinesByBOMAsync(boo.BillOfMaterialId.Value);

            if (billOfMaterialLines.Where(p => p.Quantity > 0).Count() != lineDetails.Select(ld => ld.ProductId).Distinct().Count())
                throw new Exception("Please allocate every product of the selected BOM");

            foreach (var line in lineDetails)
            {
                int productId = line.ProductId.Value;
                int maxQty = 0;
                int qty = 0;
                decimal pct = 0;
                bool isMultiType = false;

                Model.Product product = await _productRepository.FindByIdAsync(productId);

                Model.BillOfMaterialLine bomLine = billOfMaterialLines.FirstOrDefault(li => li.ProductId == line.ProductId);
                maxQty = bomLine?.Quantity ?? 0;


                var prodLines = lineDetails.FindAll(p => p.ProductId == productId);

                foreach (var prodLine in prodLines)
                {
                    if (prodLine.TypeEnum != line.TypeEnum)
                        isMultiType = true;

                    if (line.TypeEnum == 1)
                        qty += prodLine.Quantity ?? 0;
                    else
                        pct += prodLine.AllocatedPct ?? 0;
                }
                if (isMultiType)
                    throw new Exception("Cannot allocate mix mode. Please select the correct allocation method.");

                if (line.TypeEnum == 1)
                {
                    if (qty > maxQty)
                        throw new Exception("quantity cannot exceed max allocatable quantity. Please enter a valid quantity for product - " + product.ProductCode);
                    if (qty < maxQty)
                        throw new Exception("Incomplete allocation found for product -" + product.ProductCode);
                }
                if (line.TypeEnum == 2)
                {
                    if (pct > 100)
                        throw new Exception("Percentage cannot exceed 100. Please enter a valid percentage for product - " + product.ProductCode);
                    if (pct < 100)
                        throw new Exception("Incomplete allocation found for product - " + product.ProductCode);
                }
            }

            boo.BillOfOperationId = await _billOfOperationsRepository.SaveAsync(boo);
        }

        public async Task SubmitAsync(int billOfOperationId, int modifiedUserId)
        {
            var billOfMaterialLines = await _billOfMaterialLinesRepository.GetByBOOAsync(billOfOperationId);

            if (billOfMaterialLines != null)
            {
                foreach (var mLine in billOfMaterialLines)
                {
                    var oLine = _billOfOperationsRepository.FindByBOMAsync(billOfOperationId, mLine.ProductId.Value);

                    if (oLine.Result == null)
                        throw new Exception("Please allocate product -"+ mLine.ProductCode );
                    else
                    {
                        if (mLine.Quantity < oLine.Result.Quantity)
                            throw new Exception("You have exceed the max limit of allocation of product -" + mLine.ProductCode + ". Please recheck before submitting.");
                        if (mLine.Quantity > oLine.Result.Quantity)
                            throw new Exception("You haven't fully allocated the product -" + mLine.ProductCode + ". Please recheck before submitting.");

                    }
                }
    

                await _billOfOperationsRepository.SubmitAsync(billOfOperationId, modifiedUserId);
            }
        }

        public async Task ToggleActivationAsync(int billOfOperationId, int modifiedUserId, int companyId)
        {
            try
            {
                await _billOfOperationsRepository.ToggleActivationAsync(billOfOperationId, modifiedUserId, companyId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
