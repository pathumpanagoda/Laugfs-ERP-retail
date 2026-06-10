using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IBillOfOperationLineService
    {
        Task<IEnumerable<BillOfOperationLine>> GetAsync(int billOfOperationLineId);
        Task<BillOfOperationLine> AddBillOfOperationLineAsync(BillOfOperationLine billOfOperationLine);
        Task DeleteSecondaryMachineAsync(int id);
    }
}
