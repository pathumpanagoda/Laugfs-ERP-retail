using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class GoodsReceivedNoteService : IGoodsReceivedNoteService
    {
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly ISubContractOrderRepository _subContractOrderRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IBillOfMaterialLinesRepository _billOfMaterialLinesRepository;
        private readonly IShipmentQualityControlsRepository _shipmentQualityControlsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IGoodsDispatchNoteRepository _goodsDispatchNoteRepository;
        private readonly IMapper _mapper;

        public GoodsReceivedNoteService(IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                        , ISubContractOrderRepository subContractOrderRepository
                                        , IDocCodeConfigRepository docCodeConfigRepository
                                        , IBillOfMaterialLinesRepository billOfMaterialLinesRepository
                                        , IShipmentQualityControlsRepository shipmentQualityControlsRepository
                                        , IProductRepository productRepository
                                        , IGoodsDispatchNoteRepository goodsDispatchNoteRepository
                                        , IMapper mapper)
        {
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _subContractOrderRepository = subContractOrderRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _shipmentQualityControlsRepository = shipmentQualityControlsRepository;
            _billOfMaterialLinesRepository = billOfMaterialLinesRepository;
            _productRepository = productRepository;
            _goodsDispatchNoteRepository = goodsDispatchNoteRepository;
            _mapper = mapper;
        }

        public async Task<GoodsReceiveNote> FindByIdAsync(int id)
        {
            var item = await _goodsReceivedNotesRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<GoodsReceiveNote>(item);

            if (item.RefDocTypeEnum == (byte)DocumentType.GoodsDispatchNotes)
            {
                Model.GoodsDispatchNote gdn = await _goodsDispatchNoteRepository.GetByDocNumber(item.CompanyId.Value, item.RefDocNumber);

                dataItem.IsGeneratedFromInboundSubContractOrder = gdn.RefDocTypeEnum == (byte)DocumentType.InboundSubContractOrder;
            }

            return dataItem;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            var items = await _goodsReceivedNotesRepository.GetActivellAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListBySupplierAsync(int supplierId, byte[] statusEnums)
        {
            var items = await _goodsReceivedNotesRepository.GetActiveAllBySupplierAsync(supplierId);
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items.Where(grn => statusEnums.Contains(grn.StatusEnum ?? 0)));

            return dataItems;
        }

        public async Task<IEnumerable<GoodsReceiveNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _goodsReceivedNotesRepository.GetForApprovalAsync(companyId, userId, startDate, endDate);
        }

        public async Task<IEnumerable<ShortList>> GetSubmittedShortListBySupplierAsync(int supplierId)
        {
            var items = await _goodsReceivedNotesRepository.GetActiveAllBySupplierAsync(supplierId);
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items.Where(grn => grn.StatusEnum == (byte)GoodsReceiveNote.Status.Submitted
                                                                                || grn.StatusEnum == (byte)GoodsReceiveNote.Status.SentToQC
                                                                                || grn.StatusEnum == (byte)GoodsReceiveNote.Status.Completed));

            return dataItems;
        }

        public async Task<IEnumerable<GoodsReceiveNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            IEnumerable<GoodsReceiveNote> goodsReceiveNotes = await _goodsReceivedNotesRepository.GetAllAsync(companyId, userId, startDate, endDate);
            IEnumerable<int?> grnIds = goodsReceiveNotes.Select(grn => (int?)grn.GoodsReceiveNoteId);
            IEnumerable<Model.ShipmentQualityControl> shipmentQualityControls = await _shipmentQualityControlsRepository.GetByGRNIdsAsync(grnIds);
            IEnumerable<int?> txnIds = shipmentQualityControls.Where(sqc => sqc.StatusEnum != (byte)ShipmentQualityControl.Status.Reversed
                                                                         && sqc.StatusEnum != (byte)ShipmentQualityControl.Status.Cancelled
                                                                         && sqc.StatusEnum != (byte)ShipmentQualityControl.Status.New)
                                                              .Select(sqc => (int?)sqc.ShipmentQualityControlId);
            foreach (GoodsReceiveNote goodsReceiveNote in goodsReceiveNotes)
            {
                Model.ShipmentQualityControl shipmentQualityControl = shipmentQualityControls.FirstOrDefault(sqc => sqc.GoodsReceiveNoteId == goodsReceiveNote.GoodsReceiveNoteId);

                goodsReceiveNote.FinalValueInBaseCurrency = goodsReceiveNote.FinalValue * goodsReceiveNote.ExchangeRate;
            }

            return goodsReceiveNotes;
        }

        // New GetAllBySupplierAsync method
        public async Task<IEnumerable<GoodsReceiveNote>> GetAllBySupplierAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int supplierId)
        {
            IEnumerable<GoodsReceiveNote> goodsReceiveNotes = await _goodsReceivedNotesRepository.GetAllBySupplierAsync(companyId, userId, startDate, endDate, supplierId);
            IEnumerable<int?> grnIds = goodsReceiveNotes.Select(grn => (int?)grn.GoodsReceiveNoteId);
            IEnumerable<Model.ShipmentQualityControl> shipmentQualityControls = await _shipmentQualityControlsRepository.GetByGRNIdsAsync(grnIds);
            IEnumerable<int?> txnIds = shipmentQualityControls.Where(sqc => sqc.StatusEnum != (byte)ShipmentQualityControl.Status.Reversed
                                                                 && sqc.StatusEnum != (byte)ShipmentQualityControl.Status.Cancelled
                                                                 && sqc.StatusEnum != (byte)ShipmentQualityControl.Status.New)
                                                      .Select(sqc => (int?)sqc.ShipmentQualityControlId);
            foreach (GoodsReceiveNote goodsReceiveNote in goodsReceiveNotes)
            {
                Model.ShipmentQualityControl shipmentQualityControl = shipmentQualityControls.FirstOrDefault(sqc => sqc.GoodsReceiveNoteId == goodsReceiveNote.GoodsReceiveNoteId);
                goodsReceiveNote.FinalValueInBaseCurrency = goodsReceiveNote.FinalValue * goodsReceiveNote.ExchangeRate;
            }

            return goodsReceiveNotes;
        }

        public async Task SaveAsync(GoodsReceiveNote goodsReceiveNote)
        {
            await _goodsReceivedNotesRepository.SaveAsync(_mapper.Map<Model.GoodsReceiveNote>(goodsReceiveNote));
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            await _goodsReceivedNotesRepository.CancelAsync(id, modifiedUserId);
        }

        public async Task<int> SubmitAsync(int id, int modifiedUserId)
        {
            int baseCurrencyId = 79;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            Model.GoodsReceiveNote goodsReceiveNote = await _goodsReceivedNotesRepository.GetByIdWithLinesAsync(id);

            if (goodsReceiveNote.StatusEnum == (byte)GoodsReceiveNote.Status.Submitted)
                throw new Exception("Transaction already submitted.");

            if (String.IsNullOrEmpty(goodsReceiveNote.InvoiceNumber))
                throw new Exception("Plesae enter an invoice number.");
            if (goodsReceiveNote.ShipmentOriginatedDate == default)
                throw new Exception("Plesae select a shipment originated date.");
            if (goodsReceiveNote.DepartmentId == default)
                throw new Exception("Plesae select a department.");
            if (goodsReceiveNote.NetValue == default)
                throw new Exception("GRN cannot submit without values.");

            if (goodsReceiveNote.FinalValue > 0 && goodsReceiveNote.RefDocTypeEnum.HasValue)
                generalLedgerLines = await GetGeneralLedgerLinesAsync(goodsReceiveNote);

            //var strategy = _context.Database.CreateExecutionStrategy();
            //await strategy.Execute(async () =>
            //{
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    li.CompanyId = goodsReceiveNote.CompanyId;
                    li.CreationDate = DateTime.Now;
                    li.DepartmentId = goodsReceiveNote.DepartmentId;
                    li.Date = goodsReceiveNote.DocDate;
                    li.ModifiedUserId = modifiedUserId;
                    li.SupplierId = goodsReceiveNote.SupplierId;
                    li.CustomerId = goodsReceiveNote.CustomerId;
                    li.LinkTxnId = goodsReceiveNote.GoodsReceiveNoteId;
                    li.LinkTxnDocNumber = goodsReceiveNote.DocNumber;
                    li.LinkTxnDocType = (byte)DocumentType.GRN;
                    li.CurrencyId = goodsReceiveNote.CurrencyId;
                    li.ExchangeRate = goodsReceiveNote.ExchangeRate;
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    li.OriginalAmount = goodsReceiveNote.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (goodsReceiveNote.ExchangeRate ?? 0)) : li.OriginalAmount;
                    li.BalanceAmount = li.OriginalAmount;
                });

            }

            goodsReceiveNote.ModifiedUserId = modifiedUserId;
            int returnInt = await _goodsReceivedNotesRepository.SubmitAsync(goodsReceiveNote);

            transaction.Complete();

            return returnInt;
            // });

            // return 0;
        }

        public async Task<int> ConvertToShipmentQCAsync(int id, int modifiedUserId)
        {
            return await _goodsReceivedNotesRepository.ConvertToShipmentQCAsync(id, modifiedUserId);
        }

        public async Task SendForApprovalAsync(int grnId, int companyId, int userId)
        {
            await _goodsReceivedNotesRepository.SendForApprovalAsync(grnId, companyId, userId);
        }

        public async Task UpdateWorkFlowStatusAsync(GoodsReceiveNote goodsReceiveNote)
        {
            await _goodsReceivedNotesRepository.UpdateWorkFlowStatusAsync(goodsReceiveNote.GoodsReceiveNoteId
                , goodsReceiveNote.TxnWorkFlowId.Value
                , goodsReceiveNote.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)goodsReceiveNote.StatusEnum
                , goodsReceiveNote.ModifiedUserId.Value);
        }
        public async Task ReverseAsync(int id, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();

            Model.GoodsReceiveNote goodsReceiveNote = await _goodsReceivedNotesRepository.GetByIdWithLinesAsync(id);

            if (goodsReceiveNote.FinalValue > 0 && goodsReceiveNote.RefDocTypeEnum.HasValue)


                if (generalLedgerLines.Count > 0)
                {
                    generalLedgerLines.ForEach(li =>
                    {
                        generalLedgerLine = new Model.GeneralLedgerLine();
                        generalLedgerLine.CompanyId = goodsReceiveNote.CompanyId;
                        generalLedgerLine.CreationDate = DateTime.Now;
                        generalLedgerLine.Date = goodsReceiveNote.DocDate;
                        generalLedgerLine.ModifiedUserId = modifiedUserId;
                        generalLedgerLine.SupplierId = goodsReceiveNote.SupplierId;
                        generalLedgerLine.CustomerId = goodsReceiveNote.CustomerId;
                        generalLedgerLine.LinkTxnId = goodsReceiveNote.GoodsReceiveNoteId;
                        generalLedgerLine.LinkTxnDocNumber = goodsReceiveNote.DocNumber;
                        generalLedgerLine.LinkTxnDocType = (byte)DocumentType.GRNReversal;
                        generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                        generalLedgerLine.CurrencyId = goodsReceiveNote.CurrencyId;
                        generalLedgerLine.ExchangeRate = goodsReceiveNote.ExchangeRate;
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

            await _goodsReceivedNotesRepository.ReverseAsync(id, modifiedUserId);

        }

        public async Task<int> ConvertSubContractOrderAsync(int subContractOrderId, int? modifiedUserId, DocumentType documentType)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.SubContractOrder subContractOrder = await _subContractOrderRepository.GetByIdToConvertAsync(subContractOrderId);

            if (subContractOrder.StatusEnum == (byte)Domain.Entities.Procurement.SubContractOrder.Status.Converted)
                throw new Exception("Already converted.");

            var grnLines = new List<Model.GoodsReceiveNoteLine>();

            var goodsReceiveNote = new Model.GoodsReceiveNote
            {
                CompanyId = subContractOrder.CompanyId,
                SupplierId = subContractOrder.SupplierId,
                CustomerId = subContractOrder.CustomerId,
                RefDocNumber = subContractOrder.DocNumber,
                RefDocTypeEnum = (byte)documentType
            };

            foreach (Model.SubContractOrderLine line in subContractOrder.SubContractOrderLines)
            {
                if (line.TypeEnum == (byte)Domain.Entities.Procurement.SubContractOrderLine.Type.IssuedItem)
                {
                    var goodsReceiveNoteLine = new Model.GoodsReceiveNoteLine
                    {
                        ProductId = line.ProductId,
                        BaseUnitOfMeasureId = line.Product.DefaultUnitOfMeasureId,
                        DocUnitOfMeasureId = line.DocUnitOfMeasureId,
                        Quantity = line.Quantity,
                        Price = 0
                    };
                    grnLines.Add(goodsReceiveNoteLine);
                }
            }

            goodsReceiveNote.GoodsReceiveNoteLines = grnLines;

            await SaveGRNAsync(goodsReceiveNote, modifiedUserId);

            subContractOrder.StatusEnum = (byte)Domain.Entities.Procurement.SubContractOrder.Status.Converted;
            subContractOrder.ModifiedUserId = modifiedUserId;

            await _subContractOrderRepository.ConvertAsync(subContractOrder);

            transaction.Complete();

            return goodsReceiveNote.GoodsReceiveNoteId;
        }

        private async Task SaveGRNAsync(Model.GoodsReceiveNote goodsReceiveNote, int? modifiedUserId)
        {
            goodsReceiveNote.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.GRN, goodsReceiveNote.CompanyId.Value);
            goodsReceiveNote.DocDate = DateTime.Now;
            goodsReceiveNote.CreatedUserId = modifiedUserId;

            goodsReceiveNote.GoodsReceiveNoteLines.ToList().ForEach(nl =>
            {
                nl.ModifiedUserId = null;
                nl.CreatedUserId = modifiedUserId;
                nl.CreationDate = DateTime.Now;
            });

            await _goodsReceivedNotesRepository.SaveNewAsync(goodsReceiveNote);
        }

        private async Task<List<Model.GeneralLedgerLine>> GetGeneralLedgerLinesAsync(Model.GoodsReceiveNote goodsReceiveNote)
        {
            DocumentType refDocType = (DocumentType)goodsReceiveNote.RefDocTypeEnum;
            string generalLedgerAccountType = string.Empty;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            if (refDocType == DocumentType.GoodsDispatchNotes)
            {
                Model.GoodsDispatchNote goodsDispatchNote = await _goodsDispatchNoteRepository.GetGoodsDispatchNoteByDocNumber(goodsReceiveNote.CompanyId.Value, goodsReceiveNote.RefDocNumber);

                if (goodsDispatchNote.RefDocTypeEnum == (byte)DocumentType.ExchangeOrder ||
                    goodsDispatchNote.RefDocTypeEnum == (byte)DocumentType.OutboundLoanRequest ||
                    goodsDispatchNote.RefDocTypeEnum == (byte)DocumentType.InboundSubContractOrder)
                    refDocType = (DocumentType)goodsDispatchNote.RefDocTypeEnum;
            }

            switch (refDocType)
            {
                case DocumentType.PurchaseOrder:
                    {
                        generalLedgerAccountType = "Goods In Transit Vendor";
                    }
                    break;
                case DocumentType.InboundLoanRequest:
                case DocumentType.OutboundLoanRequest:
                    {
                        generalLedgerAccountType = "Goods In Transit Material Loan";
                    }
                    break;
                case DocumentType.ExchangeOrder:
                    {
                        generalLedgerAccountType = "Exchange Order Control";
                    }
                    break;
                case DocumentType.OutboundSubContractOrder:
                    {
                        generalLedgerAccountType = "Sub Contract Orders Control Outbound";
                    }
                    break;
                case DocumentType.InboundSubContractOrder:
                    {
                        generalLedgerAccountType = "Sub Contract Orders Control Inbound";
                    }
                    break;
                case DocumentType.SalesReturn:
                    {
                        generalLedgerAccountType = "Goods In Transit Customer";
                    }
                    break;
                default:
                    return generalLedgerLines;
            }


            return generalLedgerLines;
        }
    }
}
