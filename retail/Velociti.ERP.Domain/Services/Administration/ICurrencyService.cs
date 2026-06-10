using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface ICurrencyService
    {
        Task<Response<IEnumerable<Currency>>> GetAllAsync();
        Task<Response<IEnumerable<ShortList>>> GetShortListAsync();
        Task<Currency> FindByIdAsync(int currencyId);
        Task<Currency> FindByCodeAsync(string currencyCode);  
        Task SaveAsync(Currency currency);
        Task ToggleActivationAsync(int id);
    }
}
