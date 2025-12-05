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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        QuanLySanPham.SANPHAMDataTable table = new QuanLySanPham.SANPHAMDataTable();
        SANPHAMTableAdapter adt = new SANPHAMTableAdapter();
        QuanLySanPham.LOAIDataTable tb = new QuanLySanPham.LOAIDataTable();
        LOAITableAdapter adt_Loai = new LOAITableAdapter();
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

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.SANPHAM' table. You can move, or remove it, as needed.
            this.sANPHAMTableAdapter.Fill(this.quanLySanPham.SANPHAM);
            // TODO: This line of code loads data into the 'quanLySanPham.SANPHAM' table. You can move, or remove it, as needed.
            this.sANPHAMTableAdapter.Fill(this.quanLySanPham.SANPHAM);
            cbb_KichCo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

            barManager1.ForceInitialize(); // Bắt buộc để khởi tạo nếu dùng trong Form_Load
            bar2.BarAppearance.Normal.BackColor = Color.LightGray;
            bar2.BarAppearance.Normal.Options.UseBackColor = true;
            bar1.Visible = false;
            SetPlaceholder(txt_TenSP, "--Nhập tên sản phẩm--");
            SetPlaceholder(txt_MauSac, "--Nhập màu sắc--");
            gridView1.OptionsFind.AlwaysVisible = true;
            gridView1.OptionsFind.FindFilterColumns = "MASP";
            gridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            loadData(); 
            loadCbb_KichCo();
            loadLookUp_LoaiSP();
        }
        public void loadData()
        {
            adt.Fill(table);
            gridControl1.DataSource = table;
        }
        public void loadCbb_KichCo()
        {
            DataTable dt= adt.GetDataBy3();
            cbb_KichCo.Properties.Items.Clear();
            foreach(DataRow row in dt.Rows)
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

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            DataView view = new DataView(table);
            string maLoai = "";
            string tenSP = "";
            string mausac = "";
            string kichco = "";
            string dk = "";
            if (searchLookUpEdit_LoaiSP.EditValue != null)
            {
                var row = searchLookUpEdit_LoaiSP.Properties.View.GetFocusedRow() as DataRowView;
                 maLoai =row["MALOAI"].ToString();
                dk += string.Format("MALOAI = {0}", maLoai);
            }
            if(!txt_TenSP.Text.Equals("--Nhập tên sản phẩm--"))
            {
                tenSP = txt_TenSP.Text;
                if (string.IsNullOrEmpty(dk))
                {
                    dk+= string.Format("TENSP like '%{0}%' ", tenSP);
                }
                else
                {
                    dk += string.Format(" and TENSP like '%{0}%'", tenSP);
                }
            }
            if(!cbb_KichCo.Text.Equals("-- Chọn kích cỡ --"))
            {
                kichco = cbb_KichCo.Text;
                if (string.IsNullOrEmpty(dk))
                {
                    dk += string.Format("KICHCO = '{0}'",kichco);
                }
                else
                {
                    dk += string.Format(" and KICHCO = '{0}'", kichco);
                }
            }
            if (!txt_MauSac.Text.Equals("--Nhập màu sắc--"))
            {
                mausac = txt_MauSac.Text;
                if (string.IsNullOrEmpty(dk))
                {
                    dk += string.Format("MAUSAC like '%{0}%'", mausac);
                }
                else
                {
                    dk += string.Format(" and MAUSAC like '%{0}%'", mausac);
                }
            }
            //MessageBox.Show(dk);
            view.RowFilter = dk;
            gridControl1.DataSource = view;
        }

        private void btn_ReSet_Click(object sender, EventArgs e)
        {
            SetPlaceholder(txt_TenSP, "--Nhập tên sản phẩm--");
            SetPlaceholder(txt_MauSac, "--Nhập màu sắc--");
            cbb_KichCo.SelectedIndex = -1; // Không chọn mục nào
            cbb_KichCo.Text = "-- Chọn kích cỡ --"; // Đặt lại chữ hiển thị nếu muốn
            searchLookUpEdit_LoaiSP.EditValue = null;
            loadData();
        }

        private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridView1.FocusedRowHandle >= 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa dòng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    int masp = Convert.ToInt32(gridView1.GetFocusedRowCellValue("MASP"));
                    adt.DeleteQuery(masp);
                    adt.Fill(table);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }

        private void btn_LamMoi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            loadData();
        }

        private void gridControl1_DoubleClick(object sender, EventArgs e)
        {
            GridView view = gridView1;
            if (view.FocusedRowHandle >= 0)
            {
                DataRow row = view.GetDataRow(view.FocusedRowHandle);
                Form_Sua frm = new Form_Sua(row);
                frm.FormClosed += Frm_FormClosed;
                frm.ShowDialog();
            }

        }

        private void Frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            loadData();
        }

        private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Form_Them frm = new Form_Them();
            frm.FormClosed += Frm_FormClosed1;
            frm.ShowDialog();
        }

        private void Frm_FormClosed1(object sender, FormClosedEventArgs e)
        {
            loadData();
        }
    }
}
