using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Domain.Entities.Manufacturing.MouldProduct;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMouldProductsRepository
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.MouldProduct>> GetAllAsync(int companyId, int mouldId);    
        Task ToggleActivationAsync(int mouldId, int productId, int loggedInUserId);
        Task<bool> CanAddProductToMachineAsync(int? machineId, int? productId, byte dayLightNumber);
    }
}
