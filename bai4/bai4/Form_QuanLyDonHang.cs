using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using bai4.QuanLySanPhamTableAdapters;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraReports.UI;
using DevExpress.XtraGrid;
namespace bai4
{
    public partial class Form_QuanLyDonHang : Form
    {
        NHANVIENTableAdapter adt_nv = new NHANVIENTableAdapter();
        QuanLySanPham.NHANVIENDataTable table_nv = new QuanLySanPham.NHANVIENDataTable();
        DONHANGTableAdapter adt_dh = new DONHANGTableAdapter();
        QuanLySanPham.DONHANGDataTable table_dh = new QuanLySanPham.DONHANGDataTable();
        QuanLySanPham.KHACHHANGDataTable table_kh = new QuanLySanPham.KHACHHANGDataTable();
        KHACHHANGTableAdapter adt_kh = new KHACHHANGTableAdapter();
        QuanLySanPham.VW_DONHANG_DAYDUDataTable table_vw_donhang_daydu = new QuanLySanPham.VW_DONHANG_DAYDUDataTable();
        VW_DONHANG_DAYDUTableAdapter sdt_vw_donhang_daydu = new VW_DONHANG_DAYDUTableAdapter();
        vw_chitiet_hoadonTableAdapter adt_cthd = new vw_chitiet_hoadonTableAdapter();
        QuanLySanPham.vw_chitiet_hoadonDataTable table_cthd = new QuanLySanPham.vw_chitiet_hoadonDataTable();
        SANPHAMTableAdapter adt_sp = new SANPHAMTableAdapter();
        QuanLySanPham.SANPHAMDataTable table_sp = new QuanLySanPham.SANPHAMDataTable();
        VW_SANPHAM_LOAITableAdapter adt_vw_sp_loai = new VW_SANPHAM_LOAITableAdapter();
        QuanLySanPham.VW_SANPHAM_LOAIDataTable table_vw_sp_loai = new QuanLySanPham.VW_SANPHAM_LOAIDataTable();
        CHITIETDONHANGTableAdapter adt_ctdh = new CHITIETDONHANGTableAdapter();
        QuanLySanPham.CHITIETDONHANGDataTable table_ctdh = new QuanLySanPham.CHITIETDONHANGDataTable();
        vw_chitiet_hoadon1TableAdapter adt_vw_cthd_sp = new vw_chitiet_hoadon1TableAdapter();
        QuanLySanPham.vw_chitiet_hoadon1DataTable table_vw_cthd_sp = new QuanLySanPham.vw_chitiet_hoadon1DataTable();
        public Form_QuanLyDonHang()
        {
            InitializeComponent();
        }

