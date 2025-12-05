using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using bai4.QuanLySanPhamTableAdapters;
namespace bai4
{
    public partial class Form_TachTemBTP : Form
    {
        string barcodeGRCBTP = "";
        int banmay;
        public Form_TachTemBTP(DataRow dr,string barcodeGRCBTP)
        {
            InitializeComponent();
            string temBarcode = dr["barcode"].ToString();
            string lenhsx = dr["lenhsanxuat"].ToString();
            string mua = dr["Mua"].ToString();
            string mahang = dr["mahang"].ToString();
            string loai = dr["loainguyenlieu"].ToString();
            string size = dr["TenSize"].ToString();
            int banmay = Convert.ToInt32(dr["banmay"]);
            int soluongconlai = Convert.ToInt32(dr["soluongconlai"]);
            this.barcodeGRCBTP = barcodeGRCBTP;
            BarcodeBTP.Text = temBarcode;
            txt_lsx.Text = lenhsx;
            txt_loai.Text = loai;
            txt_mahang.Text = mahang;
            txt_mua.Text = mua;
            txt_size.Text = size;
            spinEdit_slconlai.Value = soluongconlai;
            this.banmay = banmay;
        }

        private void Form_TachTemBTP_Load(object sender, EventArgs e)
        {

        }
        BTP_XuatKhoChiTiet1TableAdapter adt_ctpxk = new BTP_XuatKhoChiTiet1TableAdapter();
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            int slxuat = Convert.ToInt32(spinEdit_slxuat.Value);
            int slconlai= Convert.ToInt32(spinEdit_slconlai.Value);
            string temBarcode = BarcodeBTP.Text;
            string lenhsx = txt_lsx.Text;
            string mua = txt_mua.Text;
            string mahang = txt_mahang.Text;
            string loai = txt_loai.Text;
            string size = txt_size.Text;
            string tembarcodemoi = adt_ctpxk.ScalarQuery_createNewBarcodeBTPC();
            if (slxuat > slconlai || slxuat<1)
            {
                MessageBox.Show("Số lượng xuất nhập vào không hợp lệ!!", "Thông báo");
                return;
            }else if (slxuat == slconlai)
            {
                adt_ctpxk.InsertQuery_quetXuat(this.barcodeGRCBTP, temBarcode, lenhsx, mua, mahang, loai, size, this.banmay, slxuat, 0, temBarcode, "Đặng Thị Ngọc Ánh");
            }
            else
            {
                adt_ctpxk.InsertQuery_quetXuat(this.barcodeGRCBTP, temBarcode, lenhsx, mua, mahang, loai, size, this.banmay, slxuat, 0, tembarcodemoi, "Đặng Thị Ngọc Ánh");
            }
            MessageBox.Show("Thành công", "Thông báo");
            this.Close();
        }
    }
}
