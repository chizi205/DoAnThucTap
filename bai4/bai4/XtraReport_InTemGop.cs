using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace bai4
{
    public partial class XtraReport_InTemGop : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraReport_InTemGop()
        {
            InitializeComponent();
        }
        int stt = 0;
        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            stt = 0;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            stt++;
            string soLopTrai = GetCurrentColumnValue("SoLopTrai")?.ToString();
            string lot = GetCurrentColumnValue("Lot")?.ToString();
            xrLabel_GhepChuoi.Text = $"{stt}-{soLopTrai}({lot})";
        }
    }
}
