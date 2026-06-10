using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class BundleProductRepository : IBundleProductRepository
    {
        private readonly MarangoniERPContext _context;

        public BundleProductRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<BundleProduct> GetByIdAsync(int bundleProductId)
        {
            return await _context.BundleProducts
                                 .Include(bp => bp.BundleProductLines)
                                    .ThenInclude(bpl => bpl.Product)
                                 .Include(bp => bp.BundleProductLines)
                                    .ThenInclude(bpl => bpl.DocUnitOfMeasure)
                                 .FirstAsync(bp => bp.BundleProductId == bundleProductId);
        }

        public async Task<IEnumerable<BundleProduct>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            return await _context.BundleProducts.Where(bp => bp.CompanyId == companyId && bp.DocDate >= startDate && bp.DocDate <= endDate)
                                                .Include(bp => bp.Product)
                                                .Include(bp => bp.Warehouse)
                                                .Include(bp => bp.DocUnitOfMeasure)
                                                .AsNoTracking()
                                                .ToListAsync();
        }

        public async Task SaveAsync(BundleProduct bundleProduct)
        {
            if (bundleProduct.BundleProductId == default)
            {
                await _context.BundleProducts.AddAsync(bundleProduct);
            }
            else
            {
                _context.BundleProducts.Attach(bundleProduct);

                var entry = _context.Attach(bundleProduct);

                entry.Property(p => p.ModifiedUserId).IsModified = true;
                entry.Property(p => p.ProductId).IsModified = true;
                entry.Property(p => p.Quantity).IsModified = true;
                entry.Property(p => p.DocUnitOfMeasureId).IsModified = true;
                entry.Property(p => p.DocDate).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(BundleProduct bundleProduct)
        {
            bundleProduct.StatusEnum = (byte)Domain.Entities.Inventory.BundleProduct.Status.Cancelled;
            bundleProduct.ExpiryDate = DateTime.Now;

            _context.BundleProducts.Attach(bundleProduct);

            var entry = _context.Entry(bundleProduct);

            entry.Property(p => p.ModifiedUserId).IsModified = true;
            entry.Property(p => p.ExpiryDate).IsModified = true;
            entry.Property(p => p.StatusEnum).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(BundleProduct bundleProduct)
        {
            bundleProduct.StatusEnum = (byte)Domain.Entities.Inventory.BundleProduct.Status.Submitted;
            bundleProduct.SubmittedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
