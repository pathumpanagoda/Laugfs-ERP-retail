using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Common;
using static Retail.ERP.Domain.Entities.Common.SupportData;

namespace Retail.ERP.Channel.Sql.Services.Common
{
    public class SupportDataService : ISupportDataService
    {
        private readonly ISupportDataRepository _supportDataRepository;
        private readonly IChargeInfoChargeGroupsRepository _chargeInfoChargeGroupsRepository;  
        private readonly IMapper _mapper;

        public SupportDataService(ISupportDataRepository repository
            , IChargeInfoChargeGroupsRepository chargeInfoChargeGroupsRepository
            , IMapper mapper)
        {
            _supportDataRepository = repository;
            _chargeInfoChargeGroupsRepository = chargeInfoChargeGroupsRepository;
            _mapper = mapper;
        }

        public async Task<SupportData> FindByIdAsync(int supportDataId)  
        {
            return _mapper.Map<SupportData>(await _supportDataRepository.FindByIdAsync(supportDataId));
        }
        public async Task<Response<IEnumerable<SupportData>>> GetActiveAllByTypeAsync(int companyId, TypeEnum typeEnum)
        {
            IEnumerable<Model.SupportData> items = await _supportDataRepository.GetActiveAllByTypeAsync(companyId, typeEnum);
            IEnumerable<SupportData> dataItems = _mapper.Map<IEnumerable<SupportData>>(items);

            return new Response<IEnumerable<SupportData>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<SupportData>>> GetAllByTypeAsync(int companyId, TypeEnum typeEnum)
        {
            IEnumerable<Model.SupportData> items = await _supportDataRepository.GetAllByTypeAsync(companyId, typeEnum);
            IEnumerable<SupportData> dataItems = _mapper.Map<IEnumerable<SupportData>>(items.OrderByDescending(p => p.CreationDate));

            return new Response<IEnumerable<SupportData>>() { Data = dataItems, Status = 0 };
        }

        public static string GetTypeName(int ? id)
        {
            SupportData.TypeEnum type = (SupportData.TypeEnum)id;
            string enumName = string.Empty;
            switch (type)
            {
                case SupportData.TypeEnum.PurchaseReturnReason:
                    enumName = "Purchase Return";
                    break;
                case SupportData.TypeEnum.PurchaseRequisitionNoteReason:
                    enumName = "Purchase Requisition Note";
                    break;
                case SupportData.TypeEnum.InboundLoanRequestReason:
                    enumName = "Inbound Loan Request";
                    break;
                case SupportData.TypeEnum.InvoiceReturnReason:
                    enumName = "Invoice Return Reason";
                    break;
                case SupportData.TypeEnum.ExchangeOrderReason:
                    enumName = "Exchange Order (Internal)";
                    break;
                case SupportData.TypeEnum.MaterialRequisitionNoteReason:
                    enumName = "Material Requisition Note (MRN)";
                    break;
                case SupportData.TypeEnum.InternalDispatchReason:
                    enumName = "Internal Dispatch";
                    break;
                case SupportData.TypeEnum.InternalReturnReason:
                    enumName = "Internal Return";
                    break;
                case SupportData.TypeEnum.GoodsDispatchNoteReason:
                    enumName = "Goods Dispatch Note (Shipment)";
                    break;
                case SupportData.TypeEnum.AdviceOfDespatchReason:
                    enumName = "Advice Of Despatch";
                    break;
                case SupportData.TypeEnum.InternalOrderReason:
                    enumName = "Internal Order (Make To Stock)";
                    break;
                case SupportData.TypeEnum.StockAdjustmentReason:
                    enumName = "Stock Adjustment";
                    break;
                default:
                enumName = "";
                    break;
            }

            return enumName;
        }
        public async Task<Response<IEnumerable<SupportData>>> GetActiveAllReasonsAsync(int companyId)
        {
            IEnumerable<Model.SupportData> items = await _supportDataRepository.GetActiveAllReasonsAsync(companyId);

            IEnumerable<SupportData> dataItems = from i in items
                                                 select new SupportData
                                                 {
                                                     CompanyId = i.CompanyId,
                                                     SupportDataId = i.SupportDataId,
                                                     SupportDataCode = i.SupportDataCode,
                                                     SupportDataDescription = i.SupportDataDescription,
                                                     ModifiedUserId = i.ModifiedUserId,
                                                     ExpiryDate = i.ExpiryDate,
                                                     IntegerData = i.IntegerData,
                                                     CreationDate = i.CreationDate,
                                                     SupporDataType = i.TypeEnum,
                                                      TypeName = i.TypeEnum.HasValue ? GetTypeName(i.TypeEnum) :""

                                                 };
              

            return new Response<IEnumerable<SupportData>>() { Data = dataItems, Status = 0 };
        }

        public async Task<IEnumerable<SupportData>> GetChargeGroupsByChargeInformationAsync(int chargeInformationId)
        {
            IEnumerable<Model.ChargeInfoChargeGroup> items = await _chargeInfoChargeGroupsRepository.GetActiveAllByChargeInfoIdAsync(chargeInformationId);
            List<SupportData> dataItems = new List<SupportData>();
            
            foreach (var i in items)
            {
                Model.SupportData supportData = await _supportDataRepository.FindByIdAsync(i.ChargeGroupId);
                SupportData sData = _mapper.Map<SupportData>(supportData);
                dataItems.Add(sData);
            }
            return dataItems.ToList();
        }

        public async Task<IEnumerable<SupportData>> GetActiveAllOverheadInformationsAsync(int companyId)   
        {
            IEnumerable<Model.SupportData> items = await _supportDataRepository.GetActiveAllOverheadInformationsAsync(companyId);  
            List<SupportData> dataItems = new List<SupportData>();

            foreach (var i in items)
            {
                SupportData supportData = new SupportData();
                //Model.SupportData sData = await _supportDataRepository.FindByIdAsync(i.IntegerData.Value);

                supportData.CompanyId = i.CompanyId;
                supportData.SupportDataId = i.SupportDataId;
                supportData.SupportDataCode = i.SupportDataCode;
                supportData.SupportDataDescription = i.SupportDataDescription;
                supportData.ModifiedUserId = i.ModifiedUserId;
                supportData.ExpiryDate = i.ExpiryDate;
                supportData.IntegerData = i.IntegerData;
                supportData.CreationDate = i.CreationDate;
                supportData.SupporDataType = i.TypeEnum;
                //supportData.StringData = sData.SupportDataDescription;

                supportData.StringData = i.IntegerData == (int)Domain.Entities.Common.SupportData.RateTypeEnum.Hourly ? "Hourly"
                                            : i.IntegerData == (int)Domain.Entities.Common.SupportData.RateTypeEnum.PerUnit ? "Per Unit" : "-";


                dataItems.Add(supportData);
            }
            return dataItems.ToList();
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync(TypeEnum typeEnum, int companyId, bool isAll = false)
        {
            IEnumerable<Model.SupportData> items = await _supportDataRepository.GetActiveAllByTypeAsync(companyId, typeEnum);
            List<ShortList> dataItems = _mapper.Map<List<ShortList>>(items);
            
            if(isAll)
            {
                dataItems.Insert(0, new ShortList
                {
                    Id = 0,
                    Description = "-"
                });
            }
            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(TypeEnum typeEnum, SupportData supportData)
        {
            bool isCodeExists = supportData.SupportDataId == default && await _supportDataRepository.FindByCodeAsync(supportData.CompanyId, typeEnum, supportData.SupportDataCode) != null;

            if (isCodeExists)
                throw new Exception("Code already exists.");

            await _supportDataRepository.SaveAsync(typeEnum, _mapper.Map<Model.SupportData>(supportData));
        }

        public async Task ToggleActivationAsync(int id, int loggedInUserId)
        {
            await _supportDataRepository.ToggleActivationAsync(id, loggedInUserId);
        }

    }
}
