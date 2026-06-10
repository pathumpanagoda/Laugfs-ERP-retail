using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Common
{
    public class SupportDataController : BaseController
    {

        // GET: SupportData
        public ActionResult Index(int type)
        {
            InitView(type);
            return View("~/Views/Common/SupportData/Index.cshtml");
        } 

        public ActionResult CreditDays(int type)  
        {
            InitView(type);
            return View("~/Views/Common/SupportData/CreditDays.cshtml");
        }

        public ActionResult ChargeInformations(int type)    
        {
            InitView(type);
            return View("~/Views/Common/SupportData/ChargeInformations.cshtml");
        }

        public ActionResult OverheadInformations(int type)  
        {
            InitView(type);
            return View("~/Views/Common/SupportData/OverheadInformations.cshtml");
        }
        public ActionResult TxnReasons()
        {
            InitTxnReasonsView();
            return View("~/Views/Common/SupportData/TxnReasons.cshtml");
        }

        public ActionResult OtherActivities()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Other Activities", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Other Activities", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Other Activities", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.Title = "Other Activities";
            ViewBag.Module = "Manufacturing";
            ViewBag.AddHeader = "New Activity";
            ViewBag.EditHeader = "Edit Activity";
            ViewBag.TypeEnum = 40;

            return View("~/Views/Common/SupportData/OtherActivities.cshtml");
        }

        private void InitTxnReasonsView()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Transaction Reasons", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Transaction Reasons", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Transaction Reasons", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.Title = "Transaction Reasons";
            ViewBag.Module = "Administration";
            ViewBag.AddHeader = "New Reason";
            ViewBag.EditHeader = "Edit Reason";
        }

        private void InitView(int type)
        {
            switch (type)
            {
                case 1:
                    ViewBag.CanCreate = IsPermissionAssigned("User Titles", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("User Titles", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("User Titles", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "User Titles";
                    ViewBag.Module = "Administration";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New User Title";
                    ViewBag.EditHeader = "Edit User Title";
                    ViewBag.TypeEnum = 1;
                    break;
                case 2:
                    ViewBag.CanCreate = IsPermissionAssigned("Supplier Groups", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Supplier Groups", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Supplier Groups", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Supplier Groups";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Supplier Group";
                    ViewBag.EditHeader = "Edit Supplier Group";
                    ViewBag.TypeEnum = 2;
                    break;
                case 3:
                    ViewBag.CanCreate = IsPermissionAssigned("Supplier Types", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Supplier Types", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Supplier Types", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Supplier Types";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Supplier Type";
                    ViewBag.EditHeader = "Edit Supplier Type";
                    ViewBag.TypeEnum = 3;
                    break;
                case 4:
                    ViewBag.CanCreate = IsPermissionAssigned("Supplier Payment Terms", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Supplier Payment Terms", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Supplier Payment Terms", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Supplier Payment Terms";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Supplier Payment Term";
                    ViewBag.EditHeader = "Edit Supplier Payment Term";
                    ViewBag.TypeEnum = 4;
                    break;
                case 5:
                    ViewBag.CanCreate = IsPermissionAssigned("Customer Payment Terms", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Customer Payment Terms", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Customer Payment Terms", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Customer Payment Terms";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Customer Payment Term";
                    ViewBag.EditHeader = "Edit Customer Payment Term";
                    ViewBag.TypeEnum = 5;
                    break;
                case 6:
                    ViewBag.CanCreate = IsPermissionAssigned("Supplementary Manufacturers Categories", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Supplementary Manufacturers Categories", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Supplementary Manufacturers Categories", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Supplementary Manufacturers Categories";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Supplementary Manufacturers Category";
                    ViewBag.EditHeader = "Edit Supplementary Manufacturers Cetagory";
                    ViewBag.TypeEnum = 6;
                    break;
                case 7:
                    ViewBag.CanCreate = IsPermissionAssigned("Supplier Credit Days", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Supplier Credit Days", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Supplier Credit Days", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Supplier Credit Days";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Supplier Credit Day";
                    ViewBag.EditHeader = "Edit Supplier Credit Day";
                    ViewBag.TypeEnum = 7;
                    break;
                case 8:
                    ViewBag.CanCreate = IsPermissionAssigned("Customer Credit Days", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Customer Credit Days", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Customer Credit Days", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Customer Credit Days";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Customer Credit Days";
                    ViewBag.EditHeader = "Edit Customer Credit Days";
                    ViewBag.TypeEnum = 8;
                    break;
                case 9:
                    ViewBag.CanCreate = IsPermissionAssigned("Country Of Origin", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Country Of Origin", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Country Of Origin", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Country Of Origin";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Suppliers";
                    ViewBag.AddHeader = "New Country Of Origin";
                    ViewBag.EditHeader = "Edit Country Of Origin";
                    ViewBag.TypeEnum = 9;
                    break;
                case 10:
                    ViewBag.CanCreate = IsPermissionAssigned("Shipment QC Parameters", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Shipment QC Parameters", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Shipment QC Parameters", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Shipment QC Parameters";
                    ViewBag.Module = "Inventory";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Shipment QC Parameters";
                    ViewBag.EditHeader = "Edit Shipment QC Parameters";
                    ViewBag.TypeEnum = 10;
                    break;
                case 12:
                    ViewBag.CanCreate = IsPermissionAssigned("Product Brands", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Product Brands", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Product Brands", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Product Brands";
                    ViewBag.Module = "Inventory";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Product Brand";
                    ViewBag.EditHeader = "Edit Product Brand";
                    ViewBag.TypeEnum = 12;
                    break;
                case 14:
                    ViewBag.CanCreate = IsPermissionAssigned("Employee Categories", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Employee Categories", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Employee Categories", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Employee Categories";
                    ViewBag.Module = "HR";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Employee Category";
                    ViewBag.EditHeader = "Edit Employee Category";
                    ViewBag.TypeEnum = 14;
                    break;
                case 15:
                    ViewBag.CanCreate = IsPermissionAssigned("Employee Groups", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Employee Groups", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Employee Groups", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Employee Groups";
                    ViewBag.Module = "HR";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Employee Group";
                    ViewBag.EditHeader = "Edit Employee Group";
                    ViewBag.TypeEnum = 15;
                    break;
                case 16:
                    ViewBag.CanCreate = IsPermissionAssigned("Fixed Asset Groups", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Fixed Asset Groups", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Fixed Asset Groups", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Fixed Asset Groups";
                    ViewBag.Module = "Fixed Asset";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Fixed Asset Group";
                    ViewBag.EditHeader = "Edit Fixed Asset Group";
                    ViewBag.TypeEnum = 16;
                    break;
                case 17:
                    ViewBag.CanCreate = IsPermissionAssigned("Customer Types", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Customer Types", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Customer Types", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Customer Types";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Customer Type";
                    ViewBag.EditHeader = "Edit Customer Type";
                    ViewBag.TypeEnum = 17;
                    break;
                case 18:
                    ViewBag.CanCreate = IsPermissionAssigned("Customer Groups", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Customer Groups", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Customer Groups", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Customer Groups";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Customer Group";
                    ViewBag.EditHeader = "Edit Customer Group";
                    ViewBag.TypeEnum = 18;
                    break;
                case 19:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Packing Methods";
                    ViewBag.Module = "Administration";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Packing Method";
                    ViewBag.EditHeader = "Edit Packing Method";
                    ViewBag.TypeEnum = 19;
                    break;
                case 20:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Applicable Transactions Reason";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Applicable Transactions Reason";
                    ViewBag.EditHeader = "Edit Applicable Transactions";
                    ViewBag.TypeEnum = 20;
                    break;
                case 21:
                    ViewBag.CanCreate = IsPermissionAssigned("Purchase Return Reason", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Purchase Return Reason", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Purchase Return Reason", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Purchase Return Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Purchase Return Reason";
                    ViewBag.EditHeader = "Edit Purchase Return Reason";
                    ViewBag.TypeEnum = 21;
                    break;
                case 22:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Purchase Requisition Note Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Purchase Requisition Note Reason";
                    ViewBag.EditHeader = "Edit Purchase Requisition Note Reason";
                    ViewBag.TypeEnum = 22;
                    break;
                case 23:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Inbound Loan Request Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Inbound Loan Request Reason";
                    ViewBag.EditHeader = "Edit Inbound Loan Request Reason";
                    ViewBag.TypeEnum = 23;
                    break;
                case 24:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Service Invoice (Internal) Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Service Invoice (Internal) Reason";
                    ViewBag.EditHeader = "Edit Service Invoice (Internal) Reason";
                    ViewBag.TypeEnum = 24;
                    break;
                case 25:
                    ViewBag.CanCreate = IsPermissionAssigned("Exchange Order Reason", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Exchange Order Reason", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Exchange Order Reason", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Exchange Order Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Exchange Order Reason";
                    ViewBag.EditHeader = "Edit Exchange Order Reason";
                    ViewBag.TypeEnum = 25;
                    break;
                case 26:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Material Requisition Note (MRN) Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Material Requisition Note (MRN) Reason";
                    ViewBag.EditHeader = "Edit Material Requisition Note (MRN) Reason";
                    ViewBag.TypeEnum = 26;
                    break;
                case 27:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Internal Dispatch Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Internal Dispatch Reason";
                    ViewBag.EditHeader = "Edit Internal Dispatch Reason";
                    ViewBag.TypeEnum = 27;
                    break;
                case 28:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Internal Return Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Internal Return Reason";
                    ViewBag.EditHeader = "Edit Internal Return Reason";
                    ViewBag.TypeEnum = 28;
                    break;
                case 29:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Goods Dispatch Note (Shipment) Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Goods Dispatch Note (Shipment) Reason";
                    ViewBag.EditHeader = "Edit Goods Dispatch Note (Shipment) Reason";
                    ViewBag.TypeEnum = 29;
                    break;
                case 30:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Advice Of Despatch Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Advice Of Despatch Reason";
                    ViewBag.EditHeader = "Edit Advice Of Despatch Reason";
                    ViewBag.TypeEnum = 30;
                    break;
                case 31:
                    ViewBag.Title = "Internal Order (Make To Stock) Reason";
                    ViewBag.Module = "Procurement";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Internal Order (Make To Stock) Reason";
                    ViewBag.EditHeader = "Edit Internal Order (Make To Stock) Reason";
                    ViewBag.TypeEnum = 31;
                    break;
                case 32:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Stock Adjustment Reason";
                    ViewBag.Module = "Inventory";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Stock Adjustment Reason";
                    ViewBag.EditHeader = "Edit Stock Adjustment Reason";
                    ViewBag.TypeEnum = 32;
                    break;
                case 34:
                    ViewBag.CanCreate = IsPermissionAssigned("Charge Groups", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Charge Groups", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Charge Groups", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Charge Groups";
                    ViewBag.Module = "Finance";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Charge Group";
                    ViewBag.EditHeader = "Edit Charge Group";
                    ViewBag.TypeEnum = 34;
                    break;
                case 35:
                    ViewBag.CanCreate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Packing Methods", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Charge Informations";
                    ViewBag.Module = "Finance";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Charge Information";
                    ViewBag.EditHeader = "Edit Charge Information";
                    ViewBag.TypeEnum = 35;
                    break;
                case 36:
                    ViewBag.CanCreate = IsPermissionAssigned("Sales Return Reasons", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Sales Return Reasons", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Sales Return Reasons", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Sales Return Reasons";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Sales Return Reason";
                    ViewBag.EditHeader = "Edit Sales Return Reason";
                    ViewBag.TypeEnum = 36;
                    break;
                case 37:
                    ViewBag.CanCreate = IsPermissionAssigned("Overhead Information", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Overhead Information", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Overhead Information", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Overhead Informations";
                    ViewBag.Module = "Manufacturing";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Overhead Information";
                    ViewBag.EditHeader = "Edit Overhead Information";
                    ViewBag.TypeEnum = 37;
                    break;
                case 38:
                    ViewBag.CanCreate = IsPermissionAssigned("Mould Categories", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Mould Categories", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Mould Categories", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Mould Categories";
                    ViewBag.Module = "Manufacturing";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Mould Category";
                    ViewBag.EditHeader = "Edit Mould Category";
                    ViewBag.TypeEnum = 38;
                    break;
                case 39:
                    ViewBag.CanCreate = IsPermissionAssigned("Price Lists", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Price Lists", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Price Lists", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Price Lists";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Price List";
                    ViewBag.EditHeader = "Edit Price List";
                    ViewBag.TypeEnum = 39;
                    break;
                case 41:
                    ViewBag.CanCreate = IsPermissionAssigned("Tyre QC Parameters", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Tyre QC Parameters", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Tyre QC Parameters", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Tyre QC Parameters";
                    ViewBag.Module = "Manufacturing";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Tyre QC Parameter";
                    ViewBag.EditHeader = "Edit Tyre QC Parameter";
                    ViewBag.TypeEnum = 41;
                    break;
                case 42:
                    ViewBag.CanCreate = IsPermissionAssigned("Fixed Asset Locations", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Fixed Asset Locations", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Fixed Asset Locations", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Fixed Asset Locations";
                    ViewBag.Module = "Fixed Asset";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Fixed Asset Location";
                    ViewBag.EditHeader = "Edit Fixed Asset Location";
                    ViewBag.TypeEnum = 42;
                    break;
                case 43:
                    ViewBag.CanCreate = IsPermissionAssigned("Source Types", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Source Types", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Source Types", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Source Types";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Source Type";
                    ViewBag.EditHeader = "Edit Source Type";
                    ViewBag.TypeEnum = 43;
                    break;
                case 44:
                    ViewBag.CanCreate = IsPermissionAssigned("Product Dies", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Product Dies", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Product Dies", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Die Creation";
                    ViewBag.Module = "Manufacturing";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Die";
                    ViewBag.EditHeader = "Edit Die";
                    ViewBag.TypeEnum = 44;
                    break;
                case 45:
                    ViewBag.CanCreate = IsPermissionAssigned("Fixed Asset Types", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Fixed Asset Types", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Fixed Asset Types", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Fixed Asset Types";
                    ViewBag.Module = "Fixed Asset";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Fixed Asset Type";
                    ViewBag.EditHeader = "Edit Fixed Asset Type";
                    ViewBag.TypeEnum = 45;
                    break;
                case 46:
                    ViewBag.CanCreate = IsPermissionAssigned("Product Brands", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Product Brands", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Product Brands", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Product Type";
                    ViewBag.Module = "Inventory";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Product Type";
                    ViewBag.EditHeader = "Edit Product Type";
                    ViewBag.TypeEnum = 46;
                    break;
                case 47:
                    ViewBag.CanCreate = IsPermissionAssigned("Ship To Location", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
                    ViewBag.CanUpdate = IsPermissionAssigned("Ship To Location", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
                    ViewBag.CanDelete = IsPermissionAssigned("Ship To Location", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

                    ViewBag.Title = "Ship To Location";
                    ViewBag.Module = "Sales";
                    ViewBag.SubModule = "Settings";
                    ViewBag.AddHeader = "New Ship To Location";
                    ViewBag.EditHeader = "Edit Ship To Location";
                    ViewBag.TypeEnum = 47;
                    break;
            }
        }
    }
}