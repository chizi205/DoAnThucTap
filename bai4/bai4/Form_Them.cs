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

namespace bai4
{
    public partial class Form_Them : Form
    {
        QuanLySanPham.SANPHAMDataTable table = new QuanLySanPham.SANPHAMDataTable();
        SANPHAMTableAdapter adt = new SANPHAMTableAdapter();
        QuanLySanPham.LOAIDataTable tb = new QuanLySanPham.LOAIDataTable();
        LOAITableAdapter adt_Loai = new LOAITableAdapter();
        public Form_Them()
        {
            InitializeComponent();
        }
        private void SetPlaceholder(TextEdit textEdit, string placeholder)
        {
            textEdit.Text = placeholder;
            textEdit.ForeColor = Color.Gray;

            textEdit.Enter += (s, e) =>
            {
                if (textEdit.Text == placeholder)
                {
                    textEdit.Text = "";
                    textEdit.ForeColor = Color.Black;
                }
            };

            textEdit.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textEdit.Text))
                {
                    textEdit.Text = placeholder;
                    textEdit.ForeColor = Color.Gray;
                }
            };
        }
        public void loadCbb_KichCo()
        {
            DataTable dt = adt.GetDataBy3();
            cbb_KichCo.Properties.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                if (row["KICHCO"] != DBNull.Value)
                    cbb_KichCo.Properties.Items.Add(row["KICHCO"].ToString());
            }
        }
        public void loadLookUp_LoaiSP()
        {
            DataTable dt = adt_Loai.GetData();
            searchLookUpEdit_LoaiSP.Properties.DataSource = dt;
            searchLookUpEdit_LoaiSP.Properties.ValueMember = "MALOAI";
            searchLookUpEdit_LoaiSP.Properties.DisplayMember = "TENLOAI";
            searchLookUpEdit_LoaiSP.Properties.NullText = "-- Chọn loại sản phẩm --";

            // Generate columns trước khi can thiệp
            searchLookUpEdit_LoaiSP.Properties.PopulateViewColumns();

            // Bây giờ mới thao tác an toàn
            searchLookUpEdit_LoaiSP.Properties.View.Columns["MALOAI"].Visible = false;
            searchLookUpEdit_LoaiSP.Properties.View.Columns["TENLOAI"].Caption = "Tên loại sản phẩm";
        }
        private void Form_Them_Load(object sender, EventArgs e)
        {
            loadCbb_KichCo();
            loadLookUp_LoaiSP();
            SetPlaceholder(textEdit_Tensp, "--Nhập tên sản phẩm--");
            SetPlaceholder(textEdit_Mausac, "--Nhập màu sắc--");
            textEdit_Masp.Text = adt.ScalarQuery_GetNewMasp().ToString();
            cbb_KichCo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

        }

        private void btn_LuuChinhSua_Click(object sender, EventArgs e)
        {
            int maLoai;
            string tenSP = "";
            string mausac = "";
            string kichco = "";
            string error = "";
            if (searchLookUpEdit_LoaiSP.EditValue == null)
            {
                
                error += "Chưa chọn loại sản phẩm\n";
            }
            if (textEdit_Tensp.Text.Equals("--Nhập tên sản phẩm--"))
            {
                
                error += "Chưa nhập tên sản phẩm\n";
            }
            if (cbb_KichCo.Text.Equals("-- Chọn kích cỡ --"))
            {
                
                error += "Chưa chọn kích cỡ sản phẩm\n";
            }
            if (textEdit_Mausac.Text.Equals("--Nhập màu sắc--"))
            {
                
                error += "Chưa nhập màu sắc sản phẩm\n";
            }
            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show("Lỗi xảy ra: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                var row = searchLookUpEdit_LoaiSP.Properties.View.GetFocusedRow() as DataRowView;
                maLoai = Convert.ToInt32(row["MALOAI"]);
                //int masp = Convert.ToInt32(textEdit_Masp);
                tenSP = textEdit_Tensp.Text;
                kichco = cbb_KichCo.Text;
                mausac = textEdit_Mausac.Text;
                int kq= adt.InsertQuery(adt.ScalarQuery_GetNewMasp(), tenSP, kichco, mausac, maLoai);
                if (kq > 0)
                {
                    MessageBox.Show("Đã thêm thành công");
                    Reset();
                    textEdit_Masp.Text = adt.ScalarQuery_GetNewMasp().ToString();
                }
                else
                {
                    MessageBox.Show("Thêm không thanh công");
                }
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {

            Reset();
        }
        public void Reset()
        {
            searchLookUpEdit_LoaiSP.EditValue = null;
            cbb_KichCo.EditValue = null;
            SetPlaceholder(textEdit_Tensp, "--Nhập tên sản phẩm--");
            SetPlaceholder(textEdit_Mausac, "--Nhập màu sắc--");
        }
    }
}
