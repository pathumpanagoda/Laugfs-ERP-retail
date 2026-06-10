using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class AuditLog
    {
        #region Actions
        public const string CREATE = "CREATE";
        public const string UPDATE = "UPDATE";
        public const string UPDATE_MACHINE_MOULDS = "UPDATE_MACHINE_MOULDS";
        public const string CANCEL = "CANCEL";
        public const string VIEW = "VIEW";
        public const string SUBMIT = "SUBMIT";
        public const string ACTIVATED = "ACTIVATED";
        public const string DEACTIVATED = "DEACTIVATED";
        public const string CONVERT = "CONVERT";
        public const string SENT_TO_QC = "SENT TO QC";
        public const string QC_COMPLETED = "QC COMPLETED";
        public const string CREATE_NEW_VERSION = "CREATE NEW VERSION";
        public const string COMPLETED = "COMPLETED";
        public const string REVERSED = "REVERSED";
        public const string CONVERTED_SALES_INVOICE = "CONVERTED_SALES_INVOICE";
        public const string CONVERTED_GRN = "CONVERTED_GRN";
        public const string CONFIRMED = "CONFIRMED";
        public const string CONVERTED_LOADING_PLAN = "CONVERTED_LOADING_PLAN";
        public const string CONVERTED_COMMERCIAL_INVOICE = "CONVERTED_COMMERCIAL_INVOICE";
        public const string CONVERTED_PACKING_LIST = "CONVERTED_PACKING_LIST";
        public const string SUBMIT_FOR_COSTING = "SUBMIT_FOR_COSTING";
        public const string PENDING_APPROVAL = "PENDING_APPROVAL";
        public const string APPROVED = "APPROVED";
        public const string REJECTED = "REJECTED";
        public const string CANCELLED = "CANCELLED";
        public const string DELETED = "DELETED";
        public const string PRODUCTION_ORDER_SCRAPPED = "PRODUCTION_ORDER_SCRAPPED";
        #endregion
    }
}
