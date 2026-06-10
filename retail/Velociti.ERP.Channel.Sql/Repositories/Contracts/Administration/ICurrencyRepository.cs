using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface ICurrencyRepository
    {
        Task<IEnumerable<Currency>> GetAllAsync();
        Task<IEnumerable<Currency>> GetActiveAllAsync();
        Task<Currency> FindByIdAsync(int currencyId);
        Task SaveAsync(Currency currency);
        Task<Currency> FindByCodeAsync(string code);
        Task ToggleActivationAsync(int id);
        Task<IEnumerable<Currency>> GetByIdsAsync(IEnumerable<int> currencyIds);
    }
}
