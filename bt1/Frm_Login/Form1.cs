using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frm_Login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txt_MatKhau.Properties.UseSystemPasswordChar = true;
            chk_HienThiMK.Checked = false;
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chk_HienThiMK_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_HienThiMK.Checked == false)
            {
                txt_MatKhau.Properties.UseSystemPasswordChar = true;
            }
            else
            {
                txt_MatKhau.Properties.UseSystemPasswordChar = false;
            }
        }

        private void btn_DanhNhap_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txt_TenDangNhap.Text)|| string.IsNullOrEmpty(txt_MatKhau.Text))
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không được để trống!");
                return;
            }
            if(txt_TenDangNhap.Text.Equals("trivi")&& txt_MatKhau.Text.Equals("123"))
            {
                MessageBox.Show("Đăng nhập thành công");
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại");
            }
        }
    }
}
