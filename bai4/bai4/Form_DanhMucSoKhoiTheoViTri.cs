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
using System.Drawing;
using DevExpress.XtraTreeList.Nodes;
using System.Collections.Generic;
namespace bai4
{
    public partial class Form_DanhMucSoKhoiTheoViTri : Form
    {
        public Form_DanhMucSoKhoiTheoViTri()
        {
            InitializeComponent();
        }
        v_TongQuanViTriKho1TableAdapter adt = new v_TongQuanViTriKho1TableAdapter();
        private void Form_DanhMucSoKhoiTheoViTri_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.v_TongQuanViTriKho1' table. You can move, or remove it, as needed.
            this.v_TongQuanViTriKho1TableAdapter.Fill(this.quanLySanPham.v_TongQuanViTriKho1);
            treeList1.KeyFieldName = "VTId";
            treeList1.ParentFieldName = "ParentId";

            // Mở rộng tất cả các node (tùy chọn)
            treeList1.ExpandAll();
            treeList1.CustomDrawNodeCell += TreeList1_CustomDrawNodeCell;
            treeList1.CustomColumnDisplayText += TreeList1_CustomColumnDisplayText;
           
        }
      
        private void TreeList1_CustomColumnDisplayText(object sender, DevExpress.XtraTreeList.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "ChiemDung" && e.Value != null && e.Value != DBNull.Value)
            {
                double val;
                if (double.TryParse(e.Value.ToString(), out val))
                {
                    e.DisplayText = val.ToString("0.##") + " %";
                }
            }
        }

        private void TreeList1_CustomDrawNodeCell(object sender, DevExpress.XtraTreeList.CustomDrawNodeCellEventArgs e)
        {
            if (e.Column.FieldName == "ChiemDung")
            {
                object valObj = e.CellValue;
                if (valObj != null && valObj != DBNull.Value)
                {
                    double val = Convert.ToDouble(valObj);

                    if (val == 0)
                    {
                        e.Appearance.BackColor = Color.White;
                        e.Appearance.ForeColor = Color.Black;
                    }
                    else if (val > 0 && val < 50)
                    {
                        e.Appearance.BackColor = Color.Red;
                        e.Appearance.ForeColor = Color.White;
                    }
                    else if (val >= 51 && val < 100)
                    {
                        e.Appearance.BackColor = Color.Green;
                        e.Appearance.ForeColor = Color.White;
                    }
                }
            }
        }
    }
}
