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
    public class BillOfMaterialLinesRepository : IBillOfMaterialLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public BillOfMaterialLinesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.BillOfMaterialLine>> GetAsync(int billOfMaterialId)  
        {
            var result = from q in _context.BillOfMaterialLines
                         join p in _context.Products on q.ProductId equals p.ProductId
                         join uom in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals uom.UnitOfMeasureId
                         join secuom in _context.UnitOfMeasures on q.SecondaryUnitOfMeasureId equals secuom.UnitOfMeasureId into secuom_join
                         from secuom in secuom_join.DefaultIfEmpty()
                         join prod in _context.ProductHierarchies on q.ProductCategoryId equals prod.ProductHierarchyId into prod_join
                         from prod in prod_join.DefaultIfEmpty()
                         where q.BillOfMaterialId == billOfMaterialId
                         select new Domain.Entities.Manufacturing.BillOfMaterialLine
                         {
                             GeneratedId = q.BillOfMaterialLineId.ToString(),
                             BillOfMaterialId = q.BillOfMaterialId,
                             BillOfMaterialLineId = q.BillOfMaterialLineId,
                             ProductId = q.ProductId,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             UnitOfMeasure = uom.UnitOfMeasure1,
                             SecondaryUnitOfMeasureName = secuom.UnitOfMeasure1,
                             IsMandatoryProduct = q.IsMandatoryProduct != null ? q.IsMandatoryProduct : false,
                             MaterialCost = q.MaterialCost,
                             ProductCategoryName = prod.Description,
                             Quantity = q.Quantity ?? 0,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.ToListAsync();
        }

        public async Task<Model.BillOfMaterialLine> GetRawMaterialsByBOMAsync(int billOfMaterialId, int productId)
        {
            return await _context.BillOfMaterialLines
                                          .AsNoTracking()
                                          .FirstOrDefaultAsync(c => c.BillOfMaterialId == billOfMaterialId && c.ProductId == productId && c.ExpiryDate == null);
        }

        public async Task<IEnumerable<BillOfMaterialLine>> GetLinesByBOMAsync(int billOfMaterialId)  
        {
            return await _context.BillOfMaterialLines
                                .AsNoTracking()
                                .Where(c => c.BillOfMaterialId == billOfMaterialId && c.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.BillOfMaterialLine>> GetByBOOAsync(int billOfOperationId)    
        {
            var result = from q in _context.BillOfMaterialLines  
                         join bm in _context.BillOfMaterials on q.BillOfMaterialId equals bm.BillOfMaterialId
                         join bo in _context.BillOfOperations on bm.BillOfMaterialId equals bo.BillOfMaterialId
                         join p in _context.Products on q.ProductId equals p.ProductId
                         where bo.BillOfOperationId == billOfOperationId
                         select new Domain.Entities.Manufacturing.BillOfMaterialLine
                         {
                             BillOfMaterialId = q.BillOfMaterialId,
                             BillOfMaterialLineId = q.BillOfMaterialLineId,    
                             ProductId = q.ProductId,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             Quantity = q.Quantity ?? 0,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.ToListAsync();
        }
    }
}
