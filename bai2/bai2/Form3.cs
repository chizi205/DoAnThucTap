using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Repository;
namespace bai2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            BarManager barManager = new BarManager();
            barManager.Form = this;

            barManager.BeginUpdate();
            Bar topBar = new Bar(barManager, "My Tools");
            topBar.DockStyle = BarDockStyle.Top;
            topBar.DockRow = 0;
            BarStaticItem labelBanCat = new BarStaticItem();
            labelBanCat.Caption = "Thêm bản cắt số:";
            //barManager.Items.Add(labelBanCat);
            topBar.AddItem(labelBanCat);


            RepositoryItemSpinEdit spinEdit = new RepositoryItemSpinEdit();
            spinEdit.MinValue = 1;
            spinEdit.MaxValue = 100;
            //spinEdit.Value = 1;
            BarEditItem spinSoBanCat = new BarEditItem(barManager, spinEdit);
            spinSoBanCat.EditValue = 1; // Giá trị khởi tạo
            spinSoBanCat.Width = 50;    // Chiều rộng hiển thị
            barManager.Items.Add(spinSoBanCat);
            barManager.RepositoryItems.Add(spinEdit);
            topBar.AddItem(spinSoBanCat);

            RepositoryItemCheckEdit repositoryCheck = new RepositoryItemCheckEdit();
            BarEditItem chkTraiTang = new BarEditItem(barManager, repositoryCheck);
            chkTraiTang.Caption = "Trải tầng";
            chkTraiTang.EditValue = false;
            chkTraiTang.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph; // Hiện chữ
            chkTraiTang.Width = 20;

            // Thêm vào bar
            barManager.RepositoryItems.Add(repositoryCheck);
            topBar.AddItem(chkTraiTang);

            BarButtonItem Luu = new BarButtonItem(barManager, "Lưu");
            Luu.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\increase16x16.png");

            // Cho chữ nằm dưới icon
            Luu.PaintStyle = BarItemPaintStyle.CaptionGlyph;

            // Thêm vào thanh công cụ (đặt bar dock ở Top hoặc Bottom là tốt nhất)
            topBar.AddItem(Luu);
            barManager.EndUpdate();
        }
    }
}
