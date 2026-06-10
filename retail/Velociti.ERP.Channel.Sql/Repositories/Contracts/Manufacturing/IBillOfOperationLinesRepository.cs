using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IBillOfOperationLinesRepository
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.BillOfOperationLine>> GetAsync(int billOfOperationId);
        Task<BillOfOperationLine> GetByProductAndMachineAsync(int productId, int machineId);
        Task<BillOfOperationLine> GetActiveByProductAsync(int productId);
        Task<BillOfOperationLine> GetBySequenceNoAsync(int billOfOperationId, int sequenceNo);    
        Task<int> GetMinSequenceNoAsync(int billOfOperationId);
        Task<int> GetMaxSequenceNoAsync(int billOfOperationId);
        Task DeleteSecondaryMachineAsync(int id);
    }
}
