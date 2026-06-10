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
    public class QCParameterMappingService : IQCParameterMappingService
    {
        private readonly IQCParameterMappingsRepository _qCParameterMappingsRepository;
        private readonly IMapper _mapper;

        public QCParameterMappingService(IQCParameterMappingsRepository qCParameterMappingsRepository, IMapper mapper)
        {
            _qCParameterMappingsRepository = qCParameterMappingsRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<QcparameterMapping>>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.QcparameterMapping> items = await _qCParameterMappingsRepository.GetAllAsync(companyId);
            IEnumerable<QcparameterMapping> dataItems = _mapper.Map<IEnumerable<QcparameterMapping>>(items);

            return new Response<IEnumerable<QcparameterMapping>>() { Data = dataItems };
        }

        public async Task<Response<QcparameterMapping>> GetByParameterAndProductAsync(int parameterId, int productId)
        {
            Model.QcparameterMapping item = await _qCParameterMappingsRepository.FindAsync(parameterId, productId);
            QcparameterMapping dataItem = _mapper.Map<QcparameterMapping>(item);

            return new Response<QcparameterMapping>() { Data = dataItem };
        }

        public async Task<IEnumerable<ShortList>> GetShortListByProductAsync(int productId, int companyId)  
        {
            IEnumerable<Model.QcparameterMapping> items = await _qCParameterMappingsRepository.GetActiveAllByProductAsync(productId, companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }
        public async Task SaveAsync(QcparameterMapping qcparameterMapping)
        {
            qcparameterMapping.TypeEnum = 1;
             await _qCParameterMappingsRepository.SaveAsync(_mapper.Map<Model.QcparameterMapping>(qcparameterMapping));
        }

        public async Task ToggleActivationAsync(int parameterId, int productId, int modifiedUserId)
        {
            await _qCParameterMappingsRepository.ToggleActivationAsync(parameterId, productId, modifiedUserId);
        }
    }
}
