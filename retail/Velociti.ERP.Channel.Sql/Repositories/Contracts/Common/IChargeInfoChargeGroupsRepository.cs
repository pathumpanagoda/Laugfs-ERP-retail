using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Domain.Entities.Common.SupportData;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface IChargeInfoChargeGroupsRepository  
    {
        Task<IEnumerable<ChargeInfoChargeGroup>> GetActiveAllByChargeInfoIdAsync(int chargeInfoId);  
      
    }
}
