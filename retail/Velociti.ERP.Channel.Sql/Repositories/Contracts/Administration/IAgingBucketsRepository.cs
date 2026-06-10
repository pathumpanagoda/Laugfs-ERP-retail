using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Domain.Entities.Administration.AgingBucket;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IAgingBucketsRepository
    {
        Task<AgingBucket> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Administration.AgingBucket>> GetAllAsync(int companyId);  
        Task<AgingBucket> FindByCodeAsync(int companyId, string code);
        Task SaveAsync(AgingBucket agingBucket);
        Task SubmitAsync(int agingBucketId, int modifiedUserId);  
        Task ToggleActivationAsync(int id, int loggedInUserId);
    }
}
