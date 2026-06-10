using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IMaterialRequisitionNoteLinesRepository
    {
        Task<IEnumerable<MaterialRequisitionNoteLine>> GetAsync(int mrnId);
        Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId);
    }
}
