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
using System.Net;
namespace bai4
{
    public partial class Form_GuiMail : Form
    {
        MailMessage mail;
        string selectedSheet;
        DataTable sheet;
        public Form_GuiMail(string selectedSheet, DataTable sheet)
        {
            InitializeComponent();
            this.sheet = sheet;
            this.selectedSheet = selectedSheet;
            txt_FileGui.Text = selectedSheet;
            txt_NoiDung.Text= "Đây là file Excel chứa sheet: " + selectedSheet; 
        }

        private void Form_GuiMail_Load(object sender, EventArgs e)
        {

        }
        bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        private void btn_Gui_Click(object sender, EventArgs e)
        {
            if (!IsValidEmail(txt_NguoiNhan.Text))
            {
                MessageBox.Show("❌ Địa chỉ email không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {   
                mail = new MailMessage();
                mail.From = new MailAddress("0306231265@caothang.edu.vn");
                mail.To.Add(txt_NguoiNhan.Text);
                mail.Subject = txt_TieuDe.Text;
                mail.Body = txt_NoiDung.Text;
                // Tạo file Excel tạm
                string tempPath = Path.Combine(Path.GetTempPath(), $"{selectedSheet}_temp.xlsx");
                using (var workbook = new XLWorkbook())
                {
                    workbook.Worksheets.Add(sheet, selectedSheet);
                    workbook.SaveAs(tempPath);
                }

                // Gắn file Excel vào mail
                mail.Attachments.Add(new Attachment(tempPath));
                //hrei krey vduy dqmy
                // SMTP cấu hình — dùng Gmail làm ví dụ
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("0306231265@caothang.edu.vn", "hrei krey vduy dqmy");
                smtp.EnableSsl = true;
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                // Gửi
                smtp.Send(mail);
                MessageBox.Show("✅ Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi gửi mail: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
