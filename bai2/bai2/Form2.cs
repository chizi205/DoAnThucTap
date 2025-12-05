using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.BandedGrid;
namespace bai2
{
    public partial class Form2 : Form
    {
        
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Tạo GridControl và BandedGridView
            GridControl gridControl = new GridControl();
            BandedGridView bandedView = new BandedGridView();

            gridControl.MainView = bandedView;
            gridControl.Dock = DockStyle.Fill;
            this.Controls.Add(gridControl);

            // Gắn dữ liệu mẫu
            gridControl.DataSource = GetSampleData();

            // === Tạo Band 1 ===
            GridBand band1 = bandedView.Bands.AddBand("Thông tin cá nhân");
            band1.AppearanceHeader.BackColor = Color.LightBlue;
            band1.AppearanceHeader.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            BandedGridColumn colName = bandedView.Columns.AddField("tennv");
            colName.Caption = "Họ Tên";
            colName.Visible = true;
            band1.Columns.Add(colName);

            BandedGridColumn colBirth = bandedView.Columns.AddField("ngaysinh");
            colBirth.Caption = "Ngày Sinh";
            colBirth.Visible = true;
            band1.Columns.Add(colBirth);

            BandedGridColumn colGT = bandedView.Columns.AddField("gioitinh");
            colGT.Caption = "Giới tính";
            colGT.Visible = true;
            band1.Columns.Add(colBirth);

            // === Tạo Band 2 ===
            GridBand band2 = bandedView.Bands.AddBand("Liên hệ");
            band2.AppearanceHeader.BackColor = Color.LightGreen;
            band2.AppearanceHeader.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            BandedGridColumn colPhone = bandedView.Columns.AddField("sdt");
            colPhone.Caption = "SĐT";
            colPhone.Visible = true;
            band2.Columns.Add(colPhone);

            BandedGridColumn colEmail = bandedView.Columns.AddField("email");
            colEmail.Caption = "Email";
            colEmail.Visible = true;
            band2.Columns.Add(colEmail);

            // === Tạo Band 3 ===
            GridBand band3 = bandedView.Bands.AddBand("Thông tin công việc");
            band3.AppearanceHeader.BackColor = Color.LightSalmon;
            band3.AppearanceHeader.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            BandedGridColumn colPosition = bandedView.Columns.AddField("chucvu");
            colPosition.Caption = "Chức vụ";
            colPosition.Visible = true;
            band3.Columns.Add(colPosition);

            

            // Tùy chỉnh hiển thị
            bandedView.OptionsView.ShowBands = true;
            bandedView.OptionsView.ShowColumnHeaders = true;
            bandedView.BestFitColumns();
        }
        private DataTable GetSampleData()
        {
            ConnectionDB db = new ConnectionDB();
            DataTable table = db.executeQuery("select * from nhanvien");
            return table;
        }
    }
}
