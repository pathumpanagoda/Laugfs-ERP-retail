using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class TxnLineHistoryRepository : ITxnLineHistoryRepository
    {
        private readonly MarangoniERPContext _context;

        public TxnLineHistoryRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(TxnLineHistory txnLineHistory)
        {
            txnLineHistory.CreationDate = DateTime.Now;

            _context.TxnLineHistories.Add(txnLineHistory);
            await _context.SaveChangesAsync();
        }

        public void Save(TxnLineHistory txnLineHistory)
        {
            txnLineHistory.CreationDate = DateTime.Now;

            _context.TxnLineHistories.Add(txnLineHistory);
            _context.SaveChanges();
        }
    }
}
