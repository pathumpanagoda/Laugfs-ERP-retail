using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class QCParametersRepository : IQCParametersRepository  
    {
        private readonly MarangoniERPContext _context;

        public QCParametersRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Qcparameter>> GetActiveAllAsync(int companyId)
        {
            return await _context.Qcparameters.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<Qcparameter> FindByIdAsync(int id)
        {
            return await _context.Qcparameters.FirstOrDefaultAsync(c => c.ParameterId == id);
        }

        public async Task<IEnumerable<Qcparameter>> GetAllAsync(int companyId)
        {
            return await _context.Qcparameters.AsNoTracking().Where(p =>  p.CompanyId == companyId).ToListAsync();
        }

        public async Task ToggleActivationAsync(int parameterId, int modifiedUserId)
        {
            Qcparameter qcparameter = await _context.Qcparameters.FirstAsync(c => c.ParameterId == parameterId);

            qcparameter.ExpiryDate = qcparameter.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            qcparameter.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync(Qcparameter qcparameter)
        {
            if (qcparameter.ParameterId == default)
            {
                qcparameter.CreationDate = DateTime.Now;
                await _context.Qcparameters.AddAsync(qcparameter);
            }
            else
            {
                _context.Qcparameters.Attach(qcparameter);
                _context.Entry(qcparameter).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
