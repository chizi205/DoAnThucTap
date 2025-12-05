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
using DevExpress.XtraGrid.Columns;
using System.Collections.Generic;
using System.Drawing.Printing;
using DevExpress.Utils;

namespace bai4
{
    public partial class Form_TaoPhieuXuatKho : Form
    {
        public Form_TaoPhieuXuatKho()
        {
            InitializeComponent();
        }
        ThongTinHoachToanTableAdapter adt_ttht = new ThongTinHoachToanTableAdapter();
        private void Form_TaoPhieuXuatKho_Load(object sender, EventArgs e)
        {
            load_LookupEdit_XiNghiep();
            load_LookupEdit_MaHang();
        }
        private void load_LookupEdit_XiNghiep()
        {
            DataTable dt = adt_ttht.GetDataBy_XiNghiep();
            lookUpEdit_XiNghiep.Properties.DataSource = dt;
            lookUpEdit_XiNghiep.Properties.DisplayMember = "TenPhongBan";
            lookUpEdit_XiNghiep.Properties.ValueMember = "TenPhongBan";
            // Xóa cột cũ nếu có
            lookUpEdit_XiNghiep.Properties.Columns.Clear();

            // Duyệt các cột trong DataTable và ẩn hết trừ "TenPhongBan"
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "TenPhongBan")
                {
                    lookUpEdit_XiNghiep.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col.ColumnName, "Xí Nghiệp"));
                }
                else
                {
                    // Thêm cột nhưng ẩn
                    lookUpEdit_XiNghiep.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col.ColumnName) { Visible = false });
                }
            }
        }
        private void load_LookupEdit_MaHang()
        {
            DataTable dt = adt_ttht.GetDataBy_MaHang();
            searchLookUpEdit_MaHang.Properties.DataSource = dt;
            searchLookUpEdit_MaHang.Properties.DisplayMember = "MaHang";
            searchLookUpEdit_MaHang.Properties.ValueMember = "MaHang";

            // Xóa cột cũ nếu có
            searchLookUpEdit_MaHang.Properties.View.Columns.Clear();

            // Tạo lại cột hiển thị: chỉ cho phép hiển thị cột "MaHang"
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "MaHang")
                {
                    searchLookUpEdit_MaHang.Properties.View.Columns.AddVisible("MaHang", "Mã hàng");
                }
                else
                {
                    // Thêm nhưng ẩn (hoặc bỏ qua nếu không cần truy xuất ngầm)
                    var column = searchLookUpEdit_MaHang.Properties.View.Columns.AddVisible(col.ColumnName);
                    column.Visible = false;
                }
            }
        }
        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        PhieuXuatKhoTableAdapter adt_pxk = new PhieuXuatKhoTableAdapter();
        private void btn_Tao_Click(object sender, EventArgs e)
        {
            if (lookUpEdit_XiNghiep.EditValue == null ||searchLookUpEdit_MaHang.EditValue== null || string.IsNullOrEmpty(txt_KhachHang.Text)  || string.IsNullOrEmpty(txt_NguoiTao.Text))
            {
                MessageBox.Show("Thông tin nhập vào không hợp lệ!!", "Thông báo");
                return;
            }
            string donvi = Convert.ToString(lookUpEdit_XiNghiep.EditValue);
            string mahang= Convert.ToString(Convert.ToString(searchLookUpEdit_MaHang.EditValue));
            string khachhang = txt_KhachHang.Text;
            string lydo = txt_LyDo.Text;
            string nguoitao = txt_NguoiTao.Text;
            adt_pxk.GetDataBy_InsertPhieuXuatKho(donvi, mahang, khachhang, lydo, nguoitao);
            MessageBox.Show("Thêm thành công", "Thông báo");
            lookUpEdit_XiNghiep.EditValue = null;
            searchLookUpEdit_MaHang.EditValue = null;
            txt_KhachHang.Text = "";
            txt_LyDo.Text = "";
            txt_NguoiTao.Text = "";
        }

        
    }
}
