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

namespace bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BarManager barManager = new BarManager();
            barManager.Form = this;
           
            barManager.BeginUpdate();

            Bar barTools = new Bar(barManager, "My Tools");
            barTools.DockStyle = BarDockStyle.Top;
            barTools.DockRow = 0;
            BarButtonItem nutTang=new BarButtonItem(barManager, "Tăng");
            nutTang.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\increase16x16.png"); 
            BarButtonItem nutGiam = new BarButtonItem(barManager, "Giảm");
            nutGiam.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\subtracting-button.png");
            BarButtonItem nutCanLe = new BarButtonItem(barManager, "Căn lề");
            nutCanLe.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\left-margin.png");
            BarButtonItem nutHinhAnh = new BarButtonItem(barManager, "Hình ảnh");
            nutHinhAnh.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\photo.png");
            BarButtonItem nutAnHien = new BarButtonItem(barManager, "Ẩn/Hiện");
            nutAnHien.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\hide.png");
            barTools.AddItems(new BarItem[] {nutTang,nutGiam,nutCanLe, nutHinhAnh,nutAnHien});
            nutAnHien.ItemClick += NutAnHien_ItemClick;
            barManager.EndUpdate();
        }

        private void NutAnHien_ItemClick(object sender, ItemClickEventArgs e)
        {
            
        }
    }
}
