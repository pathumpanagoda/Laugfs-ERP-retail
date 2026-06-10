using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class DocCodeConfigService : IDocCodeConfigService
    {
        private readonly IMapper _mapper;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;

        public DocCodeConfigService(IDocCodeConfigRepository docCodeConfigRepository, IMapper mapper)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<DocCodeConfig>>> GetAllAsync()
        {
            IEnumerable<Model.DocCodeConfig> items = await _docCodeConfigRepository.GetAllAsync();
            IEnumerable<DocCodeConfig> dataItems = _mapper.Map<IEnumerable<DocCodeConfig>>(items);

            return new Response<IEnumerable<DocCodeConfig>>() { Data = dataItems };
        }

        public async Task<string> GetNextSequenceNumberAsync(Module.DocumentType documentType, int companyId)
        {
            return await _docCodeConfigRepository.GetNextSequenceNumberAsync(documentType, companyId);
        }

        public async Task SaveAsync(DocCodeConfig docCodeConfig)
        {
            await _docCodeConfigRepository.SaveAsync(_mapper.Map<Model.DocCodeConfig>(docCodeConfig));
        }

        public async Task ToggleActivationAsync(int id, int modifiedUserId)
        {
            await _docCodeConfigRepository.ToggleActivationAsync(id, modifiedUserId);
        }
    }
}
