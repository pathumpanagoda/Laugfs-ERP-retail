using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class DesignationService : IDesignationService
    {
        private readonly IDesignationsRepository _desigationsRepository;
        private readonly IMapper _mapper;

        public DesignationService(IDesignationsRepository repository, IMapper mapper)
        {
            _desigationsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<Designation>>> GetHierarchyAsync(int companyId)
        {
            IEnumerable<Model.Designation> items = await _desigationsRepository.GetHierarchyAsync(companyId);
            IEnumerable<Designation> dataItems = _mapper.Map<IEnumerable<Designation>>(items);

            return new Response<IEnumerable<Designation>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Designation> items = await _desigationsRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(Designation designation)
        {
            bool isCodeExists = designation.DesignationId == default && await _desigationsRepository.FindByCodeAsync(designation.DesignationCode) != null;

            if (isCodeExists)
                throw new Exception("Designation code already exists.");

            await _desigationsRepository.SaveAsync(_mapper.Map<Model.Designation>(designation));
        }

        public async Task ToggleActivationAsync(int id)
        {
            await _desigationsRepository.ToggleActivationAsync(id);
        }
    }
}
