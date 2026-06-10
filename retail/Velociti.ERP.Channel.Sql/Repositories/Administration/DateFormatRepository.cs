using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class DateFormatRepository : IDateFormatRepository
    {
        private readonly MarangoniERPContext _context;

        public DateFormatRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DateFormat>> GetActiveAllAsync()
        {
            return await _context.DateFormats.Where(p => p.ExpiryDate == null).ToListAsync();
        }
    }
}
