using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class WorkFlowLineRepository : IWorkFlowLineRepository
    {
        private readonly MarangoniERPContext _context;

        public WorkFlowLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkFlowLine>> GetAsync(int workFlowId)
        {
            var result = await _context.WorkFlowLines
                            .Include(p => p.Designation)
                            .Include(p => p.User).Where(p => p.WorkFlowId == workFlowId).ToListAsync();

            return result;
        }
    }
}
