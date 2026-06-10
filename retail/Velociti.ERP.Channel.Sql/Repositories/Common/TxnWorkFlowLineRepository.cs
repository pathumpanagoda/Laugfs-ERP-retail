using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class TxnWorkFlowLineRepository : ITxnWorkFlowLineRepository
    {
        private readonly MarangoniERPContext _context;

        public TxnWorkFlowLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Common.TxnWorkFlowLine>> GetWithPendingLinesAsync(int txnWorkFlowId)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Common.TxnWorkFlowLine>("GetTxnWorkFlowStatusLines",
                        new { TxnWorkFlowId = txnWorkFlowId },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }
    }
}
