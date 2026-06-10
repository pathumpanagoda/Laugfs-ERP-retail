using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class MaterialRequisitionPlanService : IMaterialRequisitionPlanService
    {
        private readonly IMaterialRequisitionPlansRepository _materialRequisitionPlansRepository;

        private readonly IMapper _mapper;

        public MaterialRequisitionPlanService(IMaterialRequisitionPlansRepository materialRequisitionPlansRepository
            , IMapper mapper)
        {
            _materialRequisitionPlansRepository = materialRequisitionPlansRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MaterialRequisitionPlan>> GetAllAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _materialRequisitionPlansRepository.GetAllAsync(startDate, endDate, companyId);

            return items;
        }
    }
}
