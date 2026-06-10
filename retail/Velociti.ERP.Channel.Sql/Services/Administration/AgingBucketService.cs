using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;
using static Retail.ERP.Domain.Entities.Administration.AgingBucket;

namespace Retail.ERP.Channel.Sql.Services.Administration  
{
    public class AgingBucketService : IAgingBucketService  
    {
        private readonly IAgingBucketsRepository _agingBucketsRepository;  
        private readonly IMapper _mapper;

        public AgingBucketService(IAgingBucketsRepository repository  
            , IMapper mapper)
        {
            _agingBucketsRepository = repository;
            _mapper = mapper;
        }

        public async Task<AgingBucket> FindByIdAsync(int agingBucketId)    
        {
            return _mapper.Map<AgingBucket>(await _agingBucketsRepository.FindByIdAsync(agingBucketId));
        }
        public async Task<Response<IEnumerable<AgingBucket>>> GetAllAsync(int companyId)
        {
            IEnumerable<AgingBucket> dataItems = await _agingBucketsRepository.GetAllAsync(companyId);

            return new Response<IEnumerable<AgingBucket>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(AgingBucket agingBucket)
        {
            if (agingBucket.AgingBucketId == 0)
            {               
                bool isCodeExists = agingBucket.AgingBucketId == default && await _agingBucketsRepository.FindByCodeAsync(agingBucket.CompanyId, agingBucket.Description) != null;

                if (isCodeExists)
                    throw new Exception("Code already exists.");
            }

            agingBucket.StatusEnum = 1;

            await _agingBucketsRepository.SaveAsync(_mapper.Map<Model.AgingBucket>(agingBucket));
        }

        public async Task SubmitAsync(int agingBucketId, int modifiedUserId)
        {
            await _agingBucketsRepository.SubmitAsync(agingBucketId, modifiedUserId);
        }

        public async Task ToggleActivationAsync(int id, int loggedInUserId)
        {
            await _agingBucketsRepository.ToggleActivationAsync(id, loggedInUserId);
        }

    }
}
