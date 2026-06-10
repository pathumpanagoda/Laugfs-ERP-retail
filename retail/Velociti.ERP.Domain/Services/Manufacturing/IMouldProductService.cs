using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing  
{
    public interface IMouldProductService
    {
        Task<Response<IEnumerable<MouldProduct>>> GetAllAsync(int companyId, int mouldId);  
        Task ToggleActivationAsync(int mouldId, int productId, int loggedInUserId);
    }
}
