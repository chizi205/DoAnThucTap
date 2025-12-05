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
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Tile;
using DevExpress.XtraEditors.TableLayout;

namespace bai4
{
    public partial class Form_DSPhieuGiaCongXuatKho : Form
    {
        public Form_DSPhieuGiaCongXuatKho()
        {
            InitializeComponent();
        }
        ThongTinHoachToanTableAdapter adt_ttht = new ThongTinHoachToanTableAdapter();
        PhieuXuatKhoTableAdapter adt_pxk = new PhieuXuatKhoTableAdapter();
        private void Form_DSPhieuGiaCongXuatKho_Load(object sender, EventArgs e)
        {
            date_TuNgay.EditValue = DateTime.Now;
            date_DenNgay.EditValue = DateTime.Now;
            load_LookupEdit_XiNghiep();
            load_data();


        }
        void load_data()
        {
            // Tạo TileView
            PhieuXuatKho1TableAdapter adt_pxk1 = new PhieuXuatKho1TableAdapter();
            gridControl_data.MainView = tileView1;
            string donvi = lookUpEdit_XiNghiep.EditValue?.ToString() ?? "";
            string tungay = Convert.ToDateTime(date_TuNgay.EditValue).ToString("yyyy-MM-dd");
            string denngay = Convert.ToDateTime(date_DenNgay.EditValue).ToString("yyyy-MM-dd");
            DataTable dt = adt_pxk1.GetDataBy_DSPhieuXuatKho(tungay,denngay,donvi);          // Gán dữ liệu
            gridControl_data.DataSource = dt;
            tileView1.Appearance.ViewCaption.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            tileView1.ViewCaption = "DANH SÁCH PHIẾU GIA CÔNG - XUẤT KHO " + donvi + " TỪ NGÀY " + tungay + " ĐẾN NGÀY " + denngay; 
            // Nhóm theo trạng thái
            tileView1.Columns["NhomTrangThai_HienThi"].GroupIndex = 0;

            // Cấu hình số dòng cho mỗi tile (5 dòng)
            tileView1.TileRows.Clear();
            tileView1.TileRows.Add(new TableRowDefinition()); // Row 0 - Barcode
            tileView1.TileRows.Add(new TableRowDefinition()); // Row 1 - Người tạo
            tileView1.TileRows.Add(new TableRowDefinition()); // Row 2 - Ngày tạo
            tileView1.TileRows.Add(new TableRowDefinition()); // Row 3 - Khách
            tileView1.TileRows.Add(new TableRowDefinition()); // Row 4 - Lý do

            // Xóa mẫu cũ
            tileView1.TileTemplate.Clear();

            // Barcode (dòng đầu, căn trái hoặc giữa tùy bạn)
            tileView1.TileTemplate.Add(new TileViewItemElement
            {
                Column = tileView1.Columns["Barcode"],
                RowIndex = 0,
                TextAlignment = TileItemContentAlignment.TopCenter,
                Appearance = { Normal = { Font = new Font("Segoe UI", 10, FontStyle.Bold) } }
            });

            // Người tạo
            tileView1.TileTemplate.Add(new TileViewItemElement
            {
                Column = tileView1.Columns["NguoiTao"],
                RowIndex = 1,
                Text = "Người tạo: {0}",
                TextAlignment = TileItemContentAlignment.MiddleLeft
            });

            // Ngày tạo
            tileView1.TileTemplate.Add(new TileViewItemElement
            {
                Column = tileView1.Columns["ThoiGianTao"],
                RowIndex = 2,
                Text = "Ngày tạo: {0:dd/MM/yyyy}",
                TextAlignment = TileItemContentAlignment.MiddleLeft
            });

            // Khách hàng
            tileView1.TileTemplate.Add(new TileViewItemElement
            {
                Column = tileView1.Columns["KhachHang"],
                RowIndex = 3,
                Text = "Khách: {0}",
                TextAlignment = TileItemContentAlignment.MiddleLeft
            });

            // Lý do
            tileView1.TileTemplate.Add(new TileViewItemElement
            {
                Column = tileView1.Columns["LyDo"],
                RowIndex = 4,
                Text = "Lý do: {0}",
                TextAlignment = TileItemContentAlignment.MiddleLeft,
                Name = "elementLyDo" // 👈 Bắt buộc để xử lý sau
            });

            // Hiển thị theo chiều dọc
            tileView1.OptionsTiles.Orientation = Orientation.Vertical;

            // Hiển thị panel lọc
            tileView1.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways;
        }
        private void load_LookupEdit_XiNghiep()
        {
            // Lấy dữ liệu từ DB
            DataTable dt = adt_ttht.GetDataBy_XiNghiep();

            // Gán DataSource cho RepositoryItemLookUpEdit
            RepositoryItemLookUpEdit repoXiNghiep = lookUpEdit_XiNghiep.Edit as RepositoryItemLookUpEdit;

            if (repoXiNghiep != null)
            {
                repoXiNghiep.DataSource = dt;
                repoXiNghiep.DisplayMember = "TenPhongBan";
                repoXiNghiep.ValueMember = "TenPhongBan";

                // Xóa cột cũ nếu có
                repoXiNghiep.Columns.Clear();

                // Duyệt và thêm lại cột
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName == "TenPhongBan")
                    {
                        repoXiNghiep.Columns.Add(new LookUpColumnInfo(col.ColumnName, "Xí Nghiệp"));
                    }
                    else
                    {
                        repoXiNghiep.Columns.Add(new LookUpColumnInfo(col.ColumnName) { Visible = false });
                    }
                }

                // ✅ Gán giá trị mặc định là dòng đầu tiên
                if (dt.Rows.Count > 0)
                {
                    lookUpEdit_XiNghiep.EditValue = dt.Rows[0]["TenPhongBan"];
                }
            }
        }

        private void date_TuNgay_EditValueChanged(object sender, EventArgs e)
        {
        }

        private void date_DenNgay_EditValueChanged(object sender, EventArgs e)
        {
            
        }
        

        private void lookUpEdit_XiNghiep_EditValueChanged(object sender, EventArgs e)
        {
          
        }

        private void btn_TaoPhieu_ItemClick(object sender, ItemClickEventArgs e)
        {
            Form_TaoPhieuXuatKho form = new Form_TaoPhieuXuatKho();
            form.FormClosed += Form_FormClosed;
            form.ShowDialog();
        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            load_data();
        }

        private void btn_Xem_ItemClick(object sender, ItemClickEventArgs e)
        {

            load_data();

        }

        private void tileView1_DoubleClick(object sender, EventArgs e)
        {
            // Lấy thông tin hàng được nhấp
            TileView view = sender as TileView;
            if (view.FocusedRowHandle < 0) return;

            // Lấy dữ liệu hàng đang chọn (ví dụ lấy Barcode)
            string barcode = view.GetRowCellValue(view.FocusedRowHandle, "Barcode")?.ToString();

            this.Hide();
            Form_XacNhanPhieuGiaCong form = new Form_XacNhanPhieuGiaCong(barcode);
            form.FormClosed += Form_FormClosed1;
            form.ShowDialog();
        }

        private void Form_FormClosed1(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }
    }
}
