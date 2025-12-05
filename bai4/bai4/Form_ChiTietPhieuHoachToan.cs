using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ExcelDataReader;
using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.Repository;
using ClosedXML.Excel;
using DevExpress.XtraReports.UI;
using System.Net.Mail;
using bai4.QuanLySanPhamTableAdapters;
using System.Linq;
using DevExpress.XtraGrid.Columns;
using DevExpress.Data;
using System.Collections.Generic;
namespace bai4
{
    public partial class Form_ChiTietPhieuHoachToan : Form
    {
        public Form_ChiTietPhieuHoachToan()
        {
            InitializeComponent();
        }
        ChiTietPhieuHoachToanTableAdapter adt_ctht = new ChiTietPhieuHoachToanTableAdapter();
        QuanLySanPham.ChiTietPhieuHoachToanDataTable table_ctht = new QuanLySanPham.ChiTietPhieuHoachToanDataTable();
        private void Form_ChiTietPhieuHoachToan_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.ChiTietPhieuHoachToan' table. You can move, or remove it, as needed.
            this.chiTietPhieuHoachToanTableAdapter.Fill(this.quanLySanPham.ChiTietPhieuHoachToan);
            DataTable dt = adt_ctht.GetData();
            if (!dt.Columns.Contains("ChungLoaiGop"))
            {
                dt.Columns.Add("ChungLoaiGop", typeof(string)).ReadOnly = false;
            }
            foreach (DataRow row in dt.Rows)
            {
                string loai = row["LoaiNguyenLieu"]?.ToString() ?? "";
                string art = row["Art"]?.ToString() ?? "";
                row["ChungLoaiGop"] = $"{loai} - Art: {art}";
            }
            gridControl_data.DataSource = dt;

            // Cho phép chỉnh sửa trong GridView

            GridView view = gridView1;
            view.OptionsBehavior.AutoExpandAllGroups = true;
            view.ClearGrouping();
            view.Columns["ChungLoaiGop"].GroupIndex = 0;
            view.Columns["ChungLoaiGop"].Visible = false;
            gridView1.OptionsView.ShowFooter = true;
            for (int i = 0; i < gridView1.Columns.Count; i++)
            {
                GridColumn col = gridView1.Columns[i];
                if (col.ColumnType == typeof(int) ||
                    col.ColumnType == typeof(float) ||
                    col.ColumnType == typeof(double) ||
                    col.ColumnType == typeof(decimal))
                {
                    if (col.FieldName=="PhieuHoachToanId")
                    {
                        GridGroupSummaryItem summaryItem = new GridGroupSummaryItem()
                        {
                            FieldName = col.FieldName,
                            SummaryType =SummaryItemType.Count,
                            DisplayFormat = "{0:n0}",
                            ShowInGroupColumnFooter = col
                        };
                        col.SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count;
                        col.SummaryItem.DisplayFormat = "{0:n0}"; // 2 chữ số thập phân
                        gridView1.GroupSummary.Add(summaryItem);
                    }
                    else
                    {
                        GridGroupSummaryItem summaryItem = new GridGroupSummaryItem()
                        {
                            FieldName = col.FieldName,
                            SummaryType = SummaryItemType.Sum,
                            DisplayFormat = "{0:n2}",
                            ShowInGroupColumnFooter = col
                        };
                        col.SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum;
                        col.SummaryItem.DisplayFormat = "{0:n2}"; // 2 chữ số thập phân
                        gridView1.GroupSummary.Add(summaryItem);
                    }
                }
            }
        }

        private void btn_in_ItemClick(object sender, ItemClickEventArgs e)
        {
            XtraReport_ChiTietHoachToan report = new XtraReport_ChiTietHoachToan();
            report.DataSource =gridControl_data.DataSource;
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
        }
    }
}
