using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class QCParameterService : IQCParameterService  
    {
        private readonly IQCParametersRepository _qCParametersRepository;
        private readonly IMapper _mapper;

        public QCParameterService(IQCParametersRepository qCParametersRepository, IMapper mapper)
        {
            _qCParametersRepository = qCParametersRepository;
            _mapper = mapper;
        }

        public async Task<Qcparameter> FindByIdAsync(int parameterId)
        {
            return _mapper.Map<Qcparameter>(await _qCParametersRepository.FindByIdAsync(parameterId));
        }

        public async Task<Response<IEnumerable<Qcparameter>>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.Qcparameter> items = await _qCParametersRepository.GetAllAsync(companyId);
            IEnumerable<Qcparameter> dataItems = _mapper.Map<IEnumerable<Qcparameter>>(items);

            return new Response<IEnumerable<Qcparameter>>() { Data = dataItems };
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Qcparameter> items = await _qCParametersRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task SaveAsync(Qcparameter qcparameter)
        {
             await _qCParametersRepository.SaveAsync(_mapper.Map<Model.Qcparameter>(qcparameter));
        }

        public async Task ToggleActivationAsync(int parameterId, int modifiedUserId)
        {
            await _qCParametersRepository.ToggleActivationAsync(parameterId, modifiedUserId);
        }
    }
}
