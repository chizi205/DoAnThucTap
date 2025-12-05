using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using bai3.QuanLyBanHangTableAdapters;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
namespace bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        sanphamTableAdapter adapter = new sanphamTableAdapter();
        QuanLyBanHang.sanphamDataTable table = new QuanLyBanHang.sanphamDataTable();
        BarEditItem dateEditItem;
        RepositoryItemDateEdit repositoryDateEdit;
        BarStaticItem labelDenNgay;
        BarEditItem dateEditItemDen;
        private void Form1_Load(object sender, EventArgs e)
        {
            gridView1.OptionsBehavior.Editable = true;
            gridView1.OptionsView.NewItemRowPosition = NewItemRowPosition.Top; // Cho phép thêm dòng mới ở trên
            gridView1.OptionsView.ShowGroupPanel = false; // Ẩn phần kéo thả group

            BarStaticItem labelNgay = new BarStaticItem();
            labelNgay.Caption = "Ngày bắt đầu:";
 
            dateEditItem = new BarEditItem();
            repositoryDateEdit = new RepositoryItemDateEdit();
            repositoryDateEdit.AutoHeight = false;
            repositoryDateEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            repositoryDateEdit.DisplayFormat.FormatString = "dd/MM/yyyy";
            repositoryDateEdit.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            repositoryDateEdit.EditFormat.FormatString = "dd/MM/yyyy";
            dateEditItem.EditValue = DateTime.Today;
            dateEditItem.Caption = "Ngày:";
            dateEditItem.Edit = repositoryDateEdit;
            dateEditItem.Width = 120;

            labelDenNgay = new BarStaticItem();
            labelDenNgay.Caption = "Ngày kết thúc:";

            RepositoryItemDateEdit repositoryDateEditDen;
            dateEditItemDen = new BarEditItem();
            repositoryDateEditDen = new RepositoryItemDateEdit();
            repositoryDateEditDen.AutoHeight = false;
            repositoryDateEditDen.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            repositoryDateEditDen.DisplayFormat.FormatString = "dd/MM/yyyy";
            repositoryDateEditDen.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            repositoryDateEditDen.EditFormat.FormatString = "dd/MM/yyyy";
            dateEditItemDen.EditValue = DateTime.Today;
            dateEditItemDen.Caption = "Ngày:";
            dateEditItemDen.Edit = repositoryDateEditDen;
            dateEditItemDen.Width = 120;

            BarButtonItem btnLoc = new BarButtonItem();
            btnLoc.Caption = "Lọc";
            btnLoc.Id = 1; // đảm bảo Id không trùng
            btnLoc.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\filter1.png"); // hoặc dùng Resources nếu có
            btnLoc.PaintStyle = BarItemPaintStyle.CaptionGlyph; // Hiển thị cả icon + text
            btnLoc.ItemClick += BtnLoc_ItemClick;

            BarButtonItem btnLuu = new BarButtonItem();
            btnLuu.Caption = "Lưu";
            btnLuu.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\diskette1.png");
            btnLuu.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            btnLuu.ItemClick += BtnLuu_ItemClick;

            BarButtonItem btnReload = new BarButtonItem();
            btnReload.Caption = "Reload";
            btnReload.ImageOptions.Image = Image.FromFile("D:\\c#\\icon\\reload.png");
            //btnReload.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            btnReload.ItemClick += BtnReload_ItemClick;

            bar1.AddItem(labelNgay);
            bar1.AddItem(dateEditItem);
            bar1.AddItem(labelDenNgay);
            bar1.AddItem(dateEditItemDen);
            bar1.AddItem(btnLoc);
            bar1.AddItem(btnLuu);
            bar1.AddItem(btnReload);


            loadData();
        }

        private void BtnReload_ItemClick(object sender, ItemClickEventArgs e)
        {
            loadData();
        }

        private void BtnLuu_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn lưu lại không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                adapter.Update(this.table);
                loadData();
            }
            else
            {
                return;
            }
              
        }
        
        private void BtnLoc_ItemClick(object sender, ItemClickEventArgs e)
        { 
            DateTime? tuNgay = dateEditItem.EditValue as DateTime?;
            DateTime? denNgay = dateEditItemDen.EditValue as DateTime?;
            adapter.FillBy(table,tuNgay,denNgay);
            gc_SanPham.DataSource = table;
        }

        public void loadData()
        {
            adapter.Fill(table);
            gc_SanPham.DataSource = table;
        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            return;
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xoá dòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    gridView1.DeleteSelectedRows();
                }
                else
                {
                    return;
                }
            }
        }
    }
}
