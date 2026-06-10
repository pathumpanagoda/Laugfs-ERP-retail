using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class GoodsDispatchNoteService : IGoodsDispatchNoteService
    {
        private readonly IMapper _mapper;
        private readonly IAppSettingsRepository _appSettingsRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IGoodsDispatchNoteRepository _goodsDispatchNoteRepository;
        private readonly IShipmentQualityControlsRepository _shipmentQualityControlsRepository;
        private readonly IGoodsDispatchNoteLineDetailRepository _goodsDispatchNoteLineDetailRepository;
        private readonly IGoodsReceiveNoteLineDetailsRepository _goodsReceiveNoteLineDetailsRepository;
        private readonly IPurchaseReturnRepository _purchaseReturnRepository;
        private readonly IPurchaseReturnLineRepository _purchaseReturnLineRepository;
        private readonly IInboundLoanRepository _inboundLoanRepository;
        private readonly IOutboundLoanRepository _outboundLoanRepository;
        private readonly ISubContractOrderRepository _subContractOrderRepository;
        private readonly IExchangeOrderRepository _exchangeOrderRepository;
        private readonly IGoodsDispatchNoteLineRepository _goodsDispatchNoteLineRepository;
        private readonly IBillOfMaterialLinesRepository _billOfMaterialLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly IShipmentQualityControlReturnsRepository _shipmentQualityControlReturnsRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;

        public GoodsDispatchNoteService(IMapper mapper, IDocCodeConfigRepository docCodeConfigRepository, IGoodsDispatchNoteRepository goodsDispatchNoteRepository
                                        , IPurchaseReturnRepository purchaseReturnRepository, IInboundLoanRepository inboundLoanRepository
                                        , IOutboundLoanRepository outboundLoanRepository, ISubContractOrderRepository subContractOrderRepository
                                        , IExchangeOrderRepository exchangeOrderRepository, IGoodsDispatchNoteLineRepository goodsDispatchNoteLineRepository
                                        , IGoodsDispatchNoteLineDetailRepository goodsDispatchNoteLineDetailRepository, IPurchaseReturnLineRepository purchaseReturnLineRepository
                                        , IWarehouseProductsRepository warehouseProductsRepository
                                        , IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                        , IShipmentQualityControlReturnsRepository shipmentQualityControlReturnsRepository
                                        , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
                                        , ITxnLineHistoryRepository txnLineHistoryRepository
                                        , IAppSettingsRepository appSettingsRepository)
        {
            _mapper = mapper;
            _docCodeConfigRepository = docCodeConfigRepository;
            _goodsDispatchNoteRepository = goodsDispatchNoteRepository;
            _goodsDispatchNoteLineDetailRepository = goodsDispatchNoteLineDetailRepository;
            _purchaseReturnRepository = purchaseReturnRepository;
            _purchaseReturnLineRepository = purchaseReturnLineRepository;
            _inboundLoanRepository = inboundLoanRepository;
            _outboundLoanRepository = outboundLoanRepository;
            _subContractOrderRepository = subContractOrderRepository;
            _exchangeOrderRepository = exchangeOrderRepository;
            _goodsDispatchNoteLineRepository = goodsDispatchNoteLineRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _shipmentQualityControlReturnsRepository = shipmentQualityControlReturnsRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _appSettingsRepository = appSettingsRepository;
        }

        public async Task<int> ConvertAsync(int headerId, DocumentType documentType, int? modifiedUserId)
        {
            return documentType switch
            {
                DocumentType.LoadingPlan => await ConvertLoadingPlanAsync(headerId, modifiedUserId),
                DocumentType.PurchaseReturn => await ConvertPurchaseReturnAsync(headerId, modifiedUserId),
                DocumentType.InboundLoanRequest => await ConvertInboundLoanAsync(headerId, modifiedUserId),
                DocumentType.OutboundLoanRequest => await ConvertOutboundLoanAsync(headerId, modifiedUserId),
                DocumentType.InboundSubContractOrder => await ConvertInboundSubContractOrderAsync(headerId, modifiedUserId, DocumentType.InboundSubContractOrder),
                DocumentType.OutboundSubContractOrder => await ConvertSubContractOrderAsync(headerId, modifiedUserId, DocumentType.OutboundSubContractOrder),
                DocumentType.ExchangeOrder => await ConvertExchangeOrderAsync(headerId, modifiedUserId),
                DocumentType.ShipmentQC => await ConvertShipmentQualityControlAsync(headerId, modifiedUserId),
                _ => throw new ArgumentException(),
            };
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return _mapper.Map<IEnumerable<GoodsDispatchNote>>(await _goodsDispatchNoteRepository.GetAllAsync(companyId, userId, startDate, endDate));
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetAllByVehicleId(int companyId, int userId, DateTime startDate, DateTime endDate, string vehNo, byte status)
        {
            return _mapper.Map<IEnumerable<GoodsDispatchNote>>(await _goodsDispatchNoteRepository.GetAllByVehicleId(companyId, userId, startDate, endDate, vehNo, status));

        }
        public async Task<IEnumerable<GoodsDispatchNote>> GetSubmittedAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var result = await _goodsDispatchNoteRepository.GetSubmittedAllAsync(companyId, startDate, endDate);
            return result;
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetForDownloadAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var result = await _goodsDispatchNoteRepository.GetForDownloadAllAsync(companyId, startDate, endDate);
            return result;
        }

        public async Task CancelAsync(GoodsDispatchNote goodsDispatchNote)
        {
            await _goodsDispatchNoteRepository.CancelAsync(goodsDispatchNote.GoodsDispatchNoteId, goodsDispatchNote.ModifiedUserId);
        }

        //public async Task SubmitAsync(GoodsDispatchNote goodsDispatchNote)
        //{
        //    IEnumerable<Model.GoodsDispatchNoteLine> goodsDispatchNoteLines = await _goodsDispatchNoteLineRepository.GetByHeaderId(goodsDispatchNote.GoodsDispatchNoteId);
        //    bool hasLines = goodsDispatchNoteLines.Count() > 0;

        //    if (!hasLines)
        //        throw new Exception("Cannot submit without lines.");

        //    string aodNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.AdviceOfDispatch, goodsDispatchNote.CompanyId.Value);
        //    string gatePassNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.GatePass, goodsDispatchNote.CompanyId.Value);

        //    await _goodsDispatchNoteRepository.SubmitAsync(goodsDispatchNote.GoodsDispatchNoteId, aodNumber, gatePassNumber, goodsDispatchNote.ModifiedUserId);
        //}

        public async Task SubmitAsync(GoodsDispatchNote goodsDispatchNote)
        {
            Model.GoodsDispatchNote goodsDispatchNoteInDb = await _goodsDispatchNoteRepository.GetByIdWithLinesAsync(goodsDispatchNote.GoodsDispatchNoteId);
            IEnumerable<Model.GoodsDispatchNoteLine> goodsDispatchNoteLines = goodsDispatchNoteInDb.GoodsDispatchNoteLines;

            bool hasLines = goodsDispatchNoteLines.Count() > 0;

            if (!hasLines)
                throw new Exception("Cannot submit without lines.");

            if (goodsDispatchNoteInDb.SalesOrderId > 0)
            {
                IEnumerable<Model.GoodsDispatchNoteLine> gdnLines = await _goodsDispatchNoteLineRepository.GetSubmittedBySOId(goodsDispatchNoteInDb.SalesOrderId.Value);

            }

            using var transactionScope = new TransactionScope(
                            TransactionScopeOption.Required,
                            new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted, Timeout = new TimeSpan(0, 30, 0) },
                            TransactionScopeAsyncFlowOption.Enabled);
            //using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            string aodNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.AdviceOfDispatch, goodsDispatchNote.CompanyId.Value);
            string gatePassNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.GatePass, goodsDispatchNote.CompanyId.Value);

            var totalCostOfProducts = new Dictionary<int, decimal>();

            foreach (var line in goodsDispatchNoteLines)
            {
                IEnumerable<Model.GoodsDispatchNoteLineDetail> details = line.GoodsDispatchNoteLineDetails;
                if (details.Count() == 0)
                    throw new Exception("Line Details Not Found");

                if (line.Quantity != details.Sum(p => p.Quantity))
                    throw new Exception("Sum of the line detail qty must be equal to the GDN line qty");

                decimal totalCost = 0;

                foreach (var item in details)
                {
                    var warehouseProducts = await _warehouseProductsRepository.GetProductDetails(item.WarehouseId.Value, line.ProductId.Value, item.SerialNumber, item.BatchNumber);
                    decimal reqQty = item.Quantity.Value;

                    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);

                    long qty = Convert.ToInt64(reqQty * (productUOM.Conversion ?? 0));

                    long transferQty = 0;
                    foreach (var stockLine in warehouseProducts)
                    {
                        if (stockLine.OnHandQuantity > qty)
                        {
                            stockLine.OnHandQuantity -= qty;
                            transferQty = qty;
                            reqQty = 0;
                        }
                        else
                        {
                            reqQty -= stockLine.OnHandQuantity.Value;
                            transferQty = stockLine.OnHandQuantity.Value;
                            stockLine.OnHandQuantity = 0;

                            await _warehouseProductsRepository.DeleteAsync(stockLine);
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        totalCost += (stockLine.UnitCost ?? 0) * transferQty;

                        item.UnitCost = stockLine.UnitCost;

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new Model.TxnLineHistory
                        {
                            CompanyId = stockLine.CompanyId,
                            RefDocId = goodsDispatchNoteInDb.GoodsDispatchNoteId,
                            RefDocTypeEnum = (byte)DocumentType.GoodsDispatchNotes,
                            RefDocNumber = goodsDispatchNoteInDb.DocNumber,
                            SrcWarehouseId = stockLine.WarehouseId,
                            ProductId = stockLine.ProductId,
                            LotNumber = stockLine.LotNumber,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            Quantity = -transferQty,
                            CreatedUserId = goodsDispatchNote.ModifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        if (reqQty == 0)
                            break;
                    }
                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + line.Product.ProductDescription);
                    }
                }

                if (totalCostOfProducts.ContainsKey(line.ProductId.Value))
                    totalCostOfProducts[line.ProductId.Value] += totalCost;
                else
                    totalCostOfProducts.Add(line.ProductId.Value, totalCost);
            }

            goodsDispatchNoteInDb.ModifiedUserId = goodsDispatchNote.ModifiedUserId;
            goodsDispatchNoteInDb.Aodnumber = aodNumber;
            goodsDispatchNoteInDb.GatePassNumber = gatePassNumber;

            IEnumerable<Model.GeneralLedgerLine> generalLedgerLines = await GetLedgerLinesAsync(goodsDispatchNoteInDb, totalCostOfProducts);

            if (generalLedgerLines.Count() > 0)
            {
                foreach (var li in generalLedgerLines)
                {
                    li.DepartmentId = goodsDispatchNoteInDb.DepartmentId;
                }

                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            await _goodsDispatchNoteRepository.SubmitAsync(goodsDispatchNoteInDb);

            transactionScope.Complete();
        }

        public async Task<GoodsDispatchNote> GetByIdAsync(int goodsDispatchNoteId)
        {
            var goodsDispatchNote = _mapper.Map<GoodsDispatchNote>(await _goodsDispatchNoteRepository.GetByIdAsync(goodsDispatchNoteId));

            if (goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.ShipmentQC)
            {
                Model.ShipmentQualityControl shipmentQualityControl = await _shipmentQualityControlsRepository.GetByDocNumberAsync(goodsDispatchNote.CompanyId.Value, goodsDispatchNote.RefDocNumber);

                goodsDispatchNote.CanAddLines = shipmentQualityControl.GoodsReceiveNote.RefDocTypeEnum == (byte)Module.DocumentType.OutboundSubContractOrder;
            }

            return goodsDispatchNote;
        }

        public async Task<bool> IsGeneratedFromExchangeOrderAsync(string docNumber)
        {
            return await _goodsDispatchNoteRepository.IsGeneratedFromExchangeOrderAsync(docNumber);
        }
        public async Task SaveAsync(GoodsDispatchNote goodsDispatchNote)
        {
            await _goodsDispatchNoteRepository.SaveAsync(_mapper.Map<Model.GoodsDispatchNote>(goodsDispatchNote));

            await CalculateHeaderValuesAsync(goodsDispatchNote.GoodsDispatchNoteId);
        }

        public async Task<CalculatedValues> CalculateHeaderValuesAsync(int goodsDispatchNoteId)
        {
            return _mapper.Map<CalculatedValues>(await _goodsDispatchNoteRepository.SaveCalculatedValuesAsync(goodsDispatchNoteId));
        }

        public async Task<int> ConvertToGRNAsync(int id, int modifiedUserId)
        {
            return await _goodsDispatchNoteRepository.ConvertToGRNAsync(id, modifiedUserId);
        }

        public async Task<int> ConvertToPackingListAsync(int id, int modifiedUserId)
        {
            return await _goodsDispatchNoteRepository.ConvertToPackingListAsync(id, modifiedUserId);
        }

        public async Task<int> ConvertToSalesReturnAsync(int id, int userId)
        {
            return await _goodsDispatchNoteRepository.ConvertToSalesReturnAsync(id, userId);
        }

        #region Private Methods


        private async Task<int> ConvertLoadingPlanAsync(int loadingPlanId, int? modifiedUserId)
        {
            var isLoadingPlanIncompleted = false;

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (isLoadingPlanIncompleted)
                throw new Exception("Can not convert the loading plan to a GDN untill the loading Bay is completed.");

            var exisitingGDNs = await _goodsDispatchNoteRepository.GetByLoadingPlanIdAsync(loadingPlanId);
            var activeGDNs = exisitingGDNs.Where(p => p.StatusEnum != (byte)GoodsDispatchNote.Status.Cancelled
                                    && p.StatusEnum != (byte)GoodsDispatchNote.Status.Reversed
                                    && p.StatusEnum != (byte)GoodsDispatchNote.Status.Rejected).FirstOrDefault();
            if (activeGDNs != null)
                throw new Exception("Active GDN already exists.");

            //if (loadingPlan.StatusEnum == (byte)LoadingPlan.Status.ConvertToGDN)
            //    throw new Exception("Already converted.");

            //the commercial invoice linked to the loading plan is converted to a GDN

            Model.GoodsDispatchNote goodsDispatchNote = new Model.GoodsDispatchNote();// _mapper.Map<Model.GoodsDispatchNote>(salesInvoice);
       



            foreach (var line in goodsDispatchNote.GoodsDispatchNoteLines)
            {
                var product = await _productRepository.FindByIdAsync(line.ProductId.Value);
                if (product.NatureEnum == (byte)Product.Nature.Serial)
                {
                    for (int i = 0; i < line.Quantity; i++)
                    {
                        Model.GoodsDispatchNoteLineDetail goodsDispatchNoteLineDetail = new Model.GoodsDispatchNoteLineDetail();
                        goodsDispatchNoteLineDetail.ModifiedUserId = modifiedUserId;
                        goodsDispatchNoteLineDetail.CreationDate = DateTime.Now;

                        line.GoodsDispatchNoteLineDetails.Add(goodsDispatchNoteLineDetail);

                    }
                }
                else
                {
                    var requiredQty = line.Quantity;
                    var transferQty = 0;

                    if (requiredQty > 0)
                        throw new Exception("Not enough loading plan detail lines for " + product.ProductDescription);
                }
            }

            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertPurchaseReturnAsync(int purchaseReturnId, int? modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.PurchaseReturn purchaseReturn = await _purchaseReturnRepository.GetToConvertByIdAsync(purchaseReturnId);

            if (purchaseReturn.StatusEnum == (byte)PurchaseReturn.Status.Converted)
                throw new Exception("Already converted.");

            IEnumerable<Model.PurchaseReturnLine> line = await _purchaseReturnLineRepository.GetPurchaseReturnLinesAsync(purchaseReturnId);

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(purchaseReturn);

            goodsDispatchNote.GoodsDispatchNoteLines = _mapper.Map<ICollection<Model.GoodsDispatchNoteLine>>(line);

            // Task ID - 2899
            //foreach (var gdnLine in goodsDispatchNote.GoodsDispatchNoteLines)
            //{
            //    IEnumerable<Model.PurchaseReturnLine> lineDetails = await _purchaseReturnLineRepository.GetPurchaseReturnLineDetailsAsync(purchaseReturnId, gdnLine.ProductId.Value);

            //    foreach (var detail in lineDetails)
            //    {
            //        Model.GoodsDispatchNoteLineDetail gdnLineDetail = new Model.GoodsDispatchNoteLineDetail();
            //        gdnLineDetail.GoodsDispatchNoteLineId = gdnLine.GoodsDispatchNoteLineId;
            //        gdnLineDetail.WarehouseId = detail.WarehouseId;
            //        gdnLineDetail.Quantity = detail.Quantity;
            //        gdnLineDetail.ModifiedUserId = modifiedUserId;
            //        gdnLineDetail.CreationDate = DateTime.Now;

            //        gdnLine.GoodsDispatchNoteLineDetails.Add(gdnLineDetail);
            //    }
            //}

            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            purchaseReturn.StatusEnum = (byte)PurchaseReturn.Status.Converted;
            purchaseReturn.ModifiedUserId = modifiedUserId;

            await _purchaseReturnRepository.ConvertAsync(purchaseReturn);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertInboundLoanAsync(int loanOrderId, int? modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.LoanOrder loanOrder = await _inboundLoanRepository.GetByIdAsync(loanOrderId);

            if (loanOrder.StatusEnum == (byte)LoanOrder.Status.ConvertedToGDN)
                throw new Exception("Already converted.");

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(loanOrder);
            goodsDispatchNote.GoodsDispatchNoteLines = _mapper.Map<ICollection<Model.GoodsDispatchNoteLine>>(loanOrder.LoanOrderLines);

            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            loanOrder.StatusEnum = (byte)LoanOrder.Status.ConvertedToGDN;
            loanOrder.ModifiedUserId = modifiedUserId;

            await _inboundLoanRepository.ConvertToGDNAsync(loanOrder);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertOutboundLoanAsync(int loanOrderId, int? modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.LoanOrder loanOrder = await _outboundLoanRepository.GetByIdAsync(loanOrderId);

            if (loanOrder.StatusEnum == (byte)LoanOrder.Status.ConvertedToGDN)
                throw new Exception("Already converted.");

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(loanOrder);
            goodsDispatchNote.GoodsDispatchNoteLines = _mapper.Map<ICollection<Model.GoodsDispatchNoteLine>>(loanOrder.LoanOrderLines);
            goodsDispatchNote.RefDocTypeEnum = (byte)DocumentType.OutboundLoanRequest;


            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            loanOrder.StatusEnum = (byte)LoanOrder.Status.ConvertedToGDN;
            loanOrder.ModifiedUserId = modifiedUserId;

            await _outboundLoanRepository.ConvertToGDNAsync(loanOrder);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertSubContractOrderAsync(int subContractOrderId, int? modifiedUserId, DocumentType documentType)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.SubContractOrder subContractOrder = await _subContractOrderRepository.GetByIdToConvertAsync(subContractOrderId);

            if (subContractOrder.StatusEnum == (byte)SubContractOrder.Status.Converted)
                throw new Exception("Already converted.");

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(subContractOrder);
            goodsDispatchNote.GoodsDispatchNoteLines = _mapper.Map<ICollection<Model.GoodsDispatchNoteLine>>(subContractOrder.SubContractOrderLines);
            goodsDispatchNote.RefDocTypeEnum = (byte)documentType;

            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            subContractOrder.StatusEnum = (byte)SubContractOrder.Status.Converted;
            subContractOrder.ModifiedUserId = modifiedUserId;

            await _subContractOrderRepository.ConvertAsync(subContractOrder);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertInboundSubContractOrderAsync(int subContractOrderId, int? modifiedUserId, DocumentType documentType)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.SubContractOrder subContractOrder = await _subContractOrderRepository.GetByIdToConvertAsync(subContractOrderId);

            if (subContractOrder.StatusEnum == (byte)SubContractOrder.Status.Converted)
                throw new Exception("Already converted.");

            var gdnLines = new List<Model.GoodsDispatchNoteLine>();

            foreach (var line in subContractOrder.SubContractOrderLines)
            {
                if (line.TypeEnum == (byte)Domain.Entities.Procurement.SubContractOrderLine.Type.IssuedItem)
                {
                    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, (int)(line.DocUnitOfMeasureId ?? line.BaseUnitOfMeasureId));

                    var goodsDispatchNoteLine = new Model.GoodsDispatchNoteLine
                    {
                        ProductId = line.ProductId,
                        BaseUnitOfMeasureId = line.Product.DefaultUnitOfMeasureId,
                        DocUnitOfMeasureId = line.Product.DefaultUnitOfMeasureId,
                        Quantity = line.Quantity,
                        QuantityInBase = Convert.ToInt64(line.Quantity * productUOM.Conversion),
                        Price = 0,
                        CreationDate = DateTime.Now,
                        CreatedUserId = modifiedUserId
                    };

                    gdnLines.Add(goodsDispatchNoteLine);
                }
            }

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(subContractOrder);
            goodsDispatchNote.GoodsDispatchNoteLines = gdnLines;
            goodsDispatchNote.RefDocTypeEnum = (byte)documentType;
            goodsDispatchNote.CurrencyId = 79; // LKR


            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            subContractOrder.StatusEnum = (byte)SubContractOrder.Status.Converted;
            subContractOrder.ModifiedUserId = modifiedUserId;

            await _subContractOrderRepository.ConvertAsync(subContractOrder);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertExchangeOrderAsync(int exchangeOrderId, int? modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.ExchangeOrder exchangeOrder = await _exchangeOrderRepository.GetByIdToConvertAsync(exchangeOrderId);

            if (exchangeOrder.StatusEnum == (byte)ExchangeOrder.Status.Converted)
                throw new Exception("Already converted.");

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(exchangeOrder);
            goodsDispatchNote.GoodsDispatchNoteLines = _mapper.Map<ICollection<Model.GoodsDispatchNoteLine>>(exchangeOrder.ExchangeOrderLines);

            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            exchangeOrder.StatusEnum = (byte)ExchangeOrder.Status.Converted;
            exchangeOrder.ModifiedUserId = modifiedUserId;

            await _exchangeOrderRepository.ConvertAsync(exchangeOrder);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task<int> ConvertShipmentQualityControlAsync(int shipmentQualityControlId, int? modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.ShipmentQualityControl shipmentQualityControl = await _shipmentQualityControlsRepository.GetByIdToConvertAsync(shipmentQualityControlId);

            if (shipmentQualityControl.StatusEnum == (byte)ShipmentQualityControl.Status.Converted)
                throw new Exception("Already converted.");

            Model.GoodsDispatchNote goodsDispatchNote = _mapper.Map<Model.GoodsDispatchNote>(shipmentQualityControl);

            if (shipmentQualityControl.GoodsReceiveNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.OutboundSubContractOrder)
                goodsDispatchNote.GoodsDispatchNoteLines = await GetGDNLinesByOutboundSubContractOrderAsync(shipmentQualityControl.CompanyId.Value, shipmentQualityControl.GoodsReceiveNote.RefDocNumber, modifiedUserId);
            else
                goodsDispatchNote.GoodsDispatchNoteLines = await GetGoodsDispatchNoteLinesAsync(shipmentQualityControl.ShipmentQualityControlLines.ToList(), modifiedUserId);


            await SaveDispatchNoteAsync(goodsDispatchNote, modifiedUserId);

            shipmentQualityControl.StatusEnum = (byte)ShipmentQualityControl.Status.Converted;
            shipmentQualityControl.ModifiedUserId = modifiedUserId;

            await _shipmentQualityControlsRepository.ConvertAsync(shipmentQualityControl);

            transaction.Complete();

            return goodsDispatchNote.GoodsDispatchNoteId;
        }

        private async Task SaveDispatchNoteAsync(Model.GoodsDispatchNote goodsDispatchNote, int? modifiedUserId)
        {
            goodsDispatchNote.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.GoodsDispatchNotes, goodsDispatchNote.CompanyId.Value);
            goodsDispatchNote.CreatedUserId = modifiedUserId;

            var appSettings = await _appSettingsRepository.GetAllAsync(goodsDispatchNote.CompanyId.Value);
            var productIdList = goodsDispatchNote.GoodsDispatchNoteLines.Select(p => p.ProductId);
            var warehouseIdList = goodsDispatchNote.GoodsDispatchNoteLines.Select(p => p.WarehouseId);
            var stockLines = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(productIdList, warehouseIdList);

            goodsDispatchNote.GoodsDispatchNoteLines.ToList().ForEach(async nl =>
            {
                #region Add GDN Line Details
                if (appSettings.IsAutoLoadGdnlineDetails.HasValue && appSettings.IsAutoLoadGdnlineDetails.Value)
                {
                    nl.GoodsDispatchNoteLineDetails = new List<Model.GoodsDispatchNoteLineDetail>();

                    var product =  _productRepository.FindById(nl.ProductId.Value);

                    var warehouseProducts = from wp in stockLines
                                            where wp.ProductId == nl.ProductId
                                                && wp.WarehouseId == nl.WarehouseId
                                                && wp.UnitOfMeasureId == nl.BaseUnitOfMeasureId
                                                && wp.OnHandQuantity > 0
                                            select wp;

                    var productUOM = _productUnitOfMeasuresRepository.Get(nl.ProductId.Value, nl.DocUnitOfMeasureId.Value);
                    decimal? reqQty = nl.Quantity;

                    foreach (var stockLine in warehouseProducts)
                    {
                        var onHandQty = stockLine.OnHandQuantity / productUOM.Conversion;

                        if (onHandQty > reqQty)
                        {
                            var gdnLineDetails = new Model.GoodsDispatchNoteLineDetail
                            {
                                WarehouseId = nl.WarehouseId,
                                SerialNumber = stockLine.SerialNumber,
                                BatchNumber = stockLine.BatchNumber,
                                ProductExpiryDate = stockLine.ProductExpiryDate,
                                LotNumber = stockLine.LotNumber,
                                WarrantyDate = stockLine.WarrantyDate,
                                Quantity = reqQty,
                                CreatedUserId = modifiedUserId,
                                CreationDate = DateTime.Now
                            };

                            nl.GoodsDispatchNoteLineDetails.Add(gdnLineDetails);

                            reqQty = 0;
                        }
                        else
                        {
                            var gdnLineDetails = new Model.GoodsDispatchNoteLineDetail
                            {
                                WarehouseId = nl.WarehouseId,
                                SerialNumber = stockLine.SerialNumber,
                                BatchNumber = stockLine.BatchNumber,
                                ProductExpiryDate = stockLine.ProductExpiryDate,
                                LotNumber = stockLine.LotNumber,
                                WarrantyDate = stockLine.WarrantyDate,
                                Quantity = onHandQty,
                                CreatedUserId = modifiedUserId,
                                CreationDate = DateTime.Now
                            };

                            nl.GoodsDispatchNoteLineDetails.Add(gdnLineDetails);

                            reqQty -= onHandQty;
                        }

                        if (reqQty == 0)
                            break;
                    }

                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }

                } 
                #endregion

                nl.ModifiedUserId = null;
                nl.CreatedUserId = modifiedUserId;
                nl.CreationDate = DateTime.Now;
            });

            await _goodsDispatchNoteRepository.SaveAsync(goodsDispatchNote);
        }

        private async Task<List<Model.GoodsDispatchNoteLine>> GetGoodsDispatchNoteLinesAsync(List<Model.ShipmentQualityControlLine> shipmentQualityControlLines, int? modifiedUserId)
        {
            List<Model.GoodsDispatchNoteLine> goodsDispatchNoteLines = shipmentQualityControlLines.Select(sqcl => new Model.GoodsDispatchNoteLine()
            {
                ProductId = sqcl.ProductId,
                DocUnitOfMeasureId = sqcl.DocUnitOfMeasureId,
                BaseUnitOfMeasureId = sqcl.BaseUnitOfMeasureId
            }).Distinct().ToList();
            var goodsReceiveNoteLineDetails = await _goodsReceiveNoteLineDetailsRepository.GetByIds(shipmentQualityControlLines.Select(l => l.GoodsReceiveNoteLineDetailId ?? 0));

            goodsDispatchNoteLines.ForEach(gdnl =>
            {
                var goodsReceiveNoteLine = new Model.GoodsReceiveNoteLine();
                var goodsDispatchNoteLineDetails = new List<Model.GoodsDispatchNoteLineDetail>();
                var shipmentQualityControlLinesByProduct = shipmentQualityControlLines.Where(sqcl => sqcl.ProductId == gdnl.ProductId).ToList();

                shipmentQualityControlLinesByProduct.ToList().ForEach(sqcl =>
                {
                    Model.GoodsReceiveNoteLineDetail goodsReceiveNoteLineDetail = goodsReceiveNoteLineDetails.FirstOrDefault(ld => ld.GoodsReceiveNoteLineDetailId == sqcl.GoodsReceiveNoteLineDetailId);

                    if (goodsReceiveNoteLineDetail != null)
                    {
                        goodsReceiveNoteLine = goodsReceiveNoteLineDetail.GoodsReceiveNoteLine;

                        var goodsDispatchNoteLineDetail = new Model.GoodsDispatchNoteLineDetail
                        {
                            BatchNumber = sqcl.BatchNumber,
                            SerialNumber = sqcl.SerialNumber,
                            ModifiedUserId = modifiedUserId,
                            CreationDate = DateTime.Now,
                            Quantity = (sqcl.Quantity ?? 0) - (sqcl.RejectedQuantity ?? 0),
                            LotNumber = sqcl.LotNumber,
                            WarehouseId = goodsReceiveNoteLineDetail.WarehouseId,
                            WarrantyDate = goodsReceiveNoteLineDetail.WarrantyDate
                        };

                        goodsDispatchNoteLineDetails.Add(goodsDispatchNoteLineDetail);
                    }
                });

                if (goodsReceiveNoteLine != null)
                {
                    gdnl.Price = goodsReceiveNoteLine.Price;
                    gdnl.UnitCost = goodsReceiveNoteLine.UnitCost;
                    gdnl.WarrantyDate = goodsReceiveNoteLine.WarrantyDate;
                    gdnl.DiscountPct = goodsReceiveNoteLine.DiscountPct;
                    gdnl.DiscountValue = goodsReceiveNoteLine.DiscountValue;
                    gdnl.TaxValue = goodsReceiveNoteLine.TaxValue;
                    gdnl.TaxGroupId = goodsReceiveNoteLine.TaxGroupId;
                }

                gdnl.Quantity = goodsDispatchNoteLineDetails.Sum(gdnld => gdnld.Quantity);
                gdnl.GrossValue = gdnl.Quantity * gdnl.Price ?? 0;
                gdnl.NetValue = gdnl.GrossValue - (gdnl.DiscountValue ?? 0 + gdnl.TaxValue ?? 0);
                gdnl.CreationDate = DateTime.Now;
                gdnl.CreatedUserId = modifiedUserId;
                gdnl.GoodsDispatchNoteLineDetails = goodsDispatchNoteLineDetails;
            });

            return goodsDispatchNoteLines;
        }

        private async Task<List<Model.GoodsDispatchNoteLine>> GetGDNLinesByOutboundSubContractOrderAsync(int companyId, string refDocNumber, int? modifiedUserId)
        {
            Model.SubContractOrder subContractOrder = await _subContractOrderRepository.GetByDocNumberAsync(companyId, refDocNumber);

            var gdnLines = new List<Model.GoodsDispatchNoteLine>();

            if (subContractOrder.SubContractOrderLines != null)
            {
                foreach (var line in subContractOrder.SubContractOrderLines)
                {
                    if (line.TypeEnum == (byte)Domain.Entities.Procurement.SubContractOrderLine.Type.FinishedItem)
                    {
                        var goodsDispatchNoteLine = new Model.GoodsDispatchNoteLine
                        {
                            Price = 0,
                            UnitCost = 0,
                            ProductId = line.ProductId,
                            BaseUnitOfMeasureId = line.Product.DefaultUnitOfMeasureId,
                            DocUnitOfMeasureId = line.DocUnitOfMeasureId,
                            Quantity = line.Quantity,
                            CreationDate = DateTime.Now,
                            CreatedUserId = modifiedUserId,
                        };
                        gdnLines.Add(goodsDispatchNoteLine);
                    }
                }
            }
            return gdnLines;
        }

        private async Task<IEnumerable<Model.GeneralLedgerLine>> GetLedgerLinesAsync(Model.GoodsDispatchNote goodsDispatchNote, Dictionary<int, decimal> totalCostOfProducts)
        {
            int baseCurrencyId = 79;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            byte? refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;

            if (refDocTypeEnum == (byte)DocumentType.ShipmentQC)
            {
                Model.GoodsReceiveNote goodsReceiveNote = (await _shipmentQualityControlsRepository.GetByDocNumberAsync(goodsDispatchNote.CompanyId.Value, goodsDispatchNote.RefDocNumber)).GoodsReceiveNote;

                if (goodsReceiveNote.RefDocTypeEnum == (byte)DocumentType.InboundLoanRequest || goodsReceiveNote.RefDocTypeEnum == (byte)DocumentType.OutboundSubContractOrder)
                    refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;
            }

            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = goodsDispatchNote.CompanyId;
                li.CreationDate = DateTime.Now;
                li.Date = goodsDispatchNote.DocDate;
                li.ModifiedUserId = goodsDispatchNote.ModifiedUserId;
                li.SupplierId = goodsDispatchNote.SupplierId;
                li.CustomerId = goodsDispatchNote.CustomerId;
                li.LinkTxnId = goodsDispatchNote.GoodsDispatchNoteId;
                li.LinkTxnDocNumber = goodsDispatchNote.DocNumber;
                li.LinkTxnDocType = (byte)DocumentType.GoodsDispatchNotes;
                li.LinkSourceDocType = refDocTypeEnum;
                li.CurrencyId = goodsDispatchNote.CurrencyId;
                li.ExchangeRate = goodsDispatchNote.ExchangeRate;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.OriginalAmount = goodsDispatchNote.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (goodsDispatchNote.ExchangeRate ?? 0)) : li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
            });

            return generalLedgerLines;
        }

        private IEnumerable<Model.GeneralLedgerLine> GetGeneralInventoryLedgerLines(IEnumerable<Model.GoodsDispatchNoteLine> goodsDispatchNoteLines, Model.AccountMappingLine accountMappingLine, Dictionary<int, decimal> totalCostOfProducts)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            foreach (Model.GoodsDispatchNoteLine goodsDispatchNoteLine in goodsDispatchNoteLines)
            {
                generalLedgerLines.Add(new Model.GeneralLedgerLine
                {
                    OriginalAmount = totalCostOfProducts[goodsDispatchNoteLine.ProductId.Value]
                });
            }

            return generalLedgerLines.GroupBy(li => li.ChartOfAccountId).Select(g => new Model.GeneralLedgerLine
            {
                ChartOfAccountId = g.Key,
                OriginalAmount = g.Sum(p => p.OriginalAmount),
                IsCr = true
            });
        }
        #endregion

        public async Task ReverseAsync(GoodsDispatchNote goodsDispatchNote)
        {
            await _goodsDispatchNoteRepository.ReverseAsync(goodsDispatchNote.GoodsDispatchNoteId, goodsDispatchNote.ModifiedUserId);
        }

        public async Task<IEnumerable<GoodsDispatchNoteSummary>> GetSummaries(int companyId)
        {
            return await _goodsDispatchNoteRepository.GetSummaries(companyId);
        }

        public async Task<IEnumerable<GoodsDispatchNoteSummary>> GetByCustomer(int customerId)
        {
            return await _goodsDispatchNoteRepository.GetByCustomer(customerId);
        }

        public async Task SendForApprovalAsync(int id, int companyId, int userId)
        {
            Model.GoodsDispatchNote goodsDispatchNoteInDb = await _goodsDispatchNoteRepository.GetByIdWithLinesAsync(id);
            IEnumerable<Model.GoodsDispatchNoteLine> goodsDispatchNoteLines = goodsDispatchNoteInDb.GoodsDispatchNoteLines;

            bool hasLines = goodsDispatchNoteLines.Count() > 0;

            if (!hasLines)
                throw new Exception("Cannot send for approval without lines.");

            if (goodsDispatchNoteInDb.SalesOrderId > 0)
            {
                IEnumerable<Model.GoodsDispatchNoteLine> gdnLines = await _goodsDispatchNoteLineRepository.GetSubmittedBySOId(goodsDispatchNoteInDb.SalesOrderId.Value);

                foreach (var line in goodsDispatchNoteLines)
                {
                    decimal gdnLineQty = Convert.ToDecimal(gdnLines.Where(p => p.ProductId == line.ProductId && p.Price == line.Price).Sum(p => p.Quantity ?? 0));

                }
            }

            using var transactionScope = new TransactionScope(
                            TransactionScopeOption.Required,
                            new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted, Timeout = new TimeSpan(0, 30, 0) },
                            TransactionScopeAsyncFlowOption.Enabled);
            //using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (var line in goodsDispatchNoteLines)
            {
                IEnumerable<Model.GoodsDispatchNoteLineDetail> details = line.GoodsDispatchNoteLineDetails;
                if (details.Count() == 0)
                    throw new Exception("Line Details Not Found");

                if (line.Quantity != details.Sum(p => p.Quantity))
                    throw new Exception("Sum of the line detail qty must be equal to the GDN line qty");

                foreach (var item in details)
                {
                    var warehouseProducts = await _warehouseProductsRepository.GetProductDetails(item.WarehouseId.Value, line.ProductId.Value, item.SerialNumber, item.BatchNumber);
                    decimal reqQty = item.Quantity.Value;

                    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);

                    long qty = Convert.ToInt64(reqQty * (productUOM.Conversion ?? 0));

                    long transferQty = 0;
                    foreach (var stockLine in warehouseProducts)
                    {
                        if (stockLine.OnHandQuantity > qty)
                        {
                            stockLine.OnHandQuantity -= qty;
                            stockLine.AllocatedQuantity += qty;
                            transferQty = qty;
                            reqQty = 0;
                        }
                        else
                        {
                            reqQty -= stockLine.OnHandQuantity.Value;
                            transferQty = stockLine.OnHandQuantity.Value;
                            stockLine.AllocatedQuantity += stockLine.OnHandQuantity.Value;
                            stockLine.OnHandQuantity = 0;
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        if (reqQty == 0)
                            break;
                    }
                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + line.Product.ProductDescription);
                    }
                    await _warehouseProductsRepository.UpdateRangeAsync(warehouseProducts);
                }
            }

            goodsDispatchNoteInDb.ModifiedUserId = userId;

            await _goodsDispatchNoteRepository.SendForApprovalAsync(id, companyId, userId);

            transactionScope.Complete();

            
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _goodsDispatchNoteRepository.GetForApprovalAsync(companyId, userId, startDate, endDate);
        }

        public async Task UpdateWorkFlowStatusAsync(GoodsDispatchNote goodsDispatchNote)
        {
            await _goodsDispatchNoteRepository.UpdateWorkFlowStatusAsync(goodsDispatchNote.GoodsDispatchNoteId
                , goodsDispatchNote.TxnWorkFlowId.Value
                , goodsDispatchNote.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)goodsDispatchNote.StatusEnum
                , goodsDispatchNote.ModifiedUserId.Value);
        }
    }
}
