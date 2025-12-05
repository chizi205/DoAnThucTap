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
    public partial class Form_Sua : Form
    {
        DataRow dr;
        public Form_Sua(DataRow dr)
        {
            InitializeComponent();
            this.dr = dr;
            textEdit_Masp.Text = dr["MASP"].ToString();
            textEdit_Tensp.Text = dr["TENSP"].ToString();
            textEdit_Mausac.Text = dr["MAUSAC"].ToString();
            loadCbb_KichCo();
            loadLookUp_LoaiSP();
            cbb_KichCo.Text = dr["KICHCO"].ToString();
            searchLookUpEdit_LoaiSP.EditValue = dr["maloai"];
            this.maLoai = dr["maloai"].ToString();
            searchLookUpEdit_LoaiSP.EditValueChanged += SearchLookUpEdit_LoaiSP_EditValueChanged;
        }

        private void SearchLookUpEdit_LoaiSP_EditValueChanged(object sender, EventArgs e)
        {
            var row = searchLookUpEdit_LoaiSP.Properties.View.GetFocusedRow() as DataRowView;
            this.maLoai = row["MALOAI"].ToString();
        }

        QuanLySanPham.SANPHAMDataTable table = new QuanLySanPham.SANPHAMDataTable();
        SANPHAMTableAdapter adt = new SANPHAMTableAdapter();
        QuanLySanPham.LOAIDataTable tb = new QuanLySanPham.LOAIDataTable();
        LOAITableAdapter adt_Loai = new LOAITableAdapter();
        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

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

        private void Form_Sua_Load(object sender, EventArgs e)
        {
            cbb_KichCo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            textEdit_Masp.Text = dr["MASP"].ToString();
            textEdit_Tensp.Text = dr["TENSP"].ToString();
            textEdit_Mausac.Text = dr["MAUSAC"].ToString();
            cbb_KichCo.Text = dr["KICHCO"].ToString();
            searchLookUpEdit_LoaiSP.EditValue = dr["maloai"];
        }
        string maLoai = "";
        string tenSP = "";
        string mausac = "";
        string kichco = "";
        private void btn_LuuChinhSua_Click(object sender, EventArgs e)
        {
            int kq=adt.UpdateQuery(textEdit_Tensp.Text, cbb_KichCo.Text, textEdit_Mausac.Text, Convert.ToInt32(maLoai), Convert.ToInt32(textEdit_Masp.Text));
            if (kq > 0)
            {
                MessageBox.Show("Đã lưu thay đổi thành công");
            }
            else
            {
                MessageBox.Show("Thay đổi thất bại");
            }
        }

      
    }
}
