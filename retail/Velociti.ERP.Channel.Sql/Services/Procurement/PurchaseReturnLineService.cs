using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseReturnLineService : IPurchaseReturnLineService
    {
        private readonly IMapper _mapper;
        private readonly IPurchaseReturnLineRepository _purchseReturnLineRepository;

        public PurchaseReturnLineService(IMapper mapper, IPurchaseReturnLineRepository purchseReturnLineRepository)
        {
            _mapper = mapper;
            _purchseReturnLineRepository = purchseReturnLineRepository;
        }

        public async Task<IEnumerable<PurchaseReturnLine>> GetByHeaderIdAsync(int purchaseReturnId)
        {
            return _mapper.Map<IEnumerable<PurchaseReturnLine>>(await _purchseReturnLineRepository.GetByHeaderIdAsync(purchaseReturnId));
        }
    }
}
