using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class ChargeInfoChargeGroupsRepository : IChargeInfoChargeGroupsRepository
    {
        private readonly MarangoniERPContext _context;

        public ChargeInfoChargeGroupsRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<ChargeInfoChargeGroup>> GetActiveAllByChargeInfoIdAsync(int chargeInfoId)
        {
            return await _context.ChargeInfoChargeGroups.Where(p => p.ChargeInformationId == chargeInfoId && p.ExpiryDate == null).ToListAsync();
        }

    }
}
