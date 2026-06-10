using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class SuppliersRepository : ISuppliersRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly MarangoniERPContext _context;

        public SuppliersRepository(MarangoniERPContext context, IDocCodeConfigRepository docCodeConfigRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _context = context;
        }

        public async Task<Supplier> FindByIdAsync(int id)
        {
            return await _context.Suppliers.FirstOrDefaultAsync(c => c.SupplierId == id);
        }

        public async Task<Supplier> FindByCodeAsync(string code)
        {
            return await _context.Suppliers.FirstOrDefaultAsync(c => c.SupplierCode == code);
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.Supplier>> GetAllAsync(int companyId)
        {
            var result = from s in _context.Suppliers
                         join c in _context.SupportDatas on s.CountryId equals c.SupportDataId into c_join 
                         from c in c_join.DefaultIfEmpty()
                         join bc in _context.Currencies on s.BillingCurrencyId equals bc.CurrencyId into bc_join
                         from bc in bc_join.DefaultIfEmpty()
                         join cp in _context.SupportDatas on s.CreditPeriodId equals cp.SupportDataId into cp_join 
                         from cp in cp_join.DefaultIfEmpty()
                         join sg in _context.SupportDatas on s.SupplierGroupId equals sg.SupportDataId into sg_join
                         from sg in sg_join.DefaultIfEmpty()
                         join st in _context.SupportDatas on s.SupplierTypeId equals st.SupportDataId into st_join
                         from st in st_join.DefaultIfEmpty()
                         join pl in _context.SupportDatas on s.PriceListId equals pl.SupportDataId into pl_join
                         from pl in pl_join.DefaultIfEmpty()
                         where s.CompanyId == companyId
                         select new Domain.Entities.Procurement.Supplier
                         {
                             SupplierId = s.SupplierId,
                             CompanyId = s.CompanyId,
                             SupplierCode = s.SupplierCode,
                             SupplierName = s.SupplierName,
                             CategoryEnum = s.CategoryEnum ?? 0,
                             Category = s.CategoryEnum == (byte)Domain.Entities.Procurement.Supplier.CategoryType.Qualified ? "Qualified"
                                : s.CategoryEnum == (byte)Domain.Entities.Procurement.Supplier.CategoryType.General ? "General"
                                : s.CategoryEnum == (byte)Domain.Entities.Procurement.Supplier.CategoryType.SubContractors ? "Sub-Contractors" : "-",
                             BillingAddress = s.BillingAddress,
                             ShippingAddress = s.ShippingAddress,
                             CountryId = s.CountryId,
                             Country = c.SupportDataDescription,
                             LocalAgent = s.LocalAgent,
                             BillingCurrencyId = s.BillingCurrencyId,
                             BillingCurrency = bc.CurrencyName,
                             TaxRegistrationNo = s.TaxRegistrationNo,
                             DeliveryModeEnum = s.ShippingModeEnum ?? 0,
                             DeliveryMode2 = s.ShippingModeEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingMode.Air ? "Air"
                                : s.ShippingModeEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingMode.Cargo ? "Cargo" 
                                : s.ShippingModeEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingMode.None ? "None" : "-",
                             DeliveryTermEnum = s.ShippingTermEnum ?? 0,
                             //DeliveryTerm2 = s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.FOB ? "FOB"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.CIF ? "CIF"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.CNF ? "CNF"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.EXW ? "EXW"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.FCA ? "FCA"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.FAS ? "FAS"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.CFR ? "CFR"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.CIP ? "CIP"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.CPT ? "CPT"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DAF ? "DAF"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DES ? "DES" 
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DEQ ? "DEQ"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DDU ? "DDU"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DDP ? "DDP"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DAT ? "DAT"
                             //   : s.ShippingTermEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingTerm.DAP ? "DAP" : "-",
                             CreditPeriodId = s.CreditPeriodId,
                             CreditPeriod = cp.SupportDataDescription,
                             CreditLimit = s.CreditLimit ?? 0,
                             PayeeName = s.PayeeName,
                             SupplierGroup = sg.SupportDataDescription,
                             SupplierGroupId = s.SupplierGroupId,
                             SupplierType = st.SupportDataDescription,
                             SupplierTypeId = s.SupplierTypeId,
                             PriceList = pl.SupportDataDescription + " " + pl.SupportDataCode,
                             PriceListId = s.SupplierTypeId,
                             ExpiryDate = s.ExpiryDate,
                             TempId = s.TempId,
                             VATNo = s.VATNo
                         };
            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.Supplier>> GetByProductsAsync(List<int> productIds, int companyId)
        {
            productIds = productIds.Distinct().ToList();

            IEnumerable<SupplierProduct> supplierProducts = await _context.SupplierProducts
                                                                          .Where(sp => productIds.Contains(sp.ProductId) && sp.ExpiryDate == null)
                                                                          .Include(sp => sp.Product)
                                                                          .ToListAsync();
                                                             
            //var supplierProducts = from sp in _context.SupplierProducts
            //                       where productIds.Contains(sp.ProductId)
            //                        && sp.ExpiryDate == null
            //                       select sp;

            //Dictionary<int, int> dicSupplierProductCounts = new Dictionary<int, int>();
            //foreach(var row in supplierProducts)
            //{
            //    if (dicSupplierProductCounts.ContainsKey(row.SupplierId))
            //        dicSupplierProductCounts[row.SupplierId] += 1;
            //    else
            //        dicSupplierProductCounts.Add(row.SupplierId, 1);
            //}

            //var qualifiedSuppliers = dicSupplierProductCounts.Where(p => p.Value == productIds.Count).Select(p => p.Key);

            var result = from s in _context.Suppliers
                         join c in _context.SupportDatas on s.CountryId equals c.SupportDataId into c_join
                         from c in c_join.DefaultIfEmpty()
                         join bc in _context.Currencies on s.BillingCurrencyId equals bc.CurrencyId into bc_join
                         from bc in bc_join.DefaultIfEmpty()
                         join cp in _context.SupportDatas on s.CreditPeriodId equals cp.SupportDataId into cp_join
                         from cp in cp_join.DefaultIfEmpty()
                         join sg in _context.SupportDatas on s.SupplierGroupId equals sg.SupportDataId into sg_join
                         from sg in sg_join.DefaultIfEmpty()
                         join st in _context.SupportDatas on s.SupplierTypeId equals st.SupportDataId into st_join
                         from st in st_join.DefaultIfEmpty()
                         where 
                            s.CompanyId == companyId
                         select new Domain.Entities.Procurement.Supplier
                         {
                             SupplierId = s.SupplierId,
                             CompanyId = s.CompanyId,
                             SupplierCode = s.SupplierCode,
                             SupplierName = s.SupplierName,
                             Category = s.CategoryEnum == (byte)Domain.Entities.Procurement.Supplier.CategoryType.Qualified ? "Qualified"
                                : s.CategoryEnum == (byte)Domain.Entities.Procurement.Supplier.CategoryType.General ? "General"
                                : s.CategoryEnum == (byte)Domain.Entities.Procurement.Supplier.CategoryType.SubContractors ? "Sub-Contractors" : "-",
                             BillingAddress = s.BillingAddress,
                             ShippingAddress = s.ShippingAddress,
                             Country = c.SupportDataDescription,
                             LocalAgent = s.LocalAgent,
                             BillingCurrency = bc.CurrencyName,
                             TaxRegistrationNo = s.TaxRegistrationNo,
                             DeliveryMode2 = s.ShippingModeEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingMode.Air ? "Air"
                                : s.ShippingModeEnum == (byte)Domain.Entities.Procurement.Supplier.ShippingMode.Cargo ? "Cargo" : "-",
                             CreditPeriod = cp.SupportDataDescription,
                             CreditLimit = s.CreditLimit ?? 0,
                             PayeeName = s.PayeeName,
                             SupplierGroup = sg.SupportDataDescription,
                             SupplierType = st.SupportDataDescription,
                             ExpiryDate = s.ExpiryDate,
                            // IsQualified = qualifiedSuppliers.Contains(s.SupplierId)
                         };

            List<Domain.Entities.Procurement.Supplier> suppliers = await result.ToListAsync();

            if (!supplierProducts.Any())
                return suppliers;

            suppliers.ForEach(s =>
            {
                var supplierProduct = supplierProducts.FirstOrDefault(sp => sp.SupplierId == s.SupplierId);

                if (supplierProduct != null) { 
                    s.SupplierName = string.IsNullOrEmpty(supplierProduct.Product?.ProductDescription) ? s.SupplierName :
                                                                                                         $"{s.SupplierName} - {supplierProduct.Product?.ProductDescription}";
                    s.IsQualified = true;
                }
            });

            return suppliers;
        }

        public async Task<Supplier> SaveAsync(Supplier supplier)  
        {
            try
            {
                if (supplier.SupplierId == default)
                {
                    supplier.SupplierCode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.Supplier, supplier.CompanyId.Value);
                    supplier.CreationDate = DateTime.Now;
                    
                    await _context.Suppliers.AddAsync(supplier);
                }
                else
                {
                    supplier.CreationDate = default;
                    _context.Suppliers.Attach(supplier);
                    _context.Entry(supplier).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();

                return supplier;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<IEnumerable<Supplier>> GetActiveAllAsync(int companyId)
        {
            return await _context.Suppliers.Where(s => s.CompanyId == companyId && s.ExpiryDate == null).ToListAsync();
        }

        public async Task ToggleActivationAsync(int supplierId, int modifiedUserId)
        {
            Supplier supplier = await _context.Suppliers.FirstAsync(p => p.SupplierId == supplierId);

            supplier.ExpiryDate = supplier.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            supplier.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Supplier>> GetByCategoryAsync(int companyId, byte categoryEnum)
        {
            return await _context.Suppliers.Where(s => s.CompanyId == companyId && s.ExpiryDate == null && s.CategoryEnum == categoryEnum)
                                           .ToListAsync();
        }

        public async Task<IEnumerable<Supplier>> GetByIdsAsync(IEnumerable<int> supplierIds)
        {
            return await _context.Suppliers.Where(s => supplierIds.Contains(s.SupplierId))
                                           .Include(s => s.CreditPeriod)
                                           .ToListAsync();
        }
    }
}
