using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ShipmentQualityControlReturnService : IShipmentQualityControlReturnService
    {
        private readonly IMapper _mapper;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly IShipmentQualityControlReturnsRepository _shipmentQualityControlReturnsRepository;
        private readonly IGoodsDispatchNoteRepository _goodsDispatchNoteRepository;

        public ShipmentQualityControlReturnService(IMapper mapper
                                                  , IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                                  , IShipmentQualityControlReturnsRepository shipmentQualityControlReturnsRepository
                                                  , IGoodsDispatchNoteRepository goodsDispatchNoteRepository)
        {
            _mapper = mapper;
            _shipmentQualityControlReturnsRepository = shipmentQualityControlReturnsRepository;
            _goodsDispatchNoteRepository = goodsDispatchNoteRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
        }

        public async Task<ShipmentQualityControlReturn> FindByIdAsync(int id)
        {
            var item = await _shipmentQualityControlReturnsRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<ShipmentQualityControlReturn>(item);

            return dataItem;
        }

        public async Task<IEnumerable<ShipmentQualityControlReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _shipmentQualityControlReturnsRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SubmitAsync(int id, int modifiedUserId)
        {
            int baseCurrencyId = 79;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            byte? refDocTypeEnum = null;

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.ShipmentQualityControlReturn shipmentQualityControlReturn = await _shipmentQualityControlReturnsRepository.FindByIdAsync(id);

            if (shipmentQualityControlReturn.GoodsReceiveNoteId.HasValue)
            {
                Model.GoodsReceiveNote goodsReceiveNote = await _goodsReceivedNotesRepository.FindByIdAsync(shipmentQualityControlReturn.GoodsReceiveNoteId.Value);

                refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;

                if (refDocTypeEnum == (byte)Module.DocumentType.GoodsDispatchNotes)
                {
                    Model.GoodsDispatchNote goodsDispatchNote = await _goodsDispatchNoteRepository.GetGoodsDispatchNoteByDocNumber(goodsReceiveNote.CompanyId.Value, goodsReceiveNote.RefDocNumber);

                    if (goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.OutboundLoanRequest ||
                        goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.InboundSubContractOrder ||
                        goodsDispatchNote.RefDocTypeEnum == (byte)Module.DocumentType.ExchangeOrder)
                        refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;
                }

                generalLedgerLines = await GetGeneralLedgerLinesAsync((Module.DocumentType)refDocTypeEnum, shipmentQualityControlReturn);
            }

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    li.CompanyId = shipmentQualityControlReturn.CompanyId;
                    li.CreationDate = DateTime.Now;
                    li.Date = shipmentQualityControlReturn.DocDate;
                    li.ModifiedUserId = modifiedUserId;
                    li.SupplierId = shipmentQualityControlReturn.SupplierId;
                    li.CustomerId = shipmentQualityControlReturn.CustomerId;
                    li.LinkTxnId = shipmentQualityControlReturn.ShipmentQualityControlReturnId;
                    li.LinkTxnDocNumber = shipmentQualityControlReturn.DocNumber;
                    li.LinkTxnDocType = (byte)Module.DocumentType.ShipmentQCReturn;
                    li.LinkSourceId = shipmentQualityControlReturn.ShipmentQualityControlId;
                    li.LinkSourceDocType = refDocTypeEnum;
                    li.CurrencyId = shipmentQualityControlReturn.CurrencyId;
                    li.ExchangeRate = shipmentQualityControlReturn.ExchangeRate;
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    li.OriginalAmount = shipmentQualityControlReturn.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (shipmentQualityControlReturn.ExchangeRate ?? 0)) : li.OriginalAmount;
                    li.BalanceAmount = li.OriginalAmount;
                });

            }

            shipmentQualityControlReturn.ModifiedUserId = modifiedUserId;

            await _shipmentQualityControlReturnsRepository.SubmitAsync(shipmentQualityControlReturn);

            transactionScope.Complete();
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            await _shipmentQualityControlReturnsRepository.CancelAsync(id, modifiedUserId);
        }

        private async Task<List<Model.GeneralLedgerLine>> GetGeneralLedgerLinesAsync(Module.DocumentType refDocType, Model.ShipmentQualityControlReturn shipmentQualityControlReturn)
        {
            string generalLedgerAccountType = string.Empty;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            

            decimal finalValue = shipmentQualityControlReturn.ShipmentQualityControlReturnLines.Sum(li => li.NetValue ?? 0) + shipmentQualityControlReturn.ShipmentQualityControlReturnLines.Sum(li => li.TaxValue ?? 0);


            return generalLedgerLines;
        }
    }
}
