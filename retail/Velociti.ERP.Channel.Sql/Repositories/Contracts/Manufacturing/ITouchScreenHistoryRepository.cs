using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface ITouchScreenHistoryRepository
    {
        Task<List<Domain.Entities.Manufacturing.TouchScreenHistory>> GetByTypeAsync(Domain.Entities.Manufacturing.TouchScreenHistory.TypeEnum typeEnum, int companyId);
    }
}
