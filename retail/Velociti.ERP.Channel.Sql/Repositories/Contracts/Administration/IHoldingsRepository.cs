using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IHoldingsRepository
    {
        Task<Holding> FindByIdAsync(int holdingId);
        Task<IEnumerable<Holding>> GetActiveAllAsync();
        Task<Holding> FindByCodeAsync(string code);
        Task SaveAsync(Holding holding);
    }
}
