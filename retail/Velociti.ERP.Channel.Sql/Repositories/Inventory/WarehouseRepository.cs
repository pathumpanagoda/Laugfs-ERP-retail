using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly MarangoniERPContext _context;

        public WarehouseRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Warehous>> GetAllAsync(int companyId)
        {
            return await _context.Warehouses.Include(w => w.WarehouseProducts)
                                            .Where(w => w.CompanyId == companyId)
                                            .AsNoTracking()
                                            .ToListAsync();
        }

        public async Task<IEnumerable<Warehous>> GetActiveAllAsync(int companyId)
        {
            return await _context.Warehouses.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Warehous>> GetActiveAllWithOutWIPAsync(int companyId)
        {
            return await _context.Warehouses.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null && p.TypeEnum != 3).ToListAsync();
        }

        public async Task<Warehous> FindByIdAsync(int id)
        {
            return await _context.Warehouses.FirstOrDefaultAsync(c => c.WarehouseId == id);
        }

        public async Task<Warehous> FindByCodeAndCompany(string code, int companyId)
        {
            return await _context.Warehouses.AsNoTracking().SingleAsync(wh => wh.WarehouseCode == code && wh.CompanyId == companyId);
        }

        public async Task SaveAsync(Warehous warehouse)
        {
            if (warehouse.WarehouseId == default)
            {
                warehouse.CreationDate = DateTime.Now;
                await _context.Warehouses.AddAsync(warehouse);
            }
            else
            {
                _context.Warehouses.Attach(warehouse);
                _context.Entry(warehouse).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int warehouseId, int modifiedUserId)
        {
            Warehous warehouse = await _context.Warehouses.FirstAsync(c => c.WarehouseId == warehouseId);

            warehouse.ExpiryDate = warehouse.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            warehouse.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
