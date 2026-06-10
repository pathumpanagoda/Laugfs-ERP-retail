using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMouldRepository
    {
        Task SaveAsync(Mould mould);
        Task<IEnumerable<Mould>> GetAllAsync(int companyId);
        Task<IEnumerable<Mould>> GetActiveAllAsync(int companyId);
        Task ToggleActivationAsync(int mouldId, int? modifiedUserId);
    }
}
