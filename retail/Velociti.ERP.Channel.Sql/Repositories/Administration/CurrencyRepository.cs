using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Model;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly MarangoniERPContext _context;

        public CurrencyRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<Currency> FindByIdAsync(int currencyId)
        {
            return await _context.Currencies.FirstOrDefaultAsync(c => c.CurrencyId == currencyId);
        }

        public async Task<Currency> FindByCodeAsync(string code)
        {
            return await _context.Currencies.FirstOrDefaultAsync(c => c.CurrencyCode == code);
        }

        public async Task<IEnumerable<Currency>> GetActiveAllAsync()
        {
            return await _context.Currencies.Where(p=> p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Currency>> GetAllAsync()
        {
            return await _context.Currencies.ToListAsync();
        }

        public async Task SaveAsync(Currency currency)
        {
            if (currency.CurrencyId == default)
            {
                currency.CreationDate = DateTime.Now;
                await _context.Currencies.AddAsync(currency);
            }
            else
            {
                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int id)
        {
            Currency currency = await _context.Currencies.FirstAsync(c => c.CurrencyId == id);

            currency.ExpiryDate = currency.ExpiryDate == null ? DateTime.Now : (DateTime?)null;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Currency>> GetByIdsAsync(IEnumerable<int> currencyIds)
        {
            return await _context.Currencies.Where(c => currencyIds.Contains(c.CurrencyId)).ToListAsync();
        }
    }
}
