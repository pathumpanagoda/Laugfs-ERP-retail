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
    public class DivisionService : IDivisionService
    {
        private readonly IDivisionsRepository _divisionsRepository;
        private readonly IMapper _mapper;

        public DivisionService(IDivisionsRepository repository, IMapper mapper)
        {
            _divisionsRepository = repository;
            _mapper = mapper;
        }
        
        public async Task<Response<IEnumerable<ShortList>>> GetShortListForAssignUserAsync(int userId, int departmentId)
        {
            IEnumerable<Model.Division> items = await _divisionsRepository.GetForAssignUserAsync(userId, departmentId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Division> GetSingleDivisionAsync(int divisionId)
        {
            var item = await _divisionsRepository.FindByIdAsync(divisionId);

            return _mapper.Map<Division>(item);
        }
    }
}
