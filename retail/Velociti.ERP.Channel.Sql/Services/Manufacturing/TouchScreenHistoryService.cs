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
    public class TouchScreenHistoryService : ITouchScreenHistoryService
    {
        private readonly ITouchScreenHistoryRepository _touchScreenHistoryRepository;
        private readonly IMapper _mapper;

        public TouchScreenHistoryService(ITouchScreenHistoryRepository touchScreenHistoryRepository, IMapper mapper)
        {
            _touchScreenHistoryRepository = touchScreenHistoryRepository;
            _mapper = mapper;
        }

        public async Task<List<TouchScreenHistory>> GetByTypeAsync(TouchScreenHistory.TypeEnum typeEnum, int companyId)
        {
            var records = await _touchScreenHistoryRepository.GetByTypeAsync(typeEnum, companyId);

            return records;
        }
    }
}
