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
namespace bai1
{
    public partial class frm_menu : Form
    {
        public frm_menu()
        {
            InitializeComponent();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Form1.ghiLog("Đăng xuất");
                Application.Exit();
            }
            else
            {
                return;
            }
                
        }

        private void btn_min_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void frm_menu_Load(object sender, EventArgs e)
        {
            TileItem tileOrder = new TileItem();
            tileOrder.Text = "ORDER MANAGEMENT";
            tileOrder.ItemSize = TileItemSize.Wide; // Ô vuông lớn
            tileOrder.AppearanceItem.Normal.BackColor = Color.LimeGreen;
            tileOrder.AppearanceItem.Normal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            tileOrder.AppearanceItem.Normal.ForeColor = Color.White;
            //tileOrder.Image = Image.FromFile("order_icon.png"); // Icon đại diện
            tileOrder.ImageAlignment = TileItemContentAlignment.MiddleCenter;
            tileOrder.ImageToTextAlignment = TileControlImageToTextAlignment.Top;
            tileOrder.ItemClick += TileOrder_ItemClick;

            TileItem tileSmall = new TileItem();
            tileSmall.ItemSize = TileItemSize.Medium;
            tileSmall.Image = Image.FromFile("D:\\c#\\icon\\calendar.png");
            tileSmall.ImageScaleMode = TileItemImageScaleMode.ZoomInside;

            TileItem tileSmall1 = new TileItem();
            tileSmall1.ItemSize = TileItemSize.Medium;
            tileSmall1.Image = Image.FromFile("D:\\c#\\icon\\time-management.png");
            tileSmall1.ImageScaleMode = TileItemImageScaleMode.ZoomInside;

            TileItem tileSmall2 = new TileItem();
            tileSmall2.ItemSize = TileItemSize.Medium;
            tileSmall2.Image = Image.FromFile("D:\\c#\\icon\\cut.png");
            tileSmall2.ImageScaleMode = TileItemImageScaleMode.ZoomInside;

            TileItem tileSmall3 = new TileItem();
            tileSmall3.ItemSize = TileItemSize.Medium;
            tileSmall3.Text = "PRODUCTION MANAGEMENT";
            tileSmall3.TextAlignment = TileItemContentAlignment.MiddleCenter;
            tileSmall3.AppearanceItem.Normal.Font = new Font("Segoe UI", 7, FontStyle.Bold);

            TileGroup group1 = new TileGroup();
            
            group1.Items.Add(tileOrder); // thêm các tile vào nhóm
            group1.Items.Add(tileSmall);
            group1.Items.Add(tileSmall1);
            group1.Items.Add(tileSmall2);
            group1.Items.Add(tileSmall3);

            TileItem tileRM = new TileItem();
            tileRM.Text = "RM WAREHOUSE MANAGEMENT";
            tileRM.ItemSize = TileItemSize.Wide; // Ô vuông lớn
            tileRM.AppearanceItem.Normal.BackColor = Color.DarkRed;
            tileRM.AppearanceItem.Normal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            tileRM.AppearanceItem.Normal.ForeColor = Color.White;
            //tileOrder.Image = Image.FromFile("order_icon.png"); // Icon đại diện
            tileRM.ImageAlignment = TileItemContentAlignment.MiddleCenter;
            tileRM.ImageToTextAlignment = TileControlImageToTextAlignment.Top;
            tileRM.ItemClick += TileRM_ItemClick;

            TileItem tileRM1 = new TileItem();
            tileRM1.ItemSize = TileItemSize.Medium;
            tileRM1.Image = Image.FromFile("D:\\c#\\icon\\team.png");
            tileRM1.ImageScaleMode = TileItemImageScaleMode.ZoomInside;

            TileItem tileRM2 = new TileItem();
            tileRM2.ItemSize = TileItemSize.Medium;
            tileRM2.Image = Image.FromFile("D:\\c#\\icon\\skills.png");
            tileRM2.ImageScaleMode = TileItemImageScaleMode.ZoomInside;

            TileItem tileRM3 = new TileItem();
            tileRM3.ItemSize = TileItemSize.Wide;
            tileRM3.Image = Image.FromFile("D:\\c#\\icon\\supplier.png");
            tileRM3.ImageScaleMode = TileItemImageScaleMode.ZoomInside;
            tileRM3.ImageAlignment = TileItemContentAlignment.MiddleCenter;
            TileGroup group2 = new TileGroup();
            group2.Items.Add(tileRM); // thêm các tile vào nhóm
            group2.Items.Add(tileRM1);
            group2.Items.Add(tileRM2);
            group2.Items.Add(tileRM3);

            TileItem tile1 = new TileItem();
            tile1.ItemSize = TileItemSize.Wide;
            tile1.Image = Image.FromFile("D:\\c#\\icon\\bill.png");
            tile1.ImageScaleMode = TileItemImageScaleMode.ZoomInside;
            tile1.ImageAlignment = TileItemContentAlignment.MiddleCenter;

            TileItem tile2 = new TileItem();
            tile2.ItemSize = TileItemSize.Wide;
            tile2.Image = Image.FromFile("D:\\c#\\icon\\cogwheel.png");
            tile2.ImageScaleMode = TileItemImageScaleMode.ZoomInside;
            tile2.ImageAlignment = TileItemContentAlignment.MiddleCenter;

            TileItem tile3 = new TileItem();
            tile3.ItemSize = TileItemSize.Medium;
            tile3.Image = Image.FromFile("D:\\c#\\icon\\management.png");
            tile3.ImageScaleMode = TileItemImageScaleMode.ZoomInside;
            tile3.ImageAlignment = TileItemContentAlignment.MiddleCenter;

            TileItem tile4 = new TileItem();
            tile4.ItemSize = TileItemSize.Medium;
            tile4.Image = Image.FromFile("D:\\c#\\icon\\enterpng.png");
            tile4.ImageScaleMode = TileItemImageScaleMode.ZoomInside;
            tile4.ImageAlignment = TileItemContentAlignment.MiddleCenter;

            TileGroup group3 = new TileGroup();
            group3.Items.Add(tile1);
            group3.Items.Add(tile2);
            group3.Items.Add(tile3);
            group3.Items.Add(tile4);

            tileControl1.AllowDrag = false;
            tileControl1.AllowDragTilesBetweenGroups = false;
            tileControl1.Groups.Add(group1);
            tileControl1.Groups.Add(group2);// gán group vào tileControl
            tileControl1.Groups.Add(group3);
        }

        private void TileRM_ItemClick(object sender, TileItemEventArgs e)
        {
            return;
        }

        private void TileOrder_ItemClick(object sender, TileItemEventArgs e)
        {
            return;
        }

        private void tileItem2_ItemClick(object sender, DevExpress.XtraEditors.TileItemEventArgs e)
        {
            TileItem tile = new TileItem();
        }
    }
}
