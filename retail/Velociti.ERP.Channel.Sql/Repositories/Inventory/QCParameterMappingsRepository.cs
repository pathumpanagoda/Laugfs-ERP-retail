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
    public class QCParameterMappingsRepository : IQCParameterMappingsRepository
    {
        private readonly MarangoniERPContext _context;

        public QCParameterMappingsRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<QcparameterMapping>> GetActiveAllAsync(int companyId)
        {
            return await _context.QcparameterMappings.AsNoTracking()
                .Include(p => p.Parameter)
                .Include(p => p.Product)
                .Where(p => p.Parameter.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<QcparameterMapping>> GetActiveAllByProductAsync(int productId, int companyId)
        {
            return await _context.QcparameterMappings.AsNoTracking()
                .Include(p => p.Parameter)
                .Include(p => p.Product)
                .Where(p => p.Parameter.CompanyId == companyId && p.ProductId == productId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<QcparameterMapping>> GetAllAsync(int companyId)
        {
            return await _context.QcparameterMappings.AsNoTracking()
                .Include(p => p.Parameter)
                .Include(p => p.Product)
                .Where(p => p.Parameter.CompanyId == companyId).ToListAsync();
        }

        public async Task<QcparameterMapping> FindAsync(int parameterId, int productId)
        {
            return await _context.QcparameterMappings.AsNoTracking().FirstOrDefaultAsync(c => c.ParameterId == parameterId
                                                                                                       && c.ProductId == productId);
        }

        public async Task ToggleActivationAsync(int parameterId, int productId, int modifiedUserId)
        {
            QcparameterMapping qcparameter = await _context.QcparameterMappings.FirstAsync(c => c.ParameterId == parameterId && c.ProductId == productId);

            qcparameter.ExpiryDate = qcparameter.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            qcparameter.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync(QcparameterMapping qcparameterMapping)
        {
            QcparameterMapping oldMapping = await _context.QcparameterMappings.AsNoTracking().FirstOrDefaultAsync(c => c.ParameterId == qcparameterMapping.ParameterId
                                                                                                       && c.ProductId == qcparameterMapping.ProductId);
            if (oldMapping != null)
            {
                _context.QcparameterMappings.Attach(qcparameterMapping);
                _context.Entry(qcparameterMapping).State = EntityState.Modified;
            }
            else
            {
                qcparameterMapping.CreationDate = DateTime.Now;
                await _context.QcparameterMappings.AddAsync(qcparameterMapping);
            }
            await _context.SaveChangesAsync();
        }
    }
}
