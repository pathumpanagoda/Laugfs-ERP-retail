using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IGoodsReceiveNoteLineDetailService
    {
        Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetAsync(int grnLineId);
        Task<int> SaveListAsync(GRNLineDetailSummary grnLineDetailSummary);
        Task DeleteAsync(int id);
        Task DeleteByGRNLineIdAsync(int grnLineId);
    }
}
