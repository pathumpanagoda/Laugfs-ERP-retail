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

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class UserDivisionService : IUserDivisionService
    {
        private readonly IUserDivisionsRepository _userDivisionsRepository;
        private readonly IMapper _mapper;

        public UserDivisionService(IUserDivisionsRepository repository, IMapper mapper)
        {
            _userDivisionsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<UserDivision>>> GetAssignedDivisionsAsync(int userId)
        {
            IEnumerable<Model.UserDivision> items = await _userDivisionsRepository.GetAssignedDivisionsAsync(userId);
            IEnumerable<UserDivision> dataItems = _mapper.Map<IEnumerable<UserDivision>>(items);

            return new Response<IEnumerable<UserDivision>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(IEnumerable<UserDivision> userDivisions)
        {
            try
            {
                var departmentId = userDivisions.First().DepartmentId;
                await _userDivisionsRepository.SaveAsync(departmentId, _mapper.Map<IEnumerable<Model.UserDivision>>(userDivisions));
            }
            catch
            {
                throw;
            }
        }

        public async Task ToggleDefaultAsync(int userDivisionId)
        {
            await _userDivisionsRepository.ToggleDefaultAsync(userDivisionId);
        }

        public async Task ToggleActivationAsync(int userDivisionId)
        {
            await _userDivisionsRepository.ToggleActivationAsync(userDivisionId);
        }
    }
}
