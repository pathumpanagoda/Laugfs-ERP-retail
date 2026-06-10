using System;
using System.IO.Compression;
using System.Net;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Retail.ERP.API.Utils;
using Velociti.ERP.Channel.Mock.Services;
using Retail.ERP.Channel.Sql;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Administration;
using Retail.ERP.Channel.Sql.Repositories.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Sales;
using Retail.ERP.Channel.Sql.Repositories.HR;
using Retail.ERP.Channel.Sql.Repositories.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Manufacturing;
using Retail.ERP.Channel.Sql.Repositories.Procurement;
using Retail.ERP.Channel.Sql.Repositories.Sales;
using Retail.ERP.Channel.Sql.Services.Administration;
using Retail.ERP.Channel.Sql.Services.Common;
using Retail.ERP.Channel.Sql.Services.Finance;
using Retail.ERP.Channel.Sql.Services.HR;
using Retail.ERP.Channel.Sql.Services.Inventory;
using Retail.ERP.Channel.Sql.Services.Manufacturing;
using Retail.ERP.Channel.Sql.Services.Procurement;
using Retail.ERP.Channel.Sql.Services.Sales;
using Retail.ERP.Channel.Sql.Utils;
using Retail.ERP.Domain.Services.Administration;
using Retail.ERP.Domain.Services.Common;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Services.Manufacturing;
using Retail.ERP.Domain.Services.Procurement;
using Retail.ERP.Domain.Services.Production;
using Retail.ERP.Domain.Utils;
using Retail.ERP.Domain.Services.Sales;