        private void Form_QuanLyDonHang_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.vw_chitiet_hoadon' table. You can move, or remove it, as needed.
            this.vw_chitiet_hoadonTableAdapter.Fill(this.quanLySanPham.vw_chitiet_hoadon);
            // TODO: This line of code loads data into the 'quanLySanPham.VW_DONHANG_DAYDU' table. You can move, or remove it, as needed.
            this.vW_DONHANG_DAYDUTableAdapter.Fill(this.quanLySanPham.VW_DONHANG_DAYDU);
            loadSearchLookUpEdit_KhachHang();
            loadSearchLookUpEdit_NhanVien();
            gridControl_ChiTietHD.DataSource = null;
            loadSanPhamCanTim();
        }
        public void loadSanPhamCanTim()
        {
            searchLookUpEdit_SanPhamThem.EditValue = null;
            searchLookUpEdit_SanPhamThem.Properties.DataSource = adt_sp.GetData();
            searchLookUpEdit_SanPhamThem.Properties.ValueMember = "MASP";
            searchLookUpEdit_SanPhamThem.Properties.DisplayMember = "TENSP";
            searchLookUpEdit_SanPhamThem.Properties.NullText = "-- Chọn sản phẩm --";
        }
        public void loadSearchLookUpEdit_NhanVien()
        {
            table_nv = adt_nv.GetData();
            searchLookUpEdit_NhanVien.Properties.DataSource = table_nv;
            searchLookUpEdit_NhanVien.Properties.ValueMember = "MANV";
            searchLookUpEdit_NhanVien.Properties.DisplayMember = "HOTEN";
            searchLookUpEdit_NhanVien.Properties.NullText = "-- Chọn nhân viên --";

            // Tạo cột hiển thị
            searchLookUpEdit_NhanVien.Properties.PopulateViewColumns();

            // Lấy GridView nội bộ
            GridView view = searchLookUpEdit_NhanVien.Properties.View;

            // Đặt caption cho cột cần hiển thị
            if (view.Columns["MANV"] != null)
                view.Columns["MANV"].Caption = "Mã NV";

            if (view.Columns["HOTEN"] != null)
                view.Columns["HOTEN"].Caption = "Họ tên";

            // Ẩn tất cả các cột khác
            foreach (GridColumn column in view.Columns)
            {
                if (column.FieldName != "MANV" && column.FieldName != "HOTEN")
                {
                    column.Visible = false;
                }
            }
            searchLookUpEdit_NhanVien.EditValue = null;
        }
        public void loadSearchLookUpEdit_KhachHang()
        {
            table_kh = adt_kh.GetData();
            searchLookUpEdit_KhachHang.Properties.DataSource = table_kh;
            searchLookUpEdit_KhachHang.Properties.ValueMember = "MAKH";
            searchLookUpEdit_KhachHang.Properties.DisplayMember = "HOTEN";
            searchLookUpEdit_KhachHang.Properties.NullText = "-- Chọn khách hàng --";

            // Tạo các cột trong View nếu chưa có
            searchLookUpEdit_KhachHang.Properties.PopulateViewColumns();

            // Lấy view để tùy chỉnh cột
            GridView view = searchLookUpEdit_KhachHang.Properties.View;

            // Chỉ giữ lại 4 cột
            foreach (GridColumn col in view.Columns)
            {
                string field = col.FieldName.ToUpper();
                if (field != "MAKH" && field != "HOTEN" && field != "DIENTHOAI" && field != "GIOITINH")
                    col.Visible = false;
            }
            // Đặt caption (tùy chỉnh tên hiển thị)
            if (view.Columns["MAKH"] != null) view.Columns["MAKH"].Caption = "Mã KH";
            if (view.Columns["HOTEN"] != null) view.Columns["HOTEN"].Caption = "Họ tên";
            if (view.Columns["DIENTHOAI"] != null) view.Columns["DIENTHOAI"].Caption = "SĐT";
            if (view.Columns["GIOITINH"] != null) view.Columns["GIOITINH"].Caption = "Giới tính";
            searchLookUpEdit_KhachHang.EditValue = null;
           
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            gridControl_HoaDon.DataSource = sdt_vw_donhang_daydu.GetData();
            gridControl_ChiTietHD.DataSource = null;
            gridControl_ChiTietHD.Enabled = false;
            groupControl_ChinhSua.Enabled = false;
            groupControl_ChiTietHD.Enabled = false ;
            searchLookUpEdit_KhachHang.EditValue = null;
            searchLookUpEdit_NhanVien.EditValue = null;
            dateEdit_Tu.EditValue = DateTime.Now;
            dateEdit_Den.EditValue = DateTime.Now;
            danhSachXoa.Clear();
        }
        private void btn_Tim_Click(object sender, EventArgs e)
        {
            DataTable dt = sdt_vw_donhang_daydu.GetData();
            DataView dv = new DataView(dt);
            string filter = "";
            DateTime? tuNgay = dateEdit_Tu.EditValue as DateTime?;
            DateTime? denNgay = dateEdit_Den.EditValue as DateTime?;
            object maNV = searchLookUpEdit_NhanVien.EditValue;
            object maKH = searchLookUpEdit_KhachHang.EditValue;

            // Lọc theo ngày
            if (tuNgay.HasValue)
                filter += $"NGAYTAO >= #{tuNgay:MM/dd/yyyy}#";

            if (denNgay.HasValue)
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"NGAYTAO <= #{denNgay:MM/dd/yyyy}#";
            }

