using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MachineLinesRepository : IMachineLinesRepository  
    {
        private readonly MarangoniERPContext _context;

        public MachineLinesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<MachineLine>> GetAsync(int machineId)  
        {
            var result = await _context.MachineLines
                            .Include(p => p.Machine)
                            .Include(p => p.OverheadInformation)
                            .Where(p => p.MachineId == machineId).ToListAsync();

            return result;
        }
    }
}