namespace Retail.ERP.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors();
            services.AddControllers();

            // configure strongly typed settings objects
            var appSettingsSection = Configuration.GetSection("AppSettings");
            services.Configure<AppSettings>(appSettingsSection);

            #region Repository DI
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            services.AddScoped<ISupportDataRepository, SupportDataRepository>();
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IDateFormatRepository, DateFormatRepository>();
            services.AddScoped<IHoldingsRepository, HoldingsRepository>();
            services.AddScoped<ISubGroupsRepository, SubGroupsRepository>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IDepartmentsRepository, DepartmentRepository>();
            services.AddScoped<IDivisionsRepository, DivisionsRepository>();
            services.AddScoped<IDesignationsRepository, DesignationsRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IUserCompanyRepository, UserCompanyRepository>();
            services.AddScoped<IUserSupervisorsRepository, UserSupervisorsRepository>();
            services.AddScoped<IUserDepartmentsRepository, UserDepartmentsRepository>();
            services.AddScoped<IDepartmentsRepository, DepartmentRepository>();
            services.AddScoped<IDocCodeConfigRepository, DocCodeConfigRepository>();
            services.AddScoped<IUserDivisionsRepository, UserDivisionsRepository>();
            services.AddScoped<IDocTypeConfigRepository, DocTypeConfigRepository>();
            services.AddScoped<IWarehouseRepository, WarehouseRepository>();
            services.AddScoped<IProductHierarchyRepository, ProductHierarchyRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ISupplierProductRepository, SupplierProductRepository>();
            services.AddScoped<IUnitOfMeasuresRepository, UnitOfMeasuresRepository>();
            services.AddScoped<IProductUnitOfMeasuresRepository, ProductUnitOfMeasuresRepository>();
            services.AddScoped<IPurchaseRequisitionNotesRepository, PurchaseRequisitionNotesRepository>();
            services.AddScoped<IPurchaseRequisitionNoteLinesRepository, PurchaseRequisitionNoteLinesRepository>();
            services.AddScoped<ISupplementaryManufacturerRepository, SupplementaryManufacturerRepository>();
            services.AddScoped<ISupplementaryManufacturerContactRepository, SupplementaryManufacturerContactRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<ISuppliersRepository, SuppliersRepository>();
            services.AddScoped<IQuotationRepository, QuotationRepository>();
            services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
            services.AddScoped<IQuotationLineRepository, QuotationLineRepository>();
            services.AddScoped<IPurchaseOrderLinesRepository, PurchaseOrderLinesRepository>();
            services.AddScoped<IRolesRepository, RolesRepository>();
            services.AddScoped<IGroupsRepository, GroupsRepository>();
            services.AddScoped<IGroupRoleRepository, GroupRoleRepository>();
            services.AddScoped<IUserGroupsRepository, UserGroupsRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IResourceRepository, ResourceRepository>();
            services.AddScoped<IModuleRepository, ModuleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<ISupplierContactRepository, SupplierContactRepository>();
            services.AddScoped<IWarehouseProductsRepository, WarehouseProductsRepository>();
            services.AddScoped<IGoodsReceivedNotesRepository, GoodsReceivedNotesRepository>();
            services.AddScoped<IServiceInvoiceRepository, ServiceInvoiceRepository>();
            services.AddScoped<IServiceInvoiceLineRepository, ServiceInvoiceLineRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<IStockTransferRepository, StockTransferRepository>();
            services.AddScoped<IStockTransferLineRepository, StockTransferLineRepository>();
            services.AddScoped<ISubContractOrderRepository, SubContractOrderRepository>();
            services.AddScoped<ISubContractOrderLineRepository, SubContractOrderLineRepository>();
            services.AddScoped<IMachinesRepository, MachinesRepository>();
            services.AddScoped<IStockTakeRepository, StockTakeRepository>();
            services.AddScoped<IExchangeOrderRepository, ExchangeOrderRepository>();
            services.AddScoped<IExchangeOrderLineRepository, ExchangeOrderLineRepository>();
            services.AddScoped<ITyreSpecificationsRepository,TyreSpecificationsRepository>();
            services.AddScoped<IStockTakeLinesRepository, StockTakeLinesRepository>();
            services.AddScoped<IGoodsReceivedNoteLinesRepository, GoodsReceivedNoteLinesRepository>();
            services.AddScoped<IGoodsReceiveNoteLineDetailsRepository, GoodsReceiveNoteLineDetailsRepository>();
            services.AddScoped<IShipmentQualityControlsRepository, ShipmentQualityControlsRepository>();
            services.AddScoped<IShipmentQualityControlLinesRepository, ShipmentQualityControlLinesRepository>();
            services.AddScoped<IShipmentQualityControlReturnsRepository, ShipmentQualityControlReturnsRepository>();
            services.AddScoped<IShipmentQualityControlReturnLinesRepository, ShipmentQualityControlReturnLinesRepository>();
            services.AddScoped<IProductPackingMethodRepository, ProductPackingMethodRepository>();
            services.AddScoped<IInboundLoanRepository, InboundLoanRepository>();
            services.AddScoped<IInboundLoanLineRepository, InboundLoanLineRepository>();
            services.AddScoped<IMaterialRequisitionNotesRepository, MaterialRequisitionNotesRepository>();
            services.AddScoped<IMaterialRequisitionNoteLinesRepository, MaterialRequisitionNoteLinesRepository>();
            services.AddScoped<IInternalServiceInvoicesRepository, InternalServiceInvoicesRepository>();
            services.AddScoped<IInternalServiceInvoiceLinesRepository, InternalServiceInvoiceLinesRepository>();
            services.AddScoped<IInternalServiceInvoiceLineDetailsRepository, InternalServiceInvoiceLineDetailsRepository>();
            services.AddScoped<IOutboundLoanRepository, OutboundLoanRepository>();
            services.AddScoped<IOutboundLoanLineRepository, OutboundLoanLineRepository>();
            services.AddScoped<IPurchaseReturnRepository, PurchaseReturnRepository>();
            services.AddScoped<IPurchaseReturnLineRepository, PurchaseReturnLineRepository>();
            services.AddScoped<IGoodsDispatchNoteRepository, GoodsDispatchNoteRepository>();
            services.AddScoped<IGoodsDispatchNoteLineRepository, GoodsDispatchNoteLineRepository>();
            services.AddScoped<IInternalOrderRepository, InternalOrderRepository>();
            services.AddScoped<IInternalOrderLinesRepository, InternalOrderLinesRepository>();
            services.AddScoped<IInternalReturnRepository, InternalReturnRepository>();
            services.AddScoped<IInternalReturnLinesRepository, InternalReturnLinesRepository>();
            services.AddScoped<IStockAdjustmentsRepository, StockAdjustmentsRepository>();
            services.AddScoped<IStockAdjustmentLinesRepository, StockAdjustmentLinesRepository>();
            services.AddScoped<IInternalDispatchRepository, InternalDispatchRepository>();
            services.AddScoped<IInternalDispatchLineRepository, InternalDispatchLineRepository>();
            services.AddScoped<IInternalDispatchLineDetailRepository, InternalDispatchLineDetailRepository>();
            services.AddScoped<IStockTransferReceiptsRepository, StockTransferReceiptsRepository>();
            services.AddScoped<IStockTransferReceiptLinesRepository, StockTransferReceiptLinesRepository>();
            services.AddScoped<IStockAllocationsRepository, StockAllocationsRepository>();
            services.AddScoped<IServiceInvoiceMatarialRequestNotesRepository, ServiceInvoiceMatarialRequestNotesRepository>();
            services.AddScoped<IGoodsDispatchNoteLineDetailRepository, GoodsDispatchNoteLineDetailRepository>();
            services.AddScoped<IChargeInfoChargeGroupsRepository, ChargeInfoChargeGroupsRepository>();
            services.AddScoped<IPasswordPolicyRepository, PasswordPolicyRepository>();
            services.AddScoped<IMouldRepository, MouldRepository>();
            services.AddScoped<IStockTransferDetailRepository, StockTransferDetailRepository>();
            services.AddScoped<IMachineLinesRepository, MachineLinesRepository>();
            services.AddScoped<IAgingBucketsRepository, AgingBucketsRepository>();
            services.AddScoped<IEmailTemplatesRepository, EmailTemplatesRepository>();
            services.AddScoped<IEmailTemplateLinesRepository, EmailTemplateLinesRepository>();
            services.AddScoped<IMouldProductsRepository, MouldProductsRepository>();
            services.AddScoped<IMachineMouldsRepository, MachineMouldsRepository>();
            services.AddScoped<IWorkFlowRepository, WorkFlowRepository>();
            services.AddScoped<IWorkFlowLineRepository, WorkFlowLineRepository>();
            services.AddScoped<IShipmentCostRepository, ShipmentCostRepository>();
            services.AddScoped<IShipmentCostLineRepository, ShipmentCostLineRepository>();
            services.AddScoped<ICostingWarehouseRepository, CostingWarehouseRepository>();
            services.AddScoped<IBillOfMaterialsRepository, BillOfMaterialsRepository>();
            services.AddScoped<IBillOfMaterialLinesRepository, BillOfMaterialLinesRepository>();
            services.AddScoped<IBillOfOperationsRepository, BillOfOperationsRepository>();
            services.AddScoped<IBillOfOperationLinesRepository, BillOfOperationLinesRepository>();
            services.AddScoped<IBillOfOperationLineDetailsRepository, BillOfOperationLineDetailsRepository>();
            services.AddScoped<IDocumentUploadRepository, DocumentUploadRepository>();
            services.AddScoped<IBillOfOperationLineOverheadsRepository, BillOfOperationLineOverheadsRepository>();
            services.AddScoped<ITxnWorkFlowLineRepository, TxnWorkFlowLineRepository>();
            services.AddScoped<IMouldCavitiesRepository, MouldCavitiesRepository>();
            services.AddScoped<IMachineVisualPlanLinesRepository, MachineVisualPlanLinesRepository>();
            services.AddScoped<IQCParametersRepository, QCParametersRepository>();
            services.AddScoped<IQCParameterMappingsRepository, QCParameterMappingsRepository>();
            services.AddScoped<IPressLinesRepository, PressLinesRepository>();
            services.AddScoped<IWarehousePalletsRepository, WarehousePalletsRepository>();
            services.AddScoped<ISemiFinishedGoodsProductionPlansRepository, SemiFinishedGoodsProductionPlansRepository>();
            services.AddScoped<IProductionOrdersRepository, ProductionOrdersRepository>();
            services.AddScoped<IPurchaseOrderLineDetailsRepository, PurchaseOrderLineDetailsRepository>();
            services.AddScoped<IProductionOrderLinesRepository, ProductionOrderLinesRepository>();
            services.AddScoped<IProductionOrderLineDetailsRepository, ProductionOrderLineDetailsRepository>();
            services.AddScoped<IMachineProductComponentRepository, MachineProductComponentRepository>();
            services.AddScoped<IProductLicenceRegistrationRepository, ProductLicenceRegistrationRepository>();
            services.AddScoped<ISemiFinishedGoodsQCScanningsRepository, SemiFinishedGoodsQCScanningsRepository>();
            services.AddScoped<ISemiFinishedGoodsQCScanningLinesRepository, SemiFinishedGoodsQCScanningLinesRepository>();
            services.AddScoped<IMaterialRequisitionPlansRepository, MaterialRequisitionPlansRepository>();
            services.AddScoped<ITxnLineHistoryRepository, TxnLineHistoryRepository>();
            services.AddScoped<ITouchScreenHistoryRepository, TouchScreenHistoryRepository>();
            services.AddScoped<IAppSettingsRepository, AppSettingsRepository>();
            services.AddScoped<IStockCountSheetLinesRepository, StockCountSheetLinesRepository>();
            services.AddScoped<IStockCountSheetsRepository, StockCountSheetsRepository>();
            services.AddScoped<IProductDiesRepository, ProductDiesRepository>();
            services.AddScoped<IProfileBuildingRepository, ProfileBuildingRepository>();
            services.AddScoped<IPurchaseOrderSalesInvoicesRepository, PurchaseOrderSalesInvoicesRepository>();
            services.AddScoped<IServiceInvoiceSalesInvoicesRepository, ServiceInvoiceSalesInvoicesRepository>();
            services.AddScoped<IBundleProductRepository, BundleProductRepository>();
            services.AddScoped<IBundleProductLineRepository, BundleProductLineRepository>();
            services.AddScoped<IProductBrandDiscountRepository, ProductBrandDiscountRepository>();
            services.AddScoped<IPurchaseOrderAdditionalChargeRepository, PurchaseOrderAdditionalChargeRepository>();
            services.AddScoped<IPurchaseOrderAdditionalChargeLineRepository, PurchaseOrderAdditionalChargeLineRepository>();
            services.AddScoped<ITransactionTypesRepository, TransactionTypesRepository>();
            services.AddScoped<IRawMaterialPlanningsRepository, RawMaterialPlanningsRepository>();
            services.AddScoped<IConsignmentStockTransferLineRepository, ConsignmentStockTransferLineRepository>();
            services.AddScoped<IConsignmentStockTransferRepository, ConsignmentStockTransferRepository>();
            services.AddScoped<IHOReturnStockTransferRepository, HOReturnStockTransferRepository>();
            services.AddScoped<IHOReturnStockTransferLineRepository, HOReturnStockTransferLineRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IPriceListRepository, PriceListRepository>();
            services.AddScoped<IPriceListHeadRepository, PriceListHeadRepository>();

            #endregion

            #region Services DI
            services.AddScoped<ICurrencyService, CurrencyService>();
            services.AddScoped<ISupportDataService, SupportDataService>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IDateFormatService, DateFormatService>();
            services.AddScoped<IDesignationService, DesignationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IUserCompanyService, UserCompanyService>();
            services.AddScoped<IUserSupervisorService, UserSupervisorService>();
            services.AddScoped<IUserDepartmentService, UserDepartmentService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IDocCodeConfigService, DocCodeConfigService>();
            services.AddScoped<IUserDivisionService, UserDivisionService>();
            services.AddScoped<IDocTypeConfigService, DocTypeConfigService>();
            services.AddScoped<IDivisionService, DivisionService>();
            services.AddScoped<IWarehouseService, WarehouseService>();
            services.AddScoped<IProductHierarchyService, ProductHierarchyService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IUnitOfMeasureService, UnitOfMeasureService>();
            services.AddScoped<IProductUnitOfMeasureService, ProductUnitOfMeasureService>();
            services.AddScoped<IPurchaseRequisitionNoteService, PurchaseRequisitionNoteService>();
            services.AddScoped<IPurchaseRequisitionNoteLineService, PurchaseRequisitionNoteLineService>();
            services.AddScoped<ISupplementaryManufacturerService, SupplementaryManufacturerService>();
            services.AddScoped<ISupplementaryManufacturerContactService, SupplementaryManufacturerContactService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IQuotationService, QuotationService>();
            services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
            services.AddScoped<IQuotationLineService, QuotationLineService>();
            services.AddScoped<IPurchaseOrderLineService, PurchaseOrderLineService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IGroupRoleService, GroupRoleService>();
            services.AddScoped<IUserGroupService, UserGroupService>();
            services.AddScoped<IUserRoleService, UserRoleService>();
            services.AddScoped<IResourceService, ResourceService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<ISupplierContactService, SupplierContactService>();
            services.AddScoped<IGoodsReceivedNoteService, GoodsReceivedNoteService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<IServiceInvoiceService,ServiceInvoiceService>();
            services.AddScoped<IServiceInvoiceLineService, ServiceInvoiceLineService>();
            services.AddScoped<IWarehouseProductService, WarehouseProductService>();
            services.AddScoped<IStockTranserService, StockTransferService>();
            services.AddScoped<IStockTransferLineService, StockTransferLineService>();
            services.AddScoped<ISubContractOrderService, SubContractOrderService>();
            services.AddScoped<ISubContractOrderLineService, SubContractOrderLineService>();
            services.AddScoped<IStockTakeService, StockTakeService>();
            services.AddScoped<IMachineService, MachineService>();
            services.AddScoped<IDashboardService, MockDashboadService>();
            services.AddScoped<IExchangeOrderService, ExchangeOrderService>();
            services.AddScoped<IExchangeOrderLineService, ExchangeOrderLineService>();
            services.AddScoped<IDashboardService, MockDashboadService>();
            services.AddScoped<ITyreSpecificationsService, TyreSpecificationsService>();
            services.AddScoped<IStockTakeLineService, StockTakeLineService>();
            services.AddScoped<IGoodsReceivedNoteLineService, GoodsReceivedNoteLineService>();
            services.AddScoped<IGoodsReceiveNoteLineDetailService, GoodsReceiveNoteLineDetailService>();
            services.AddScoped<IShipmentQualityControlService, ShipmentQualityControlService>();
            services.AddScoped<IShipmentQualityControlLineService, ShipmentQualityControlLineService>();
            services.AddScoped<IShipmentQualityControlReturnService, ShipmentQualityControlReturnService>();
            services.AddScoped<IShipmentQualityControlReturnLineService, ShipmentQualityControlReturnLineService>();
            services.AddScoped<IProductPackingMethodService, ProductPackingMethodService>();
            services.AddScoped<IInboundLoanService, InboundLoanService>();
            services.AddScoped<IInboundLoanLineService, InboundLoanLineService>();
            services.AddScoped<IMaterialRequisitionNoteService, MaterialRequisitionNoteService>();
            services.AddScoped<IMaterialRequisitionNoteLineService, MaterialRequisitionNoteLineService>();
            services.AddScoped<IInternalServiceInvoiceService, InternalServiceInvoiceService>();
            services.AddScoped<IInternalServiceInvoiceLineService, InternalServiceInvoiceLineService>();
            services.AddScoped<IInternalServiceInvoiceLineDetailService, InternalServiceInvoiceLineDetailService>();
            services.AddScoped<IOutboundLoanService, OutboundLoanService>();
            services.AddScoped<IOutboundLoanLineService, OutboundLoanLineService>();
            services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();
            services.AddScoped<IPurchaseReturnLineService, PurchaseReturnLineService>();
            services.AddScoped<IGoodsDispatchNoteService, GoodsDispatchNoteService>();
            services.AddScoped<IGoodsDispatchNoteLineService, GoodsDispatchNoteLineService>();
            services.AddScoped<IInternalOrderService, InternalOrderService>();
            services.AddScoped<IInternalOrderLineService, InternalOrderLineService>();
            services.AddScoped<IInternalReturnService, InternalReturnService>();
            services.AddScoped<IInternalReturnLineService, InternalReturnLineService>();
            services.AddScoped<IStockAdjustmentService, StockAdjustmentService>();
            services.AddScoped<IStockAdjustmentLineService, StockAdjustmentLineService>();
            services.AddScoped<IInternalDispatchService, InternalDispatchService>();
            services.AddScoped<IInternalDispatchLineService, InternalDispatchLineService>();
            services.AddScoped<IInternalDispatchLineDetailService, InternalDispatchLineDetailService>();
            services.AddScoped<IStockTransferReceiptService, StockTransferReceiptService>();
            services.AddScoped<IStockTransferReceiptLineService, StockTransferReceiptLineService>();
            services.AddScoped<IStockAllocationService, StockAllocationService>();
            services.AddScoped<IServiceInvoiceMatarialRequestNotesService, ServiceInvoiceMatarialRequestNotesService>();
            services.AddScoped<IGoodsDispatchNoteLineDetailService, GoodsDispatchNoteLineDetailService>();
            services.AddScoped<IPasswordPolicyService, PasswordPolicyService>();
            services.AddScoped<IMouldService, MouldService>();
            services.AddScoped<IMachineLineService, MachineLineService>();
            services.AddScoped<IAgingBucketService, AgingBucketService>();
            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            services.AddScoped<IEmailTemplateLineService, EmailTemplateLineService>();
            services.AddScoped<IMouldProductService, MouldProductService>();
            services.AddScoped<IMachineMouldService, MachineMouldService>();
            services.AddScoped<IWorkFlowService, WorkFlowService>();
            services.AddScoped<IWorkFlowLineService, WorkFlowLineService>();
            services.AddScoped<IBillOfMaterialService, BillOfMaterialService>();
            services.AddScoped<IBillOfMaterialLineService, BillOfMaterialLineService>();
            services.AddScoped<IShipmentCostService, ShipmentCostService>();
            services.AddScoped<IShipmentCostLineService, ShipmentCostLineService>();
            services.AddScoped<IBillOfOperationService, BillOfOperationService>();
            services.AddScoped<IBillOfOperationLineService, BillOfOperationLineService>();
            services.AddScoped<IBillOfOperationLineDetailService, BillOfOperationLineDetailService>();
            services.AddScoped<IBillOfOperationLineOverheadService, BillOfOperationLineOverheadService>();
            services.AddScoped<IDocumentUploadService, DocumentUploadService>();
            services.AddScoped<ITxnWorkFlowLineService, TxnWorkFlowLineService>();
            services.AddScoped<IMouldCavityService, MouldCavityService>();
            services.AddScoped<IMachineVisualPlanLineService, MachineVisualPlanLineService>();
            services.AddScoped<IQCParameterService, QCParameterService>();
            services.AddScoped<IQCParameterMappingService, QCParameterMappingService>();
            services.AddScoped<IPressLineService, PressLineService>();
            services.AddScoped<IWarehousePalletService, WarehousePalletService>();
            services.AddScoped<ISemiFinishedGoodsProductionPlanService, SemiFinishedGoodsProductionPlanService>();
            services.AddScoped<IProductionOrderService, ProductionOrderService>();
            services.AddScoped<IPurchaseOrderLineDetailService, PurchaseOrderLineDetailService>();
            services.AddScoped<IProductionOrderLineService, ProductionOrderLineService>();
            services.AddScoped<IProductionOrderLineDetailService, ProductionOrderLineDetailService>();
            services.AddScoped<IMachineProductComponentService, MachineProductComponentService>();
            services.AddScoped<IProductLicenceRegistrationService, ProductLicenceRegistrationService>();
            services.AddScoped<ISemiFinishedGoodsQCScanningService, SemiFinishedGoodsQCScanningService>();
            services.AddScoped<ISemiFinishedGoodsQCScanningLineService, SemiFinishedGoodsQCScanningLineService>();
            services.AddScoped<IMaterialRequisitionPlanService, MaterialRequisitionPlanService>();
            services.AddScoped<ITouchScreenHistoryService, TouchScreenHistoryService>();
            services.AddScoped<IAppSettingsService, AppSettingsService>();
            services.AddScoped<IStockCountSheetLineService, StockCountSheetLineService>();
            services.AddScoped<IStockCountSheetsService, StockCountSheetsService>();
            services.AddScoped<IProductDieService, ProductDiesService>();
            services.AddScoped<IProfileBuildingService, ProfileBuildingService>();
            services.AddScoped<IPurchaseOrderSalesInvoiceService, PurchaseOrderSalesInvoiceService>();
            services.AddScoped<IServiceInvoiceSalesInvoiceService, ServiceInvoiceSalesInvoiceService>();
            services.AddScoped<IBundleProductService, BundleProductService>();
            services.AddScoped<IBundleProductLineService, BundleProductLineService>();
            services.AddScoped<IProductBrandDiscountService, ProductBrandDiscountService>();
            services.AddScoped<IPurchaseOrderAdditionalChargeService, PurchaseOrderAdditionalChargeService>();
            services.AddScoped<ITransactionTypeService, TransactionTypeService>();
            services.AddScoped<IRawMaterialPlanningService, RawMaterialPlanningService>();
            services.AddScoped<IConsignmentStockTransferLineService, ConsignmentStockTransferLineService>();
            services.AddScoped<IConsignmentStockTransferService, ConsignmentStockTransferService>();
            services.AddScoped<IHOReturnStockTransferService, HOReturnStockTransferService>();
            services.AddScoped<IHOReturnStockTransferLineService, HOReturnStockTransferLineService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IPriceListService, PriceListService>();
            services.AddScoped<IPriceListHeadService, PriceListHeadService>();

            #endregion

            var appSettings = appSettingsSection.Get<AppSettings>();
            var key = Encoding.ASCII.GetBytes(appSettings.Secret);
            var tokenValidatonParams = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true
            };

			// Auto Mapper Configurations
			var mappingConfig = new MapperConfiguration(mc =>
			{
				mc.AllowNullCollections = true;
				mc.ShouldMapMethod = (m => false);//this is solution
				mc.AddProfile(new MappingProfile());
			});

			IMapper mapper = mappingConfig.CreateMapper();

            services.AddSingleton(mapper);

            services.AddDbContextPool<MarangoniERPContext>(options => options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.AddSingleton(tokenValidatonParams);
            services.AddSingleton<JWT>();
            services.AddSingleton<IPasswordHasher<Domain.Entities.Administration.User>, CustomPasswordHasher>();

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = tokenValidatonParams;
            });

            services.AddResponseCompression(options =>
            {
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
            });

            services.Configure<BrotliCompressionProviderOptions>(options =>
            {
                options.Level = CompressionLevel.Optimal;
            });
            services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            app.UseExceptionHandler(builder =>
            {
                builder.Run(async context =>
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    var error = context.Features.Get<IExceptionHandlerFeature>();

                    if (error != null)
                    {
                        context.Response.AddApplicationError(error.Error.Message);
                        await context.Response.WriteAsync(error.Error.Message);
                    }
                });
            });

            app.UseHttpsRedirection();

            app.UseRouting();

            // ✅ CORS must be after UseRouting and before UseAuthentication
            app.UseCors(opt => opt
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseResponseCompression();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
