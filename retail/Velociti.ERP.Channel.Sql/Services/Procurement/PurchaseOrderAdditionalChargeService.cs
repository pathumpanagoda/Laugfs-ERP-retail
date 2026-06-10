using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseOrderAdditionalChargeService : IPurchaseOrderAdditionalChargeService
    {
        private readonly IMapper _mapper;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;

        public PurchaseOrderAdditionalChargeService(IMapper mapper
                                                   , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository)
        {
            _mapper = mapper;
            _purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
        }

        public async Task<PurchaseOrderAdditionalCharge> GetByPurchaseOrderAsync(int purchaseOrderId)
        {
            return _mapper.Map<PurchaseOrderAdditionalCharge>(await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(purchaseOrderId));
        }
    }
}
