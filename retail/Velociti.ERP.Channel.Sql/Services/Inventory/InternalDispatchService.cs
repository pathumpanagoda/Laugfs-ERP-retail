using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class InternalDispatchService : IInternalDispatchService
    {
        private readonly IMapper _mapper;
        private readonly IInternalDispatchRepository _internalDispatchRepository;
        private readonly IInternalDispatchLineRepository _internalDispatchLineRepository;
        private readonly IInternalReturnRepository _internalReturnRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IMaterialRequisitionNotesRepository _materialRequisitionNotesRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IInternalDispatchLineDetailRepository _internalDispatchLineDetailRepository;

        public InternalDispatchService(IMapper mapper
                                      , IInternalDispatchRepository internalDispatchRepository
                                      , IAuditLogRepository auditLogRepository
                                      , IInternalDispatchLineRepository internalDispatchLineRepository
                                      , IInternalReturnRepository internalReturnRepository  
                                      , IMaterialRequisitionNotesRepository materialRequisitionNotesRepository
                                      , IWarehouseProductsRepository warehouseProductsRepository
                                      , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
                                      , ITxnLineHistoryRepository txnLineHistoryRepository
                                    , IInternalDispatchLineDetailRepository internalDispatchLineDetailRepository)
        {
            _mapper = mapper;
            _internalDispatchRepository = internalDispatchRepository;
            _auditLogRepository = auditLogRepository;
            _internalDispatchLineRepository = internalDispatchLineRepository;
            _internalReturnRepository = internalReturnRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _materialRequisitionNotesRepository = materialRequisitionNotesRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _internalDispatchLineDetailRepository = internalDispatchLineDetailRepository;
        }

        public async Task<InternalDispatch> GetByIdAsync(int internalDispatchId)
        {
            InternalDispatch internalDispatch = _mapper.Map<InternalDispatch>(await _internalDispatchRepository.GetByIdAsync(internalDispatchId));

            //var mrn = _mapper.Map<MaterialRequisitionNote>(await _materialRequisitionNotesRepository.GetByDocNumberWithLinesAsync(internalDispatch.RefDocNumber));
            //internalDispatch.MaterialRequisitionNote = mrn;

            return internalDispatch;
        }

        public async Task<IEnumerable<InternalDispatch>> GetAllAsync(int companyId, int userId, DateTime start, DateTime end)
        {
            return _mapper.Map<IEnumerable<InternalDispatch>>(await _internalDispatchRepository.GetAllAsync(companyId, userId, start, end));
        }

        public async Task SaveAsync(InternalDispatch internalDispatch)
        {
            await _internalDispatchRepository.SaveAsync(_mapper.Map<Model.InternalDispatch>(internalDispatch));
        }

        public async Task SubmitAsync(InternalDispatch internalDispatch)
        {
            var totalCostOfProducts = new Dictionary<int, decimal>();
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.InternalDispatch internalDispatchInDb = await _internalDispatchRepository.GetByIdWithLinesAsync(internalDispatch.InternalDispatchId);

            if (internalDispatchInDb.StatusEnum == (byte)InternalDispatch.Status.Submitted)
                throw new Exception("Already submitted.");

            IEnumerable<Model.InternalDispatchLine> internalDispatchLines = internalDispatchInDb.InternalDispatchLines;

            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(internalDispatchLines.Select(idl => idl.ProductId)
                                                                                                                                        , internalDispatchLines.Select(idl => idl.DeliveryWarehouseId));

            IEnumerable<Model.WarehouseProduct> dstWarehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(internalDispatchLines.Select(idl => idl.ProductId)
                                                                                                                                        , internalDispatchLines.Select(idl => idl.DestinationWarehouseId));

            var warehouseProductList = new List<Model.WarehouseProduct>();
            var dstWarehouseProductList = new List<Model.WarehouseProduct>();
            decimal lineDetailTotal = 0;
            foreach(var idl in internalDispatchLines)
            {
                lineDetailTotal += (idl.Product.NatureEnum == (byte)Product.Nature.General ? (idl.Quantity ?? 0) : idl.InternalDispatchLineDetails.Sum(p => p.Quantity ?? 0));

                IEnumerable<Model.WarehouseProduct> wp = warehouseProducts.Where(wp => wp.ProductId == idl.ProductId
                                                                                                    && wp.WarehouseId == idl.DeliveryWarehouseId
                                                                                                    && wp.OnHandQuantity > 0);

                IEnumerable<Model.WarehouseProduct> filteredWarehouseProducts = warehouseProducts.Where(whp => whp.ProductId == idl.ProductId
                                                                                                                             && whp.WarehouseId == idl.DeliveryWarehouseId);

                Model.ProductUnitOfMeasure productUOM = await _productUnitOfMeasuresRepository.GetAsync(idl.ProductId.Value, idl.DocUnitOfMeasureId.Value);

                decimal totalCost = 0;

                if (idl.Product.NatureEnum == (byte)Product.Nature.Serial || idl.Product.NatureEnum == (byte)Product.Nature.Batch)
                {
                    foreach (Model.InternalDispatchLineDetail internalDispatchLineDetail in idl.InternalDispatchLineDetails)
                    {
                        if (idl.Product.NatureEnum == (byte)Product.Nature.Serial)
                            filteredWarehouseProducts = wp.Where(whp => whp.SerialNumber == internalDispatchLineDetail.SerialNumber);
                        else if (idl.Product.NatureEnum == (byte)Product.Nature.Batch)
                            filteredWarehouseProducts = wp.Where(whp => whp.BatchNumber == internalDispatchLineDetail.BatchNumber);

                        Model.WarehouseProduct filteredWarehouseProduct = filteredWarehouseProducts.FirstOrDefault();

                        totalCost += (filteredWarehouseProduct?.UnitCost ?? 0) * (internalDispatchLineDetail?.Quantity ?? 0) * (productUOM.Conversion ?? 0);

                        internalDispatchLineDetail.UnitCost = filteredWarehouseProduct?.UnitCost;
                    }
                }
                else
                {
                    Model.WarehouseProduct filteredWarehouseProduct = filteredWarehouseProducts.FirstOrDefault();

                    totalCost += (filteredWarehouseProduct?.UnitCost ?? 0) * (idl?.Quantity ?? 0) * (productUOM.Conversion ?? 0);

                    idl.UnitCost = filteredWarehouseProduct?.UnitCost;

                    var idld = new Model.InternalDispatchLineDetail
                    {
                        InternalDispatchLineId = idl.InternalDispatchLineId,
                        ProductId = idl.ProductId,
                        Quantity = idl.Quantity,
                        UnitCost = idl.UnitCost
                    };

                    await _internalDispatchLineDetailRepository.SaveAsync(idld);
                }

                totalCostOfProducts.Add(idl.ProductId.Value, totalCost);

                // if product is a serial then further filter it with serial numbers
                if (idl.Product.NatureEnum == (byte)Product.Nature.Serial)
                    wp = wp.Where(wp => idl.InternalDispatchLineDetails.Select(ld => ld.SerialNumber).Contains(wp.SerialNumber));

                // if product is a batch then further filter it with batch numbers
                if (idl.Product.NatureEnum == (byte)Product.Nature.Batch)
                    wp = wp.Where(wp => idl.InternalDispatchLineDetails.Select(ld => ld.BatchNumber).Contains(wp.BatchNumber));

                long onHandQty = wp.Sum(wp => wp.OnHandQuantity ?? 0);

                if (idl.Quantity > onHandQty || idl.Quantity > idl.RequestedQuantity)
                    throw new Exception("Issuing quantity cannot be greater than on hand or requested quantity.");

                warehouseProductList.AddRange(ReduceStock(wp, idl, productUOM, internalDispatch.ModifiedUserId));

                var filteredSrcWarehouseProducts = warehouseProductList.Where(wp => wp.ProductId == idl.ProductId
                                                                                                    && wp.WarehouseId == idl.DeliveryWarehouseId);

                var filteredDstWarehouseProducts = dstWarehouseProducts.Where(wp => wp.ProductId == idl.ProductId
                                                                                                    && wp.WarehouseId == idl.DestinationWarehouseId);

                List<Model.WarehouseProduct> addedWarehouseProducts = AddStock(filteredSrcWarehouseProducts, filteredDstWarehouseProducts, idl, productUOM, internalDispatch.ModifiedUserId);

                addedWarehouseProducts.ForEach(addedWarehouseProduct =>
                {

                    Model.WarehouseProduct currentWarehouseProduct = dstWarehouseProductList.FirstOrDefault(dstWp => dstWp.UnitCost == addedWarehouseProduct.UnitCost
                                                                                                                  && dstWp.WarehouseId == addedWarehouseProduct.WarehouseId
                                                                                                                  && dstWp.SerialNumber == addedWarehouseProduct.SerialNumber
                                                                                                                  && dstWp.BatchNumber == addedWarehouseProduct.BatchNumber
                                                                                                                  && dstWp.ProductId == addedWarehouseProduct.ProductId);

                    if (currentWarehouseProduct != null)
                        currentWarehouseProduct.OnHandQuantity += currentWarehouseProduct.OnHandQuantity;
                    else
                        dstWarehouseProductList.Add(addedWarehouseProduct);
                });
            }

            if (lineDetailTotal == 0)
                throw new Exception("Please add dispatch stock details.");


            // Fixed Asset Addition
            if (internalDispatchInDb.MaterialRequisitionNote?.TypeEnum == (byte)MaterialRequisitionNote.Type.FixedAssetAddition)
            {
            }

            await _warehouseProductsRepository.UpdateRangeAsync(warehouseProductList);

            if (internalDispatchInDb.MaterialRequisitionNote.TypeEnum == (byte)MaterialRequisitionNote.Type.Production || internalDispatchInDb.MaterialRequisitionNote.TypeEnum == (byte)MaterialRequisitionNote.Type.SampleRequest_QualityCheck)
            {
                await _warehouseProductsRepository.UpdateRangeAsync(dstWarehouseProductList);
            }

            internalDispatchInDb.ModifiedUserId = internalDispatch.ModifiedUserId;
            await _internalDispatchRepository.SubmitAsync(internalDispatchInDb);

            await _auditLogRepository.SaveAsync(internalDispatch.DocNumber, Module.DocumentType.InternalDispatch, Domain.Entities.Common.AuditLog.SUBMIT
                                                , internalDispatch.CompanyId.Value, internalDispatch.ModifiedUserId.Value);

            transactionScope.Complete();
        }

        public async Task ReverseAsync(InternalDispatch internalDispatch)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();

            IEnumerable<Model.InternalReturn> internalReturns = await _internalReturnRepository.GetAllByInternalDispatchAsync(internalDispatch.DocNumber);

            if (internalReturns.Count() > 0)
                throw new Exception("Internal Return Already Created.");

            Model.InternalDispatch internalDispatchInDb = await _internalDispatchRepository.GetByIdWithLinesAsync(internalDispatch.InternalDispatchId);

            IEnumerable<Model.InternalDispatchLine> internalDispatchLines = internalDispatchInDb.InternalDispatchLines;

            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(internalDispatchLines.Select(idl => idl.ProductId)
                                                                                                                                        , internalDispatchLines.Select(idl => idl.DeliveryWarehouseId));

            IEnumerable<Model.WarehouseProduct> dstWarehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(internalDispatchLines.Select(idl => idl.ProductId)
                                                                                                                                        , internalDispatchLines.Select(idl => idl.DestinationWarehouseId));
            var warehouseProductList = new List<Model.WarehouseProduct>();
            var dstWarehouseProductList = new List<Model.WarehouseProduct>();

            internalDispatchLines.ToList().ForEach(idl =>
            {
                IEnumerable<Model.WarehouseProduct> wp = warehouseProducts.Where(wp => wp.ProductId == idl.ProductId
                                                                                                    && wp.WarehouseId == idl.DeliveryWarehouseId);

                IEnumerable<Model.WarehouseProduct> filteredWarehouseProducts = warehouseProducts.Where(whp => whp.ProductId == idl.ProductId
                                                                                                                             && whp.WarehouseId == idl.DeliveryWarehouseId);

                if (idl.Product.NatureEnum == (byte)Product.Nature.Serial || idl.Product.NatureEnum == (byte)Product.Nature.Batch)
                {
                    foreach (Model.InternalDispatchLineDetail internalDispatchLineDetail in idl.InternalDispatchLineDetails)
                    {
                        if (idl.Product.NatureEnum == (byte)Product.Nature.Serial)
                            filteredWarehouseProducts = wp.Where(whp => whp.SerialNumber == internalDispatchLineDetail.SerialNumber);
                        else if (idl.Product.NatureEnum == (byte)Product.Nature.Batch)
                            filteredWarehouseProducts = wp.Where(whp => whp.BatchNumber == internalDispatchLineDetail.BatchNumber);

                        Model.WarehouseProduct filteredWarehouseProduct = filteredWarehouseProducts.FirstOrDefault();
                    }
                }
                else
                {
                    Model.WarehouseProduct filteredWarehouseProduct = filteredWarehouseProducts.FirstOrDefault();
                }

                // if product is a serial then further filter it with serial numbers
                if (idl.Product.NatureEnum == (byte)Product.Nature.Serial)
                    wp = wp.Where(wp => idl.InternalDispatchLineDetails.Select(ld => ld.SerialNumber).Contains(wp.SerialNumber));

                // if product is a batch then further filter it with batch numbers
                if (idl.Product.NatureEnum == (byte)Product.Nature.Batch)
                    wp = wp.Where(wp => idl.InternalDispatchLineDetails.Select(ld => ld.BatchNumber).Contains(wp.BatchNumber));

                warehouseProductList.AddRange(ReverseStock(wp, idl, internalDispatch.ModifiedUserId));

            });

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            
            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = internalDispatchInDb.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.Date = internalDispatchInDb.DocDate;
                    generalLedgerLine.ModifiedUserId = internalDispatch.ModifiedUserId;
                    generalLedgerLine.SupplierId = li.SupplierId;
                    generalLedgerLine.CustomerId = li.CustomerId;
                    generalLedgerLine.LinkTxnId = internalDispatchInDb.InternalDispatchId;
                    generalLedgerLine.LinkTxnDocNumber = internalDispatchInDb.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.InternalDispatchReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = li.CurrencyId;
                    generalLedgerLine.ExchangeRate = li.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                decimal creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");
            }

            await _warehouseProductsRepository.UpdateRangeAsync(warehouseProductList);

            if (internalDispatchInDb.MaterialRequisitionNote.TypeEnum == (byte)MaterialRequisitionNote.Type.Production)
            {
                await _warehouseProductsRepository.UpdateRangeAsync(dstWarehouseProductList);
            }

            await _internalDispatchRepository.ReverseAsync(internalDispatchInDb.InternalDispatchId, internalDispatch.ModifiedUserId);

            transactionScope.Complete();
        }

        public async Task AcceptAsync(InternalDispatch internalDispatch)  
        {
            await _internalDispatchRepository.AcceptAsync(internalDispatch.InternalDispatchId, internalDispatch.ModifiedUserId);

            await _auditLogRepository.SaveAsync(internalDispatch.DocNumber, Module.DocumentType.InternalDispatch, Domain.Entities.Common.AuditLog.APPROVED
                                               , internalDispatch.CompanyId.Value, internalDispatch.ModifiedUserId.Value);
        }

        public async Task CancelAsync(InternalDispatch internalDispatch)
        {
            await _internalDispatchRepository.CancelAsync(internalDispatch.InternalDispatchId, internalDispatch.ModifiedUserId);

            await _auditLogRepository.SaveAsync(internalDispatch.DocNumber, Module.DocumentType.InternalDispatch, Domain.Entities.Common.AuditLog.CANCEL
                                               , internalDispatch.CompanyId.Value, internalDispatch.ModifiedUserId.Value);
        }

        public async Task<IEnumerable<InternalDispatchSummary>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.InternalDispatch> items = await _internalDispatchRepository.GetShortListAsync(companyId);

            IEnumerable<InternalDispatchSummary> dataItems = _mapper.Map<IEnumerable<InternalDispatchSummary>>(items);

            return dataItems;
        }

        public async Task SendForApprovalAsync(int InternalDispatchId, int companyId, int userId)
        {
            await _internalDispatchRepository.SendForApprovalAsync(InternalDispatchId, companyId, userId);
        }

        public async Task<IEnumerable<InternalDispatch>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return await _internalDispatchRepository.GetForApprovalAsync(companyId, userId, startDate, endDate, typeEnum);
        }

        #region Private Methods
        private List<Model.WarehouseProduct> AddStock(IEnumerable<Model.WarehouseProduct> sourceStockLines, IEnumerable<Model.WarehouseProduct> dstStockLines, Model.InternalDispatchLine internalDispatchLine, Model.ProductUnitOfMeasure productUOM, int? modifiedUserId)
        {
            if (internalDispatchLine.DestinationWarehouseId == null)
                return new List<Model.WarehouseProduct>();

            var warehouseProductList = new List<Model.WarehouseProduct>();

            foreach (var sourceStockLine in sourceStockLines)
            {
                var dstStockLine = dstStockLines.Where(p => p.UnitCost == sourceStockLine.UnitCost);

                if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.Serial)
                {
                    Model.InternalDispatchLineDetail internalDispatchLineDetail = internalDispatchLine.InternalDispatchLineDetails.FirstOrDefault(ld => ld.SerialNumber == sourceStockLine.SerialNumber);
                    if (internalDispatchLineDetail == null)
                        continue;

                    int qty = Convert.ToInt32(internalDispatchLineDetail.Quantity * (productUOM.Conversion ?? 0));
                    if (qty < 1)
                        throw new Exception("Invalid qty");

                    var stockLine = dstStockLine.SingleOrDefault(p => p.SerialNumber == sourceStockLine.SerialNumber);
                    if (stockLine == null)
                    {
                        stockLine = new Model.WarehouseProduct
                        {
                            WarehouseId = internalDispatchLine.DestinationWarehouseId.Value,
                            CompanyId = sourceStockLine.CompanyId,
                            ProductId = sourceStockLine.ProductId,
                            LotNumber = sourceStockLine.LotNumber,
                            SerialNumber = sourceStockLine.SerialNumber,
                            UnitCost = sourceStockLine.UnitCost,
                            UnitOfMeasureId = sourceStockLine.UnitOfMeasureId,
                            AllocatedQuantity = 0,
                            OnHandQuantity = qty,
                        };

                        warehouseProductList.Add(stockLine);

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new Model.TxnLineHistory
                        {
                            CompanyId = stockLine.CompanyId,
                            RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                            RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                            RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                            SrcWarehouseId = stockLine.WarehouseId,
                            ProductId = stockLine.ProductId,
                            LotNumber = stockLine.LotNumber,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            Quantity = qty,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        _txnLineHistoryRepository.Save(txnLineHistory);
                        #endregion
                    }
                }
                else if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.Batch)
                {
                    Model.InternalDispatchLineDetail internalDispatchLineDetail = internalDispatchLine.InternalDispatchLineDetails.FirstOrDefault(ld => ld.BatchNumber == sourceStockLine.BatchNumber);
                    if (internalDispatchLineDetail == null)
                        continue;

                    int qty = Convert.ToInt32(internalDispatchLineDetail.Quantity * (productUOM.Conversion ?? 0));
                    if (qty < 1)
                        throw new Exception("Invalid qty");

                    var stockLine = dstStockLine.SingleOrDefault(p => p.BatchNumber == sourceStockLine.BatchNumber);
                    if (stockLine == null)
                    {
                        stockLine = new Model.WarehouseProduct
                        {
                            WarehouseId = internalDispatchLine.DestinationWarehouseId.Value,
                            CompanyId = sourceStockLine.CompanyId,
                            ProductId = sourceStockLine.ProductId,
                            LotNumber = sourceStockLine.LotNumber,
                            BatchNumber = sourceStockLine.BatchNumber,
                            UnitCost = sourceStockLine.UnitCost,
                            UnitOfMeasureId = sourceStockLine.UnitOfMeasureId,
                            AllocatedQuantity = 0,
                            OnHandQuantity = qty,
                        };
                    }
                    else
                    {
                        stockLine.OnHandQuantity += qty;
                    }

                    warehouseProductList.Add(stockLine);

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new Model.TxnLineHistory
                    {
                        CompanyId = stockLine.CompanyId,
                        RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                        RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                        RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                        SrcWarehouseId = stockLine.WarehouseId,
                        ProductId = stockLine.ProductId,
                        LotNumber = stockLine.LotNumber,
                        BatchNumber = stockLine.BatchNumber,
                        SerialNumber = stockLine.SerialNumber,
                        UnitCost = stockLine.UnitCost,
                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    _txnLineHistoryRepository.Save(txnLineHistory);
                    #endregion
                }
                else if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.General)
                {
                    int qty = Convert.ToInt32(internalDispatchLine.Quantity * (productUOM.Conversion ?? 0));
                    if (qty < 1)
                        throw new Exception("Invalid qty");

                    var stockLine = dstStockLine.SingleOrDefault();
                    if (stockLine == null)
                    {
                        stockLine = new Model.WarehouseProduct
                        {
                            WarehouseId = internalDispatchLine.DestinationWarehouseId.Value,
                            CompanyId = sourceStockLine.CompanyId,
                            ProductId = sourceStockLine.ProductId,
                            LotNumber = sourceStockLine.LotNumber,
                            BatchNumber = sourceStockLine.BatchNumber,
                            UnitCost = sourceStockLine.UnitCost,
                            UnitOfMeasureId = sourceStockLine.UnitOfMeasureId,
                            AllocatedQuantity = 0,
                            OnHandQuantity = qty,
                        };
                    }
                    else
                    {
                        stockLine.OnHandQuantity += qty;
                    }

                    warehouseProductList.Add(stockLine);

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new Model.TxnLineHistory
                    {
                        CompanyId = stockLine.CompanyId,
                        RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                        RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                        RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                        SrcWarehouseId = stockLine.WarehouseId,
                        ProductId = stockLine.ProductId,
                        LotNumber = stockLine.LotNumber,
                        BatchNumber = stockLine.BatchNumber,
                        SerialNumber = stockLine.SerialNumber,
                        UnitCost = stockLine.UnitCost,
                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    _txnLineHistoryRepository.Save(txnLineHistory);
                    #endregion
                }
            }

            return warehouseProductList;
        }

        private List<Model.WarehouseProduct> ReduceStock(IEnumerable<Model.WarehouseProduct> warehouseProducts, Model.InternalDispatchLine internalDispatchLine, Model.ProductUnitOfMeasure productUOM, int? modifiedUserId)
        {
            var warehouseProductList = new List<Model.WarehouseProduct>();

            long requiredQty = 0;
            
            int qty = Convert.ToInt32(internalDispatchLine.Quantity * (productUOM.Conversion ?? 0));

            if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.General)
            {
                requiredQty = qty;

                foreach (Model.WarehouseProduct warehouseProduct in warehouseProducts)
                {
                    warehouseProduct.ModifiedUserId = modifiedUserId;

                    if (warehouseProduct.OnHandQuantity > requiredQty)
                    {
                        warehouseProduct.OnHandQuantity -= requiredQty;

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new Model.TxnLineHistory
                        {
                            CompanyId = warehouseProduct.CompanyId,
                            RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                            RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                            RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                            SrcWarehouseId = warehouseProduct.WarehouseId,
                            ProductId = warehouseProduct.ProductId,
                            LotNumber = warehouseProduct.LotNumber,
                            BatchNumber = warehouseProduct.BatchNumber,
                            SerialNumber = warehouseProduct.SerialNumber,
                            UnitCost = warehouseProduct.UnitCost,
                            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                            Quantity = -requiredQty,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        _txnLineHistoryRepository.Save(txnLineHistory);
                        #endregion

                        requiredQty = 0;
                    }
                    else
                    {
                        requiredQty -= warehouseProduct.OnHandQuantity.Value;

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new Model.TxnLineHistory
                        {
                            CompanyId = warehouseProduct.CompanyId,
                            RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                            RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                            RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                            SrcWarehouseId = warehouseProduct.WarehouseId,
                            ProductId = warehouseProduct.ProductId,
                            LotNumber = warehouseProduct.LotNumber,
                            BatchNumber = warehouseProduct.BatchNumber,
                            SerialNumber = warehouseProduct.SerialNumber,
                            UnitCost = warehouseProduct.UnitCost,
                            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                            Quantity = -warehouseProduct.OnHandQuantity,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        _txnLineHistoryRepository.Save(txnLineHistory);
                        #endregion

                        warehouseProduct.OnHandQuantity = 0;
                    }

                    if (warehouseProduct.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    warehouseProductList.Add(warehouseProduct);

                    if (requiredQty == 0)
                        break;
                }

                if (requiredQty > 0)
                    throw new Exception($"Not enough stock for {internalDispatchLine.Product.ProductDescription}");
            }
            else
            {
                var localWarehouseProducts = warehouseProducts;
                foreach (var internalDispatchLineDetail in internalDispatchLine.InternalDispatchLineDetails)
                {
                    qty = Convert.ToInt32(internalDispatchLineDetail.Quantity * (productUOM.Conversion ?? 0));

                    requiredQty = qty;
                    if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.Serial)
                        localWarehouseProducts = warehouseProducts.Where(p => p.SerialNumber == internalDispatchLineDetail.SerialNumber);
                    else if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.Batch)
                        localWarehouseProducts = warehouseProducts.Where(p => p.BatchNumber == internalDispatchLineDetail.BatchNumber);

                    foreach (Model.WarehouseProduct warehouseProduct in localWarehouseProducts)
                    {
                        warehouseProduct.ModifiedUserId = modifiedUserId;

                        if (warehouseProduct.OnHandQuantity > requiredQty)
                        {
                            warehouseProduct.OnHandQuantity -= requiredQty;

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new Model.TxnLineHistory
                            {
                                CompanyId = warehouseProduct.CompanyId,
                                RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                                RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                                RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                                SrcWarehouseId = warehouseProduct.WarehouseId,
                                ProductId = warehouseProduct.ProductId,
                                LotNumber = warehouseProduct.LotNumber,
                                BatchNumber = warehouseProduct.BatchNumber,
                                SerialNumber = warehouseProduct.SerialNumber,
                                UnitCost = warehouseProduct.UnitCost,
                                UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                Quantity = -requiredQty,
                                CreatedUserId = modifiedUserId,
                                CreationDate = DateTime.Now
                            };

                            _txnLineHistoryRepository.Save(txnLineHistory);
                            #endregion

                            requiredQty = 0;
                        }
                        else
                        {
                            requiredQty -= warehouseProduct.OnHandQuantity.Value;

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new Model.TxnLineHistory
                            {
                                CompanyId = warehouseProduct.CompanyId,
                                RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                                RefDocTypeEnum = (byte)DocumentType.InternalDispatch,
                                RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                                SrcWarehouseId = warehouseProduct.WarehouseId,
                                ProductId = warehouseProduct.ProductId,
                                LotNumber = warehouseProduct.LotNumber,
                                BatchNumber = warehouseProduct.BatchNumber,
                                SerialNumber = warehouseProduct.SerialNumber,
                                UnitCost = warehouseProduct.UnitCost,
                                UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                Quantity = -warehouseProduct.OnHandQuantity,
                                CreatedUserId = modifiedUserId,
                                CreationDate = DateTime.Now
                            };

                            _txnLineHistoryRepository.Save(txnLineHistory);
                            #endregion

                            warehouseProduct.OnHandQuantity = 0;
                        }

                        if (warehouseProduct.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        warehouseProductList.Add(warehouseProduct);

                        if (requiredQty == 0)
                            break;
                    }

                    if (requiredQty > 0)
                        throw new Exception($"Not enough stock for {internalDispatchLine.Product.ProductDescription}");
                }
            }

            return warehouseProductList;
        }

        private List<Model.WarehouseProduct> ReverseStock(IEnumerable<Model.WarehouseProduct> warehouseProducts, Model.InternalDispatchLine internalDispatchLine, int? modifiedUserId)
        {
            var warehouseProductList = new List<Model.WarehouseProduct>();
            int qty = 0;
            var productUOM = _productUnitOfMeasuresRepository.GetAsync(internalDispatchLine.ProductId.Value, internalDispatchLine.DocUnitOfMeasureId.Value);

            int lineQty = Convert.ToInt32(internalDispatchLine.Quantity * (productUOM.Result.Conversion ?? 0));
            foreach (Model.WarehouseProduct warehouseProduct in warehouseProducts)
            {
                warehouseProduct.ModifiedUserId = modifiedUserId;

                if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.Serial)
                {
                    Model.InternalDispatchLineDetail internalDispatchLineDetail = internalDispatchLine.InternalDispatchLineDetails.First(ld => ld.SerialNumber == warehouseProduct.SerialNumber);
                    
                    qty = Convert.ToInt32(internalDispatchLineDetail.Quantity * (productUOM.Result.Conversion ?? 0));
                    if (qty < 1)
                        throw new Exception("Invalid qty");

                    warehouseProduct.OnHandQuantity += qty;
                    lineQty -= qty;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new Model.TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                        RefDocTypeEnum = (byte)DocumentType.InternalDispatchReversal,
                        RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                        SrcWarehouseId = warehouseProduct.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    _txnLineHistoryRepository.Save(txnLineHistory);
                    #endregion

                    if (lineQty == 0)
                        break;
                }

                if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.Batch)
                {
                    Model.InternalDispatchLineDetail internalDispatchLineDetail = internalDispatchLine.InternalDispatchLineDetails.First(ld => ld.BatchNumber == warehouseProduct.BatchNumber);
                    
                    qty = Convert.ToInt32(internalDispatchLineDetail.Quantity * (productUOM.Result.Conversion ?? 0));
                    if (qty < 1)
                        throw new Exception("Invalid qty");

                    warehouseProduct.OnHandQuantity += qty;
                    lineQty -= qty;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new Model.TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                        RefDocTypeEnum = (byte)DocumentType.InternalDispatchReversal,
                        RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                        SrcWarehouseId = warehouseProduct.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    _txnLineHistoryRepository.Save(txnLineHistory);
                    #endregion

                    if (lineQty == 0)
                        break;
                }

                qty = Convert.ToInt32(internalDispatchLine.Quantity * (productUOM.Result.Conversion ?? 0));
                if (qty < 1)
                    throw new Exception("Invalid qty");

                if (internalDispatchLine.Product.NatureEnum == (byte)Product.Nature.General && warehouseProduct.ProductId == internalDispatchLine.ProductId)
                {
                    warehouseProduct.OnHandQuantity += qty;
                    lineQty -= qty;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new Model.TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = internalDispatchLine.InternalDispatch.InternalDispatchId,
                        RefDocTypeEnum = (byte)DocumentType.InternalDispatchReversal,
                        RefDocNumber = internalDispatchLine.InternalDispatch.DocNumber,
                        SrcWarehouseId = warehouseProduct.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    _txnLineHistoryRepository.Save(txnLineHistory);
                    #endregion

                    if (lineQty == 0)
                        break;
                }


                warehouseProductList.Add(warehouseProduct);
            }

            return warehouseProductList;
        }



        
        Task IInternalDispatchService.SendForApprovalAsync(InternalDispatch internalDispatch)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateWorkFlowStatusAsync(InternalDispatch internalDispatch)
        {
            await _internalDispatchRepository.UpdateWorkFlowStatusAsync(internalDispatch.InternalDispatchId
                , internalDispatch.TxnWorkFlowId.Value
                , internalDispatch.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)internalDispatch.StatusEnum
                , internalDispatch.ModifiedUserId.Value);

        }
        #endregion
    }
}
