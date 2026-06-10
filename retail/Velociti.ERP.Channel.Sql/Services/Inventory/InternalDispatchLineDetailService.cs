using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class InternalDispatchLineDetailService : IInternalDispatchLineDetailService
    {
        private readonly IMapper _mapper;
        private readonly IInternalDispatchLineDetailRepository _internalDispatchLineDetailRepository;

        public InternalDispatchLineDetailService(IMapper mapper, IInternalDispatchLineDetailRepository internalDispatchLineDetailRepository)
        {
            _mapper = mapper;
            _internalDispatchLineDetailRepository = internalDispatchLineDetailRepository;
        }

        public async Task<IEnumerable<InternalDispatchLineDetail>> GetByHeaderIdAsync(int lineId)
        {
            return _mapper.Map<IEnumerable<InternalDispatchLineDetail>>(await _internalDispatchLineDetailRepository.GetByHeaderIdAsync(lineId));
        }
    }
}
