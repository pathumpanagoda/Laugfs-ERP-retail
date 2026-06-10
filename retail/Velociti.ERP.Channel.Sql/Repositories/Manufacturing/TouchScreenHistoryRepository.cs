using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class TouchScreenHistoryRepository : ITouchScreenHistoryRepository
    {
        private readonly MarangoniERPContext _context;

        public TouchScreenHistoryRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<List<Domain.Entities.Manufacturing.TouchScreenHistory>> GetByTypeAsync(Domain.Entities.Manufacturing.TouchScreenHistory.TypeEnum typeEnum, int companyId)
        {
            var result = from wp in _context.TouchScreenHistories
                         join wh in _context.Warehouses on wp.WarehouseId equals wh.WarehouseId
                         join p in _context.Products on wp.ProductId equals p.ProductId
                         join ma in _context.Machines on wp.MachineId equals ma.MachineId
                         join pl in _context.PressLines on ma.PressLineId equals pl.PressLineId into pl_join
                         from pl in pl_join.DefaultIfEmpty()
                         where wp.TypeEnum == (byte)typeEnum
                            && wp.CompanyId == companyId
                            && wh.CompanyId == companyId
                         select new Domain.Entities.Manufacturing.TouchScreenHistory
                         {
                             CreationDate = wp.Date,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription,
                             Barcode = wp.SerialNumber,
                             BatchNumber = wp.BatchNumber,
                             PressLineName = pl.Description,
                             MachineName = ma.MachineName,
                             PalletCode = wp.PalletCode,
                             GradeName = wp.Grade == (byte)Domain.Entities.Inventory.WarehouseProduct.GradeEnum.A ? "A"
                                            : wp.Grade == (byte)Domain.Entities.Inventory.WarehouseProduct.GradeEnum.IA ? "IA"
                                            : wp.Grade == (byte)Domain.Entities.Inventory.WarehouseProduct.GradeEnum.REWORK ? "REWORK"
                                            : wp.Grade == (byte)Domain.Entities.Inventory.WarehouseProduct.GradeEnum.SCRAP ? "SCRAP" : "-",
                             Qcparameters = wp.Qcparameters,
                             Quantity = wp.Quantity ?? 0
                         };

            return await result.ToListAsync();
        }

    }
}
