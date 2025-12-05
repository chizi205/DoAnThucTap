using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Net.Sockets;
namespace bai1
{
    public partial class Form1 : Form
    {
        public static void ghiLog(string action="")
        {
            using (StreamWriter writer = new StreamWriter("D:\\BaiTapThucTap\\filelog\\log.txt", append: true, encoding: Encoding.UTF8))
            {
                DateTime today=DateTime.Now;
                string localIP = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)?.ToString();
                writer.WriteLine("Thời điểm:"+today.ToString()+" IPv4:"+localIP+" thức hiện:"+action);
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            chk_NhoMK.Text = "Nhớ mật khẩu";
            chk_NhoMK.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            chk_NhoMK.Properties.Appearance.Font = new Font("Segoe UI", 10);
            chk_NhoMK.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            txt_MK.Properties.UseSystemPasswordChar = true;
        }

        private void txt_MK_Click(object sender, EventArgs e)
        {
            
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Application.Exit();
;       }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txt_MK.Text) || string.IsNullOrEmpty(txt_TenDangNhap.Text))
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không được để trống!");
                return;
            }
            if (txt_TenDangNhap.Text.Equals("trivi") && txt_MK.Text.Equals("123"))
            {
                ghiLog("đăng nhập thành công");
                MessageBox.Show("Đăng nhập thành công");
                this.Hide();
                frm_menu newfrm = new frm_menu();
                newfrm.ShowDialog();
            }
            else
            {
                ghiLog("đăng nhập thất bại");
                MessageBox.Show("Đăng nhập không thành công");
            }
        }
    }
}
