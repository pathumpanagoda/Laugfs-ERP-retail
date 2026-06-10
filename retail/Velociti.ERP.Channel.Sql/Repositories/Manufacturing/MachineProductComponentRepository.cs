using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MachineProductComponentRepository : IMachineProductComponentRepository
    {
        private readonly MarangoniERPContext _context;

        public MachineProductComponentRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<MachineProductComponent>> GetAsync(int machineId)  
        {
            var result = await _context.MachineProductComponents
                            .Where(p => p.MachineId == machineId).ToListAsync();
            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.MachineProductComponent>> GetWithStockAsync(int machineId)
        {
            var result = (from mpc in _context.MachineProductComponents
                         join wp in _context.WarehouseProducts on mpc.ComponentId equals wp.ProductId
                         join p in _context.Products on wp.ProductId equals p.ProductId
                         join uom in _context.UnitOfMeasures on wp.UnitOfMeasureId equals uom.UnitOfMeasureId
                         join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                         join ma in _context.Machines on new { A = w.WarehouseCode, B = w.CompanyId } equals new { A = ma.MachineCode, B = ma.CompanyId }
                         where mpc.MachineId == machineId
                            && ma.MachineId == machineId
                            && wp.OnHandQuantity > 0
                         select new Domain.Entities.Manufacturing.MachineProductComponent
                         {
                             ComponentId = mpc.ComponentId.Value,
                             ComponentName = p.ProductDescription,
                             DefaultUnitOfMeasureName = uom.UnitOfMeasure1,
                             Quantity = wp.OnHandQuantity
                         }).ToListAsync();

            return await result;
        }
    }
}
