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

namespace bai4
{
    public partial class Form_ThemDonHang : Form
    {
        public Form_ThemDonHang()
        {
            InitializeComponent();
        }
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
        private void Form_ThemDonHang_Load(object sender, EventArgs e)
        {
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
        DataRow row;
        private void searchLookUpEdit_SanPhamThem_EditValueChanged(object sender, EventArgs e)
        {
            int masp = Convert.ToInt32(searchLookUpEdit_SanPhamThem.EditValue);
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

        private void btn_ThemSP_Click(object sender, EventArgs e)
        {
            if (searchLookUpEdit_SanPhamThem.EditValue != null)
            {
                DataTable dt = adt_sp.Get_LaySanPhamTheoMasp(Convert.ToInt32(searchLookUpEdit_SanPhamThem.EditValue));
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm.");
                    return;
                }

                DataRow dr_sp = dt.Rows[0];

                // Thêm dòng mới
                gridView2.AddNewRow();
                int newRowHandle = gridView2.FocusedRowHandle; // SỬA CHỖ NÀY
                // Gán giá trị cho dòng mới
                gridView2.SetRowCellValue(newRowHandle, "MaSanPham", dr_sp["MASP"]);
                gridView2.SetRowCellValue(newRowHandle, "TenSanPham", dr_sp["TENSP"]);
                gridView2.SetRowCellValue(newRowHandle, "SoLuong", 1);
                gridView2.SetRowCellValue(newRowHandle, "DonGia", 250000);
                gridView2.SetRowCellValue(newRowHandle, "ThanhTien", 250000);

                gridView2.UpdateCurrentRow(); // Xác nhận dòng mới
            }
        }
    }
}
