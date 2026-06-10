using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class MouldService : IMouldService
    {
        private readonly IMapper _mapper;
        private readonly IMouldRepository _mouldRepository;

        public MouldService(IMapper mapper, IMouldRepository mouldRepository)
        {
            _mapper = mapper;
            _mouldRepository = mouldRepository;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Mould> items = await _mouldRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<Mould>> GetAllAsync(int companyId)
        {
            return _mapper.Map<IEnumerable<Mould>>(await _mouldRepository.GetAllAsync(companyId));
        }

        public async Task SaveAsync(Mould mould)
        {
            await _mouldRepository.SaveAsync(_mapper.Map<Model.Mould>(mould));
        }

        public async Task ToggleActivationAsync(Mould mould)
        {
            await _mouldRepository.ToggleActivationAsync(mould.MouldId, mould.ModifiedUserId);
        }
    }
}