            // Lọc theo mã nhân viên
            if (maNV != null && maNV.ToString() != "")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"MANV = {maNV}";
            }

            // Lọc theo mã khách hàng
            if (maKH != null && maKH.ToString() != "")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"MAKH = {maKH}";
            }
            dv.RowFilter = filter;
            gridControl_HoaDon.DataSource = dv;
        }

        private void gridControl_HoaDon_DoubleClick(object sender, EventArgs e)
        {
            GridView view = gridView1;
            if (view.FocusedRowHandle >= 0)
            {
                int mahd = Convert.ToInt32(view.GetRowCellValue(view.FocusedRowHandle, "MADON"));
                gridControl_ChiTietHD.DataSource = adt_cthd.GetDataBy(mahd);
                groupControl_ChiTietHD.Enabled = true;
                gridControl_ChiTietHD.Enabled = true;
                groupControl_ChinhSua.Enabled = true;
                gridView2.GroupSummary.Add(new GridGroupSummaryItem()
                {
                    FieldName = "SoLuong",
                    SummaryType = DevExpress.Data.SummaryItemType.Sum,
                    DisplayFormat = "SL nhóm: {0}"
                });
            }
        }

        private void btn_ResetHD_Click(object sender, EventArgs e)
        {
            GridView view = gridView1;
            if (view.FocusedRowHandle >= 0)
            {
                int mahd = Convert.ToInt32(view.GetRowCellValue(view.FocusedRowHandle, "MADON"));
                gridControl_ChiTietHD.DataSource = adt_cthd.GetDataBy(mahd);
                groupControl_ChiTietHD.Enabled = true;
                gridControl_ChiTietHD.Enabled = true;
                groupControl_ChinhSua.Enabled = true;
                danhSachXoa.Clear();
            }
        }
        List<(int madon, int masp)> danhSachXoa = new List<(int, int)>();
        private void btn_XoaSP_Click(object sender, EventArgs e)
        {
            // 1. Lấy danh sách các dòng được chọn
            int[] selectedRows = gridView2.GetSelectedRows();
            if (selectedRows.Length == 0) return;

            // 2. Tạo danh sách lưu các khóa cần xóa
            

            // 3. Lưu khóa các dòng cần xóa
            foreach (int rowHandle in selectedRows)
            {
                DataRow row = gridView2.GetDataRow(rowHandle);
                int madon = Convert.ToInt32(row["MaDonHang"]);
                int masp = Convert.ToInt32(row["MaSanPham"]);
                danhSachXoa.Add((madon, masp));
            }
            // 4. Xóa dòng trong GridView
            foreach (int rowHandle in selectedRows.OrderByDescending(i => i))
            {
                gridView2.DeleteRow(rowHandle);
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
           
            DialogResult result = MessageBox.Show("Bạn có chắc muốn lưu chỉnh sửa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                foreach (var item in danhSachXoa)
                {
                    adt_ctdh.GetDataBy_Xoa_CTHD(item.madon, item.masp);
                }
                GridView view = gridView1;
                int mahd = Convert.ToInt32(view.GetRowCellValue(view.FocusedRowHandle, "MADON"));
                table_vw_cthd_sp = adt_vw_cthd_sp.GetDataBy_GET_DONHANG_ByID(mahd);
                for (int i = 0; i < gridView2.RowCount; i++)
                {
                    if (!gridView2.IsDataRow(i)) continue; // bỏ qua GroupRow, FilterRow...

                    DataRow row = gridView2.GetDataRow(i);
                    if (row != null)
                    {
                        int masp = Convert.ToInt32(row["MaSanPham"]);
                        int soluong = Convert.ToInt32(row["SoLuong"]);
                        decimal dongia = Convert.ToDecimal(row["DonGia"]);
                        if (Convert.ToInt32( adt_ctdh.ScalarQuery_LAY1DONGDULIEU(mahd, masp))>0)
                        {
                            adt_ctdh.UpdateQuery(soluong, dongia, mahd, masp);
                        }
                        else
                        {
                            adt_ctdh.InsertQuery(mahd, masp, soluong, dongia);
                        }
                    }
                }
                gridControl_ChiTietHD.DataSource = adt_cthd.GetDataBy(mahd);
            }
           
        }

        private void btn_ThemSP_Click(object sender, EventArgs e)
        {
            if (searchLookUpEdit_SanPhamThem.EditValue != null)
            {
                for (int i = 0; i < gridView2.RowCount; i++)
                {
                    // Chỉ duyệt các dòng "hợp lệ" (không bị filter/ẩn)
                    if (!gridView2.IsDataRow(i)) continue;

                    DataRow row = gridView2.GetDataRow(i);

                    if (row != null)
                    {
                        int masp = Convert.ToInt32(row["MaSanPham"]);
                        
                        if (masp == Convert.ToInt32(searchLookUpEdit_SanPhamThem.EditValue))
                        {
                            row["SoLuong"] =Convert.ToInt32(row["SoLuong"])+1;
                            //row["ThanhTien"] = Convert.ToInt32(row["SoLuong"]) * Convert.ToInt32(row["DonGia"]);
                            return;
                        }
                    }
                }

                // Lấy dữ liệu sản phẩm được chọn từ SearchLookUpEdit
                DataTable dt = adt_sp.Get_LaySanPhamTheoMasp(Convert.ToInt32(searchLookUpEdit_SanPhamThem.EditValue));
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm.");
                    return;
                }

                DataRow dr_sp = dt.Rows[0];

                // Lấy mã đơn hàng từ dòng được chọn ở gridView1
                int madh = Convert.ToInt32(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "MADON"));

                // Thêm dòng mới vào gridView2
                gridView2.AddNewRow();
                int newRowHandle = gridView2.FocusedRowHandle;

                // Gán giá trị cho từng ô trong dòng mới
                gridView2.SetRowCellValue(newRowHandle, "MaDonHang", madh);
                gridView2.SetRowCellValue(newRowHandle, "MaSanPham", dr_sp["MASP"]);
                gridView2.SetRowCellValue(newRowHandle, "TenSanPham", dr_sp["TENSP"]);
                gridView2.SetRowCellValue(newRowHandle, "KichCo", dr_sp["KICHCO"]);
                gridView2.SetRowCellValue(newRowHandle, "MauSac", dr_sp["MAUSAC"]);
                gridView2.SetRowCellValue(newRowHandle, "SoLuong", 1);
                gridView2.SetRowCellValue(newRowHandle, "DonGia", 250000);
                gridView2.SetRowCellValue(newRowHandle, "ThanhTien", 250000);

                // Mở ô đầu tiên để người dùng có thể sửa tiếp (tùy chọn)
                gridView2.ShowEditor();
            }
        }

        private void gridControl_ChiTietHD_Click(object sender, EventArgs e)
        {

        }
        DataRow row;
        private void searchLookUpEdit_SanPhamThem_EditValueChanged(object sender, EventArgs e)
        {
            int masp =Convert.ToInt32(searchLookUpEdit_SanPhamThem.EditValue);
            DataTable dt = adt_vw_sp_loai.GetDataBy_Get_Sp_Loai_By_Masp(masp);
            if (dt.Rows.Count > 0)
            {
                row = dt.Rows[0];
                // Biến lưu dữ liệu từ dòng
                int maSP = Convert.ToInt32(row["MaSanPham"]);
                string tenSP = row["TenSanPham"].ToString();
                string kichCo = row["KichCo"].ToString();
                string mauSac = row["MauSac"].ToString();
                int maLoai = Convert.ToInt32(row["MaLoai"]);
                string tenLoai = row["TenLoai"].ToString();
                textEdit_tensp.Text = tenSP;
                textEdit_loaisp.Text = tenLoai;
                textEdit_kichco.Text = kichCo;
                textEdit_mausac.Text = mauSac;

            }
            else
            {
                MessageBox.Show("Không tìm thấy sản phẩm.");
            }
        }

        private void btn_LamMoi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            gridControl_HoaDon.DataSource = sdt_vw_donhang_daydu.GetData();
            gridControl_ChiTietHD.DataSource = null;
            gridControl_ChiTietHD.Enabled = false;
            groupControl_ChinhSua.Enabled = false;
            groupControl_ChiTietHD.Enabled = false;
            searchLookUpEdit_KhachHang.EditValue = null;
            searchLookUpEdit_NhanVien.EditValue = null;
            dateEdit_Tu.EditValue = DateTime.Now;
            dateEdit_Den.EditValue = DateTime.Now;
            danhSachXoa.Clear();
        }

        private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa đơn hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                int[] selectedRows = gridView1.GetSelectedRows();
                if (selectedRows.Length == 0) return;
                foreach (int rowHandle in selectedRows)
                {
                    DataRow row = gridView1.GetDataRow(rowHandle);
                    int madon = Convert.ToInt32(row["MaDon"]);
                    if (Convert.ToInt32(adt_dh.ScalarQuery_laysoluongsanphamtrongdh(madon)) > 0)
                    {
                        MessageBox.Show($"Không thể xóa đơn hàng {madon} vì vẫn còn sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        adt_dh.DeleteQuery(madon);
                        foreach (int rowH in selectedRows.OrderByDescending(i => i))
                        {
                            gridView1.DeleteRow(rowH);
                        }
                    }
                }
            }
        }

        private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Form_ThemDonHang frm = new Form_ThemDonHang();
            frm.ShowDialog();
        }
        vw_report1TableAdapter adt_vw_report = new vw_report1TableAdapter();
        QuanLySanPham.vw_report1DataTable table_vw_report = new QuanLySanPham.vw_report1DataTable();
        private void btn_in_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            int rowHandle = gridView1.FocusedRowHandle;
            if (rowHandle >= 0)
            {
                DataRow row = gridView1.GetDataRow(rowHandle);
                string nguoilap = row["NV_HOTEN"].ToString();
                string ngaylap = row["NGAYTAO"].ToString();
                int madon =Convert.ToInt32( row["MADON"]);
                table_vw_report = adt_vw_report.GetDataBy(madon);            
                XtraReport_ChiTietDonHang report = new XtraReport_ChiTietDonHang();
                report.DataSource = table_vw_report;
                ReportPrintTool printTool = new ReportPrintTool(report);
                printTool.ShowPreviewDialog();
            }
            
        }
    }
}
