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
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentsRepository _departmentsRepository;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentsRepository repository, IMapper mapper)
        {
            _departmentsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Department> FindByIdAsync(int departmentId)
        {
            return _mapper.Map<Department>(await _departmentsRepository.FindByIdAsync(departmentId));
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListForAssignUserAsync(int userId, int companyId)
        {
            IEnumerable<Model.Department> items = await _departmentsRepository.GetForAssignUserAsync(userId, companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Department> items = await _departmentsRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Department> GetDefaultDepartmentAsync(int userId, int companyId)
        {
            var deparment = await _departmentsRepository.GetDefaultDepartmentAsync(userId, companyId);

            var dataItem = _mapper.Map<Department>(deparment);

            return dataItem;
        }
    }
}
