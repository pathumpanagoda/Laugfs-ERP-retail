using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IWarehouseService
    {
        Task<Response<IEnumerable<Warehouse>>> GetAllAsync(int companyId);
        Task<Response<IEnumerable<Warehouse>>> GetAllByCustomerIdAsync(int customerId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, bool isAllWarehouses);
        Task<IEnumerable<ShortList>> GetShortListWithWIPAsync(int companyId, bool isAllWarehouses);
        Task<IEnumerable<ShortList>> GetComapnyDepartmentShortList(int companyId, int departmentId);
        Task<IEnumerable<ShortList>> GetSemiFinishedGoodsShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetFinishedGoodsShortListAsync(int companyId);  
        Task SaveAsync(Warehouse warehouse);
        Task ToggleActivationAsync(int warehouseId, int modifiedUserId);
        Task<IEnumerable<ShortList>> GetShortListVirtualPhysicalAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListByNatureAsync(int companyId, Warehouse.WarehouseNature warehouseNature);
        Task<ShortList> GetShortListByCodeAndCompanyAsync(string code, int companyId);
    }
}
