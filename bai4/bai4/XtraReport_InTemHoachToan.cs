using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Collections.Generic;
namespace bai4
{
    public partial class XtraReport_InTemHoachToan : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraReport_InTemHoachToan()
        {
            InitializeComponent();
        }
        int stt = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        { 
            stt++;
            string soLopTrai = GetCurrentColumnValue("SoLopTrai")?.ToString();
            string lot = GetCurrentColumnValue("Lot")?.ToString(); 
            xrLabel_GhepChuoi.Text = $"{stt}-{soLopTrai}({lot})";
        }

        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            stt = 0;
        }
    }
}
