using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IWarehouseRepository
    {
        Task<IEnumerable<Warehous>> GetAllAsync(int companyId);
        Task<IEnumerable<Warehous>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<Warehous>> GetActiveAllWithOutWIPAsync(int companyId);
        Task<Warehous> FindByIdAsync(int id);
        //Task<Warehous> FindByCodeAsync(string code);
        Task<Warehous> FindByCodeAndCompany(string code, int companyId);
        Task SaveAsync(Warehous warehouse);
        Task ToggleActivationAsync(int warehouseId, int modifiedUserId);
    }
}
