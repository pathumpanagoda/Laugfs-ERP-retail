using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Transactions;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly MarangoniERPContext _context;

        public CompanyRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<Company> FindByCodeAsync(string code)
        {
            return await _context.Companies.FirstOrDefaultAsync(c => c.CompanyCode == code);
        }

        public async Task<Company> FindByIdAsync(int companyId)
        {
            return await _context.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
        }

        public async Task<IEnumerable<Company>> GetActiveAllAsync()
        {
            return await _context.Companies.Where(p => p.ExpiryDate == null && p.CompanyName != "Sandbox").ToListAsync();
        }
        public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _context.Companies.ToListAsync();
        }
        public async Task<IEnumerable<Company>> GetForAssignUserAsync(int userId)
        {
            var result = from c in _context.Companies
                         join uc in _context.UserCompanies on new { A = c.CompanyId, B = userId } equals new { A = uc.CompanyId, B = uc.UserId } into uc_join
                         from uc in uc_join.DefaultIfEmpty()
                         where uc == null
                            && c.ExpiryDate == null
                         select c;

            return await result.ToListAsync();
        }

        public async Task SaveAsync(Company company)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (company.CompanyId == default)
            {
                company.CreationDate = DateTime.Now;

                #region Designations
                var adminDesignation = new Designation
                {
                    DesignationCode = "Admin",
                    DesignationName = "Administrator",
                    TypeEnum = (byte)Domain.Entities.Administration.Designation.Type.Administrator,
                    CreationDate = DateTime.Now,
                    ModifiedUserId = company.ModifiedUserId
                };

                company.Designations.Add(adminDesignation);

                //company.Designations.Add(new Designation
                //{
                //    DesignationCode = "SR",
                //    DesignationName = "Sales Rep",
                //    TypeEnum = (byte)Domain.Entities.Administration.Designation.Type.SalesRep,
                //    ParentDesignation = adminDesignation,
                //    CreationDate = DateTime.Now,
                //    ModifiedUserId = company.ModifiedUserId
                //});
                #endregion

                #region Default admin user
                var adminUser = new User
                {
                    UserCode = "A01",
                    Fullname = "System Administrator",
                    DisplayName = "System Admin",
                    CreationDate = DateTime.Now
                };

                var companyName = company.CompanyName.ToLower();
                if (companyName.IndexOf(' ') > -1)
                    companyName = companyName.Replace(" ", "");

                adminUser.Login = new Login
                {
                    Username = $"admin@{companyName}.com",
                    PasswordHash = "827ccb0eea8a706c4c34a16891f84e7b",
                    CreationDate = DateTime.Now
                };

                var userCompany = new UserCompany
                {
                    User = adminUser,
                    Company = company,
                    Designation = adminDesignation,
                    IsDefault = true,
                    CreationDate = DateTime.Now

                };

                company.UserCompanies.Add(userCompany);
                #endregion

                #region Warehouses
                var shipmentQCWarehouse = new Warehous
                {
                    WarehouseCode = "SQCW",
                    WarehouseName = "Shipment QC Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(shipmentQCWarehouse);

                var shipmentCostingWarehouse = new Warehous
                {
                    WarehouseCode = "SCOW",
                    WarehouseName = "Shipment Costing Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(shipmentCostingWarehouse);

                var finishedGoodsQC01 = new Warehous
                {
                    WarehouseCode = "FGQC01",
                    WarehouseName = "Finished Goods QC 01 Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(finishedGoodsQC01);

                var finishedGoodsQC02 = new Warehous
                {
                    WarehouseCode = "FGQC02",
                    WarehouseName = "Finished Goods QC 02 Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(finishedGoodsQC02);

                var semiFinishedGoodsQC = new Warehous  
                {
                    WarehouseCode = "SFGQC",
                    WarehouseName = "Semi Finished Goods QC Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(semiFinishedGoodsQC);

                var finishedGoodsRework = new Warehous
                {
                    WarehouseCode = "FGRW",
                    WarehouseName = "Finished Goods Re-Work Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(finishedGoodsRework);

                var scrapWarehouse = new Warehous
                {
                    WarehouseCode = "SCRAP",
                    WarehouseName = "Finished Goods Scrap Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Physical,
                    CreationDate = DateTime.Now
                };
                company.Warehous.Add(scrapWarehouse);

                var semiFinishedGoodsRework = new Warehous
                {
                    WarehouseCode = "SFGRW",
                    WarehouseName = "Semi Finished Goods Re-Work Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(semiFinishedGoodsRework);

                var semiFinishedGoodsScrapWarehouse = new Warehous
                {
                    WarehouseCode = "SFGSP",
                    WarehouseName = "Semi Finished Goods Scrap Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Physical,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(semiFinishedGoodsScrapWarehouse);

                var sfgmWarehouse = new Warehous
                {
                    WarehouseCode = "SFGM",
                    WarehouseName = "Semi Finished Good Manufacturing Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual,
                    NatureEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseNature.SemiFinishedGoodManufacturing,
                    CreationDate = DateTime.Now
                };
                company.Warehous.Add(scrapWarehouse);

                var finishedGoodsWH = new Warehous
                {
                    WarehouseCode = "FGWH",
                    WarehouseName = "Finished Goods Warehouse",
                    TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Physical,
                    NatureEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseNature.FinishedGoods,
                    CreationDate = DateTime.Now
                };

                company.Warehous.Add(finishedGoodsWH);

                #endregion


                #region Create Default Employee
                Employee defaultEmployee = new Employee()
                {
                    FullName = "Default Employee",
                    IsDefault = true
                };

                company.Employees.Add(defaultEmployee);
                #endregion

                #region Default Support Data
                var defaultSouceType = new Model.SupportData
                {
                    TypeEnum = (byte)Domain.Entities.Common.SupportData.TypeEnum.SourceType,
                    SupportDataCode = "N/A",
                    SupportDataDescription = "N/A",
                    CreationDate = DateTime.Now,
                    ModifiedUserId = company.ModifiedUserId
                };

                company.SupportDatas.Add(defaultSouceType); 
                #endregion

                await _context.Companies.AddAsync(company);

                await _context.SaveChangesAsync();

                await _context.Database.ExecuteSqlRawAsync($"EXEC CreateDocCodeConfig @CompanyId={company.CompanyId}");
            }
            else
            {
                _context.Companies.Attach(company);
                _context.Entry(company).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            transactionScope.Complete();
        }

        public async Task<bool> UpdateFileNamesAsync(List<string> documents, int companyId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);

            if (documents != null && documents.Count == 1)
            {
                company.FilePath1 = documents[0];
            }
            if (documents != null && documents.Count == 2)
            {
                company.FilePath1 = documents[0];
                company.FilePath2 = documents[1];
            }
            if (documents != null && documents.Count == 3)
            {
                company.FilePath1 = documents[0];
                company.FilePath2 = documents[1];
                company.FilePath3 = documents[2];
            }

            _context.Companies.Attach(company);
            _context.Entry(company).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            transactionScope.Complete();

            return true;

        }

        public async Task<bool> DeleteFileNamesAsync(string fileName, int companyId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);

            if (company.FilePath1 == fileName)
            {
                company.FilePath1 = null;
            }
            if (company.FilePath2 == fileName)
            {
                company.FilePath2 = null;
            }
            if (company.FilePath3 == fileName)
            {
                company.FilePath3 = null;
            }

            _context.Companies.Attach(company);
            _context.Entry(company).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            transactionScope.Complete();
            return true;
        }

        public async Task<Company> NewCompanyAsync(string companyName, string companyCode, int subGroupId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var subGroupExists = await _context.SubGroups.AnyAsync(s => s.SubGroupId == subGroupId);
            if (!subGroupExists)
                throw new Exception($"SubGroupId {subGroupId} does not exist.");
            // Create a new company with just the essential details
            var company = new Company
            {
                CompanyName = companyName,
                CompanyCode = companyCode,
                SubGroupId = subGroupId,
                CreationDate = DateTime.Now
            };

            // Add the company to the context
            await _context.Companies.AddAsync(company);

            // Save changes to get the CompanyId
            await _context.SaveChangesAsync();

            transactionScope.Complete();

            return company;
        }
    }
}
