using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using static Retail.ERP.Domain.Entities.Administration.AgingBucket;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IAgingBucketService  
    {
        Task<AgingBucket> FindByIdAsync(int agingBucketId);  
        Task<Response<IEnumerable<AgingBucket>>> GetAllAsync(int companyId);
        Task SaveAsync(AgingBucket agingBucket);
        Task SubmitAsync(int agingBucketId, int modifiedUserId);  
        Task ToggleActivationAsync(int id, int loggedInUserId);
    }
}
