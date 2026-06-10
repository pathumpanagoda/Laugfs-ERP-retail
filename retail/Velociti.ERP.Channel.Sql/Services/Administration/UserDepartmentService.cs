using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;
using System.Linq;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class UserDepartmentService : IUserDepartmentService
    {
        private readonly IUserDepartmentsRepository _userDepartmentsRepository;
        private readonly IMapper _mapper;

        public UserDepartmentService(IUserDepartmentsRepository repository, IMapper mapper)
        {
            _userDepartmentsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<UserDepartment>>> GetAssignedDepartmentsAsync(int userId)
        {
            IEnumerable<Model.UserDepartment> items = await _userDepartmentsRepository.GetAssignedDepartmentsAsync(userId);
            IEnumerable<UserDepartment> dataItems = _mapper.Map<IEnumerable<UserDepartment>>(items);

            return new Response<IEnumerable<UserDepartment>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetAssignedDepartmentsShortListAsync(int userId, int companyId)
        {
            IEnumerable<Model.UserDepartment> items = await _userDepartmentsRepository.GetAssignedDepartmentsAsync(userId);
            var departments = items.Where(p=> p.Department.CompanyId == companyId).Select(p => p.Department).ToList();
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(departments);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(IEnumerable<UserDepartment> userDepartments)
        {
            try
            {
                var companyId = userDepartments.First().CompanyId;
                await _userDepartmentsRepository.SaveAsync(companyId, _mapper.Map<IEnumerable<Model.UserDepartment>>(userDepartments));
            }
            catch
            {
                throw;
            }
        }

        public async Task ToggleDefaultAsync(int userDepartmentId)
        {
            await _userDepartmentsRepository.ToggleDefaultAsync(userDepartmentId);
        }

        public async Task ToggleActivationAsync(int userDepartmentId)
        {
            await _userDepartmentsRepository.ToggleActivationAsync(userDepartmentId);
        }
    }
}
