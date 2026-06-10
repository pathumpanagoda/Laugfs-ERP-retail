using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Module
    {
        public enum ModuleType
        {
            Administration = 1,
            Finance = 2,
            FixedAssets = 3,
            HumanResource = 4,
            Inventory = 5,
            Manufacturing = 6,
            Procurement = 7,
            SalesAndMarketing = 8
        }

        public enum DocumentType
        {
            NA = 0,

            #region Procurement Module

            PurchaseOrder = 1,
            PRN = 3,
            SupplementaryManufacture = 4,
            Supplier = 5,
            Quotation = 6,
            ServiceOrder = 8,
            ServiceInvoice = 10,
            InboundSubContractOrder = 12,
            OutboundSubContractOrder = 13,
            ExchangeOrder = 14,
            InboundLoanRequest = 19,
            OutboundLoanRequest = 23,
            InternalServiceInvoice = 20,
            PurchaseReturn = 25,
            ServiceQuotation = 49,
            AOD = 104,
            ServiceInvoiceReversal = 112,
            #endregion

            #region  Inventory Module
            GRN = 2,
            Product = 7,
            StockTransfer = 11,
            StockTake = 15,
            ShipmentQC = 16,
            ShipmentQCReturn = 17,
            MRN = 22,
            GoodsDispatchNotes = 24,
            InternalOrder = 26,
            InternalReturn = 28,
            AdviceOfDispatch = 31,
            StockAdjustment = 32,
            InternalDispatch = 33,
            StockTransferReceipt = 37,
            GatePass = 39,
            ShipmentCosting = 50,
            Warehouse = 52,
            ProductERPCode = 55,
            SemiFinishedGoodsQCScanning = 61,
            StockCountSheet = 92,
            BundleProduct = 103,
            GRNReversal = 111,
            InternalDispatchReversal = 119,
            ShipmentQCReversal = 122,
            ShipmentQCReturnReversal = 123,
            ShipmentCostingReversal = 126,
            GDNReversal = 129,
            InternalReturnReversal = 130,
            ConsignmentStockTransfer = 147,
            HOReturnStockTransfer = 151,
            #endregion

            #region  Sales Module

            SalesOrder = 9,
            SalesInquiry = 18,
            Customer = 21,
            PackingList = 27,
            LoadingPlan = 29,
            PerformaInvoice = 30,
            CommercialInvoice = 34,
            SalesInvoice = 35,
            SalesReturn = 36,
            SalesServiceInvoice = 38,
            SalesServiceOrder = 64,
            ServiceInquiry = 66,
            SalesInvoiceWalkIn = 67,
            FreeIssues = 68,
            DiscountSchemes = 83,
            ConsignmentSalesInvoice = 99,
            CustomerPayment = 105,
            Promotion = 110,
            SalesInvoiceReversal = 124,
            SalesServiceInvoiceReversal = 125,
            SalesServiceOrderJob = 127,
            SalesServiceOrderJobReversal = 132,
            SalesInvoiceWalkInReversal = 135,
            CustomerPaymentReversal = 137,
            SalesInvoiceFreeIssue = 139,
            SalesInvoiceWalkInFreeIssue = 140,
            SalesServiceOrderFreeIssue = 141,
            SalesServiceInvoiceFreeIssue = 142,
            ConsignmentSalesReturn = 148,
            SFAConsignmentInvoice = 149,
            SFAConsignmentReturn = 150,
            PriceList = 153,
            #endregion

            #region Finance Module

            BankAdjustment = 40,
            ManualJournal = 41,
            PaymentAdvice = 42,
            ReceiptAdvice = 43,
            OutboundPayment = 44,
            InboundReceipt = 46,
            PettyCash = 54,
            TaxType = 65,
            PettyCashIOU = 76,
            PettyCashIOUSettlement = 97,
            PettyCashReimbursement = 98,
            PaymentAdviceSetOff = 101,
            OutboundPaymentReferenceNumber = 105,
            InboundReceiptReferenceNumber = 107,
            PaymentAdviceReversal = 113,
            ReceiptAdviceReversal = 114,
            ReceiptAdviceCustomerAdvanceSetOff = 115,
            InboundReceiptReversal = 116,
            OutboundPaymentReversal = 117,
            BankReconciliation = 118,
            ReceiptAdviceSupplierRefundSetOff = 120,
            PaymentAdviceCustomerRefundSetOff = 121,
            PettyCashIOURefund = 128,
            InboundReceiptReturned = 131,
            PettyCashReversal = 133,
            BankAdjustmentReversal = 134,
            OutboundPaymentReturned = 136,
            ManualJournalReversal = 138,
            AccountMappingLine = 143,
            AccountMappingLineDetail = 144,
            CreditAdvice = 145,
            DebitAdvice =146,
            #endregion

            #region Manufacturing Module

            Machine = 45,
            BillOfMaterial = 47,
            BillOfOperation = 51,
            ProductionPlanLine = 53,
            SemiFinishedGoodsProductionPlan = 56,
            ProductionPlan = 57,
            ProductionOrder = 58,
            ProductionQualityControl = 62,
            MaterialRequisitionPlan = 63,
            SemiFinishedGoodsProductionPlanSummary = 89,
            ProfileBuilding = 100,
            #endregion

            #region Common Module

            WorkFlow = 48,

            #endregion

            #region  FixedAssets Module
            FixedAsset = 59,
            #endregion

            #region  HR Module
            WorkStationCadre = 60,
            #endregion

            #region Account Mapping

            ProductionMRN = 90,
            CompoundProductionOrder = 91,
            SemiFinishedGoodIssue = 93,
            FinishedGoodQC = 94,
            
            #region Bank-Cash Common Accounts (Account Mapping)

            CashAndBankAccount = 69,
            ExchangeGain = 70,
            ExchangeLoss = 71,
            SpotDiscountPayment = 72,
            ExchangeLossReceipt = 73,
            CashAccount = 74,
            BankAccount = 75,
            PettyCashAccount = 96,
            SpotDiscountReceipt = 89,
            CreditCard = 108,
            Voucher = 109,
            #endregion

            #region Payment Advice Source Document Types (Account Mapping)

            SupplierAdvancePaymentAdvice = 95,
            CustomerRefundPaymentAdvice = 77,
            EmployeePaymentAdvice = 78,
            FundTransferPaymentAdvice = 84,
            SupplierCreditVoucherPaymentAdvice = 85,
            PaymentVoucherPaymentAdvice = 86,
            CustomVoucherPaymentAdvice = 102,

            #endregion

            #region Receipt Advice Source Document Types (Account Mapping)

            CustomerAdvanceReceiptAdvice = 79,
            SupplierRefundReceiptAdvice = 80,
            EmployeeReceiptAdvice = 81,
            CustomerRefundableDepositReceiptAdvice = 82,
            CustomerDebitVoucherReceiptAdvice = 87,
            ReceiptVoucherReceiptAdvice = 88,
            CustomVoucherReceiptAdvice = 106,  

            #endregion

            #endregion
        }
    }
}
