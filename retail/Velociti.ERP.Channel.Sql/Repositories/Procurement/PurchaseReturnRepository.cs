using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseReturnRepository : IPurchaseReturnRepository
    {
        private readonly IProductRepository _productRepository;
        private readonly MarangoniERPContext _context;

        public PurchaseReturnRepository(MarangoniERPContext context
            , IProductRepository productRepository)
        {
            _productRepository = productRepository;
            _context = context;
        }

        public async Task<IEnumerable<PurchaseReturn>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            return await _context.PurchaseReturns.Where(pr => pr.CompanyId == companyId
                                                           && pr.DocDate >= startDate
                                                           && pr.DocDate <= endDate)
                                                 .Include(pr => pr.GoodsReceiveNote)
                                                 .Include(pr => pr.Currency)
                                                 .Include(pr => pr.Supplier)
                                                 .AsNoTracking()
                                                 .OrderByDescending(p => p.DocDate)
                                                    .ThenByDescending(p => p.PurchaseReturnId)
                                                 .ToListAsync();
        }

        public async Task<PurchaseReturn> GetByIdAsync(int purchaseReturnId)
        {
            return await _context.PurchaseReturns.Include(pr => pr.Currency)
                                                 .AsNoTracking()
                                                 .FirstAsync(pr => pr.PurchaseReturnId == purchaseReturnId);
        }

        public async Task<PurchaseReturn> GetToConvertByIdAsync(int purchaseReturnId)
        {
            return await _context.PurchaseReturns.Include(pr => pr.PurchaseReturnLines)
                                                 .AsNoTracking()
                                                 .FirstAsync(pr => pr.PurchaseReturnId == purchaseReturnId);
        }

        public async Task SaveAsync(PurchaseReturn purchaseReturn)
        {
            //Check if doc UOM is equal to default UOM but quantity is in decimal
            foreach (var line in purchaseReturn.PurchaseReturnLines)
            {
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.Quantity.Value);
            }

            if (purchaseReturn.PurchaseReturnId == default)
            {
                await _context.PurchaseReturns.AddAsync(purchaseReturn);
            }
            else
            {
                PurchaseReturn purchaseReturnInDb = await _context.PurchaseReturns.FirstAsync(pr => pr.PurchaseReturnId == purchaseReturn.PurchaseReturnId);

                purchaseReturnInDb.ModifiedUserId = purchaseReturn.ModifiedUserId;
                purchaseReturnInDb.DocDate = purchaseReturn.DocDate;
                purchaseReturnInDb.GrossValue = purchaseReturn.GrossValue;
                purchaseReturnInDb.NetValue = purchaseReturn.NetValue;
                purchaseReturnInDb.AdditionalCharges = purchaseReturn.AdditionalCharges;
                purchaseReturnInDb.SupplierDiscount = purchaseReturn.SupplierDiscount;
            }

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(int purchaseReturnId, int? modifiedUserId)
        {
            PurchaseReturn purchaseReturn = await _context.PurchaseReturns.FirstAsync(pr => pr.PurchaseReturnId == purchaseReturnId);

            purchaseReturn.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseReturn.Status.Submitted;
            purchaseReturn.SubmittedDate = DateTime.Now;
            purchaseReturn.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(int purchaseReturnId, int? modifiedUserId)
        {
            PurchaseReturn purchaseReturn = await _context.PurchaseReturns.FirstAsync(pr => pr.PurchaseReturnId == purchaseReturnId);

            purchaseReturn.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseReturn.Status.Cancelled;
            purchaseReturn.ExpiryDate = DateTime.Now;
            purchaseReturn.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int purchaseReturnId, int? modifiedUserId)
        {
            PurchaseReturn purchaseReturn = await _context.PurchaseReturns.FirstAsync(pr => pr.PurchaseReturnId == purchaseReturnId);

            purchaseReturn.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseReturn.Status.Reversed;
            purchaseReturn.SubmittedDate = null;
            purchaseReturn.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ConvertAsync(PurchaseReturn purchaseReturn)
        {
            _context.PurchaseReturns.Attach(purchaseReturn);
            _context.Entry(purchaseReturn).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
    }
}