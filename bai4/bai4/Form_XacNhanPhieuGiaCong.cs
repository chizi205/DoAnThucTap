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
    public partial class Form_XacNhanPhieuGiaCong : Form
    {
        string barcodeGRCBTP;
        ThongTinHoachToanTableAdapter adt_ttht = new ThongTinHoachToanTableAdapter();
        
        public Form_XacNhanPhieuGiaCong(string barcode)
        {
            InitializeComponent();
            this.barcodeGRCBTP = barcode;
        }
        void loadata()
        {
            gridControl_data.DataSource= adt_btp_ct.GetData(barcodeGRCBTP);
        }
        private void Form_XacNhanPhieuGiaCong_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.BTP_XuatKhoChiTiet' table. You can move, or remove it, as needed.
            this.bTP_XuatKhoChiTietTableAdapter.Fill(this.quanLySanPham.BTP_XuatKhoChiTiet);
            loadata();
        }
        BTP_XuatKhoChiTiet1TableAdapter adt_btp_ct = new BTP_XuatKhoChiTiet1TableAdapter();
        private void textEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string barcode = textEdit1.Text;
                DataTable dt;
                if(barcode.Substring(0, 3).Equals("BTP"))
                {
                    dt = adt_ttht.GetDataBy_getBarcodeBTP(barcode);
                }
                else if(barcode.Substring(0, 3).Equals("BTH"))
                {
                    dt = adt_ttht.GetDataBy_getThongTinBarcodeBTHGoc(barcode);
                }
                else
                {
                    MessageBox.Show("BarcodeBTP:" + barcode + " không tồn tại!", "Thông báo");
                    textEdit1.Text = "";
                    return;
                }
                
                if (dt.Rows.Count == 0|| dt.Rows.Count>1)
                {
                    MessageBox.Show("BarcodeBTP:" + barcode + " không tồn tại!", "Thông báo");
                    textEdit1.Text = "";
                    return;
                }
                DataRow dr = dt.Rows[0];
                string temBarcode = dr["barcode"].ToString();
                string lenhsx = dr["lenhsanxuat"].ToString();
                string mua = dr["Mua"].ToString();
                string mahang = dr["mahang"].ToString();
                string loai = dr["loainguyenlieu"].ToString();
                string size = dr["TenSize"].ToString();
                int banmay = Convert.ToInt32(dr["banmay"]);
                int soluongconlai= Convert.ToInt32(dr["soluongconlai"]);
                if (soluongconlai!=0)
                {
                    if (chk_QuetHet.Checked)
                    {

                        adt_btp_ct.InsertQuery_quetXuat(this.barcodeGRCBTP, temBarcode, lenhsx, mua, mahang, loai, size, banmay, soluongconlai, 0, temBarcode, "Đặng Thị Ngọc Ánh");
                        loadata();
                    }
                    else
                    {
                        Form_TachTemBTP form = new Form_TachTemBTP(dr, this.barcodeGRCBTP);
                        form.FormClosed += Form_FormClosed;
                        form.ShowDialog();
                    }
                    textEdit1.Text = "";
                    e.Handled = true;
                }
                else
                {
                    MessageBox.Show("Số lượng đã hết không thể xuất!!", "Thông báo");
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                textEdit1.Text = "";
            }
        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            loadata();
        }

        private void btn_XoaDong_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show(
    "Bạn có chắc chắn muốn các xóa dòng này không?",
    "Xác nhận xóa",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (result == DialogResult.Yes)
            {
                int[] selectedRows = gridView1.GetSelectedRows();
                foreach (int handle in selectedRows)
                {
                    DataRow row = gridView1.GetDataRow(handle);
                    if (row != null)
                    {
                        string barcode=row["TemBarCodeMoi"].ToString();
                        adt_btp_ct.DeleteQuery(barcode);
                        loadata();
                    }
                }
            }
            else
            {
                return;
            }
            
        }
    }
}
