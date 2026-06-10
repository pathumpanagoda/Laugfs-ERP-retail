using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class BillOfMaterialsRepository : IBillOfMaterialsRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public BillOfMaterialsRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<BillOfMaterial> FindByIdAsync(int id)
        {
            return await _context.BillOfMaterials.Include(m => m.BillOfMaterialLines).ThenInclude(ml => ml.Product).FirstOrDefaultAsync(c => c.BillOfMaterialId == id);
        }

        public async Task<IEnumerable<BillOfMaterial>> GetActiveAllAsync(int companyId)
        {
            return await _context.BillOfMaterials.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<BillOfMaterial>> GetActiveAllByProductAsync(int companyId, int productId)
        {
            return await _context.BillOfMaterials.AsNoTracking().Where(p => p.CompanyId == companyId && p.ProductId == productId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<BillOfMaterial>> GetActiveBillOfMaterialsAsync(int companyId)
        {
            return await _context.BillOfMaterials
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId 
                && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<BillOfMaterial> GetByProductAndQtyAsync(int productId, int qty)
        {
            var bom =  await _context.BillOfMaterials.AsNoTracking().Where(p => p.ProductId == productId && p.Quantity == qty && p.ExpiryDate == null).SingleOrDefaultAsync();

            if(bom == null)
                bom = await _context.BillOfMaterials.AsNoTracking().Where(p => p.ProductId == productId && p.ExpiryDate == null).SingleOrDefaultAsync();

            return bom;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.BillOfMaterial>> GetAllAsync(int companyId, int userId)
        {
            var result = from q in _context.BillOfMaterials
                         join p in _context.Products on q.ProductId equals p.ProductId
                         where q.CompanyId == companyId
                         select new Domain.Entities.Manufacturing.BillOfMaterial
                         {
                             BillOfMaterialId = q.BillOfMaterialId,
                             Bomcode = q.Bomcode,
                             Bomdescription = q.Bomdescription,
                             CategoryEnum = q.CategoryEnum,
                             CategoryName = q.CategoryEnum == (byte)Domain.Entities.Manufacturing.BillOfMaterial.Category.FinishedGoods ? "Finished Goods"
                                : q.CategoryEnum == (byte)Domain.Entities.Manufacturing.BillOfMaterial.Category.SemiFinishedGoods ? "Semi-Finished Goods"
                                : q.CategoryEnum == (byte)Domain.Entities.Manufacturing.BillOfMaterial.Category.SemiFinishedGoodsRework ? "Semi-Finished Goods - Rework" : "-",
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             Quantity = q.Quantity ?? 0,
                             Scrap = q.Scrap ?? 0,
                             Duration = q.Duration ?? 0,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate,
                             PackagePrice = q.PackagePrice,
                             Commission = q.Commission,
                             TotalMaterialCost = q.TotalMaterialCost
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.BillOfMaterial
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.ToListAsync();
        }
        public async Task SaveAsync(BillOfMaterial billOfMaterial)  
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (billOfMaterial.BillOfMaterialId == default)
                {
                    billOfMaterial.Bomcode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.BillOfMaterial, billOfMaterial.CompanyId.Value);
                    billOfMaterial.CreatedUserId = billOfMaterial.ModifiedUserId;
                    billOfMaterial.CreationDate = DateTime.Now;

                    var lines = billOfMaterial.BillOfMaterialLines;
                    foreach (var line in lines)
                    {
                        line.CreatedUserId = billOfMaterial.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.BillOfMaterials.AddAsync(billOfMaterial);

                    await _auditLogRepository.SaveAsync(billOfMaterial.Bomcode
                       , Domain.Entities.Administration.Module.DocumentType.BillOfMaterial
                       , Domain.Entities.Common.AuditLog.CREATE
                       , billOfMaterial.CompanyId.Value
                       , billOfMaterial.ModifiedUserId.Value);
                }
                else
                {
                    var newLines = billOfMaterial.BillOfMaterialLines.Where(p => p.BillOfMaterialId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreatedUserId = billOfMaterial.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    var existingLines = billOfMaterial.BillOfMaterialLines.Where(p => p.BillOfMaterialId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = billOfMaterial.ModifiedUserId;

                        _context.BillOfMaterialLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                    }

                    var currentLineIds = billOfMaterial.BillOfMaterialLines.Where(p => p.BillOfMaterialId != 0).Select(p => p.BillOfMaterialLineId).ToList();
                    var removedLines = _context.BillOfMaterialLines.Where(p => p.BillOfMaterialId == billOfMaterial.BillOfMaterialId && !currentLineIds.Contains(p.BillOfMaterialLineId));
                    _context.BillOfMaterialLines.RemoveRange(removedLines);

                    _context.BillOfMaterials.Attach(billOfMaterial);
                    _context.Entry(billOfMaterial).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(billOfMaterial.Bomcode
                       , Domain.Entities.Administration.Module.DocumentType.BillOfMaterial
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , billOfMaterial.CompanyId.Value
                       , billOfMaterial.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }

        public async Task ToggleActivationAsync(int billOfMaterialId, int modifiedUserId, int companyId)  
        {
            try
            {
                BillOfMaterial billOfMaterial = await _context.BillOfMaterials.FirstAsync(p => p.BillOfMaterialId == billOfMaterialId);
                
                billOfMaterial.ExpiryDate = billOfMaterial.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
                billOfMaterial.ModifiedUserId = modifiedUserId;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
