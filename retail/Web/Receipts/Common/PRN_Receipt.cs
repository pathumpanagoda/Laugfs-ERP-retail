using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Web.Receipts.Common
{
    public partial class PRN_Receipt : DevExpress.XtraReports.UI.XtraReport
    {
        public PRN_Receipt(int purchaseRequisitionNoteId)
        {
            InitializeComponent();
            PRNId.Value = purchaseRequisitionNoteId;
        }

    }
}
