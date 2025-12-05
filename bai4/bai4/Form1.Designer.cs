
namespace bai4
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barStaticItem2 = new DevExpress.XtraBars.BarStaticItem();
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.btn_Them = new DevExpress.XtraBars.BarButtonItem();
            this.btn_in = new DevExpress.XtraBars.BarButtonItem();
            this.btn_LamMoi = new DevExpress.XtraBars.BarButtonItem();
            this.btn_Xoa = new DevExpress.XtraBars.BarButtonItem();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.barStaticItem1 = new DevExpress.XtraBars.BarStaticItem();
            this.txt_TimKiem = new DevExpress.XtraBars.BarStaticItem();
            this.gpb_TimKiem = new DevExpress.XtraEditors.GroupControl();
            this.searchLookUpEdit_LoaiSP = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btn_ReSet = new DevExpress.XtraEditors.SimpleButton();
            this.btn_TimKiem = new DevExpress.XtraEditors.SimpleButton();
            this.txt_MauSac = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.cbb_KichCo = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txt_TenSP = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.quanLySanPhamBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLySanPham = new bai4.QuanLySanPham();
            this.sANPHAMBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sANPHAMTableAdapter = new bai4.QuanLySanPhamTableAdapters.SANPHAMTableAdapter();
            this.sANPHAMBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.sANPHAMBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.sANPHAMBindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMASP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTENSP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKICHCO = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMAUSAC = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colmaloai = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpb_TimKiem)).BeginInit();
            this.gpb_TimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit_LoaiSP.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_MauSac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbb_KichCo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TenSP.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPhamBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1,
            this.bar2,
            this.bar3});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.btn_Them,
            this.btn_in,
            this.btn_LamMoi,
            this.btn_Xoa,
            this.barStaticItem1,
            this.barStaticItem2,
            this.txt_TimKiem});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 7;
            this.barManager1.StatusBar = this.bar3;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 1;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barStaticItem2)});
            this.bar1.OptionsBar.MultiLine = true;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // barStaticItem2
            // 
            this.barStaticItem2.Id = 5;
            this.barStaticItem2.Name = "barStaticItem2";
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_Them),
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_in),
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_LamMoi),
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_Xoa)});
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            this.bar2.Text = "Main menu";
            // 
            // btn_Them
            // 
            this.btn_Them.Caption = "Thêm";
            this.btn_Them.Id = 0;
            this.btn_Them.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Them.ImageOptions.Image")));
            this.btn_Them.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btn_Them.ImageOptions.LargeImage")));
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btn_Them.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Them_ItemClick);
            // 
            // btn_in
            // 
            this.btn_in.Caption = "In";
            this.btn_in.Id = 1;
            this.btn_in.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_in.ImageOptions.Image")));
            this.btn_in.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btn_in.ImageOptions.LargeImage")));
            this.btn_in.Name = "btn_in";
            this.btn_in.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // btn_LamMoi
            // 
            this.btn_LamMoi.Caption = "Làm mới";
            this.btn_LamMoi.Id = 2;
            this.btn_LamMoi.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_LamMoi.ImageOptions.Image")));
            this.btn_LamMoi.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btn_LamMoi.ImageOptions.LargeImage")));
            this.btn_LamMoi.Name = "btn_LamMoi";
            this.btn_LamMoi.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btn_LamMoi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_LamMoi_ItemClick);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.Caption = "Xóa";
            this.btn_Xoa.Id = 3;
            this.btn_Xoa.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Xoa.ImageOptions.Image")));
            this.btn_Xoa.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btn_Xoa.ImageOptions.LargeImage")));
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btn_Xoa.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Xoa_ItemClick);
            // 
            // bar3
            // 
            this.bar3.BarName = "Status bar";
            this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar3.DockCol = 0;
            this.bar3.DockRow = 0;
            this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar3.OptionsBar.AllowQuickCustomization = false;
            this.bar3.OptionsBar.DrawDragBorder = false;
            this.bar3.OptionsBar.UseWholeRow = true;
            this.bar3.Text = "Status bar";
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(800, 56);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 500);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(800, 20);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 56);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 444);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(800, 56);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 444);
            // 
            // barStaticItem1
            // 
            this.barStaticItem1.Caption = "barStaticItem1";
            this.barStaticItem1.Id = 4;
            this.barStaticItem1.Name = "barStaticItem1";
            // 
            // txt_TimKiem
            // 
            this.txt_TimKiem.Caption = "Tìm kiếm";
            this.txt_TimKiem.Id = 6;
            this.txt_TimKiem.Name = "txt_TimKiem";
            // 
            // gpb_TimKiem
            // 
            this.gpb_TimKiem.Appearance.BackColor = System.Drawing.Color.Silver;
            this.gpb_TimKiem.Appearance.Options.UseBackColor = true;
            this.gpb_TimKiem.Controls.Add(this.searchLookUpEdit_LoaiSP);
            this.gpb_TimKiem.Controls.Add(this.btn_ReSet);
            this.gpb_TimKiem.Controls.Add(this.btn_TimKiem);
            this.gpb_TimKiem.Controls.Add(this.txt_MauSac);
            this.gpb_TimKiem.Controls.Add(this.labelControl4);
            this.gpb_TimKiem.Controls.Add(this.cbb_KichCo);
            this.gpb_TimKiem.Controls.Add(this.labelControl3);
            this.gpb_TimKiem.Controls.Add(this.labelControl2);
            this.gpb_TimKiem.Controls.Add(this.txt_TenSP);
            this.gpb_TimKiem.Controls.Add(this.labelControl1);
            this.gpb_TimKiem.Dock = System.Windows.Forms.DockStyle.Left;
            this.gpb_TimKiem.Location = new System.Drawing.Point(0, 56);
            this.gpb_TimKiem.Name = "gpb_TimKiem";
            this.gpb_TimKiem.Size = new System.Drawing.Size(256, 444);
            this.gpb_TimKiem.TabIndex = 4;
            this.gpb_TimKiem.Text = "Tìm kiếm";
            // 
            // searchLookUpEdit_LoaiSP
            // 
            this.searchLookUpEdit_LoaiSP.Location = new System.Drawing.Point(13, 142);
            this.searchLookUpEdit_LoaiSP.MenuManager = this.barManager1;
            this.searchLookUpEdit_LoaiSP.Name = "searchLookUpEdit_LoaiSP";
            this.searchLookUpEdit_LoaiSP.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchLookUpEdit_LoaiSP.Properties.PopupView = this.searchLookUpEdit1View;
            this.searchLookUpEdit_LoaiSP.Size = new System.Drawing.Size(228, 22);
            this.searchLookUpEdit_LoaiSP.TabIndex = 10;
            // 
            // searchLookUpEdit1View
            // 
            this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // btn_ReSet
            // 
            this.btn_ReSet.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_ReSet.ImageOptions.Image")));
            this.btn_ReSet.Location = new System.Drawing.Point(13, 364);
            this.btn_ReSet.Name = "btn_ReSet";
            this.btn_ReSet.Size = new System.Drawing.Size(94, 34);
            this.btn_ReSet.TabIndex = 9;
            this.btn_ReSet.Text = "Reset";
            this.btn_ReSet.Click += new System.EventHandler(this.btn_ReSet_Click);
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_TimKiem.ImageOptions.Image")));
            this.btn_TimKiem.Location = new System.Drawing.Point(147, 364);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(94, 34);
            this.btn_TimKiem.TabIndex = 8;
            this.btn_TimKiem.Text = "Tìm";
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            // 
            // txt_MauSac
            // 
            this.txt_MauSac.Location = new System.Drawing.Point(13, 294);
            this.txt_MauSac.MenuManager = this.barManager1;
            this.txt_MauSac.Name = "txt_MauSac";
            this.txt_MauSac.Size = new System.Drawing.Size(228, 22);
            this.txt_MauSac.TabIndex = 7;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(11, 261);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(49, 17);
            this.labelControl4.TabIndex = 6;
            this.labelControl4.Text = "Màu sắc";
            // 
            // cbb_KichCo
            // 
            this.cbb_KichCo.EditValue = "-- Chọn kích cỡ --";
            this.cbb_KichCo.Location = new System.Drawing.Point(11, 220);
            this.cbb_KichCo.MenuManager = this.barManager1;
            this.cbb_KichCo.Name = "cbb_KichCo";
            this.cbb_KichCo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbb_KichCo.Properties.NullText = "-- Chọn kích cỡ --";
            this.cbb_KichCo.Size = new System.Drawing.Size(230, 22);
            this.cbb_KichCo.TabIndex = 5;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(13, 183);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(44, 17);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Kích cỡ";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(11, 109);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(88, 17);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Loại sản phẩm";
            // 
            // txt_TenSP
            // 
            this.txt_TenSP.Location = new System.Drawing.Point(13, 65);
            this.txt_TenSP.MenuManager = this.barManager1;
            this.txt_TenSP.Name = "txt_TenSP";
            this.txt_TenSP.Size = new System.Drawing.Size(228, 22);
            this.txt_TenSP.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 41);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(87, 17);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Tên sản phẩm";
            // 
            // quanLySanPhamBindingSource
            // 
            this.quanLySanPhamBindingSource.DataSource = this.quanLySanPham;
            this.quanLySanPhamBindingSource.Position = 0;
            // 
            // quanLySanPham
            // 
            this.quanLySanPham.DataSetName = "QuanLySanPham";
            this.quanLySanPham.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sANPHAMBindingSource
            // 
            this.sANPHAMBindingSource.DataMember = "SANPHAM";
            this.sANPHAMBindingSource.DataSource = this.quanLySanPham;
            // 
            // sANPHAMTableAdapter
            // 
            this.sANPHAMTableAdapter.ClearBeforeFill = true;
            // 
            // sANPHAMBindingSource1
            // 
            this.sANPHAMBindingSource1.DataMember = "SANPHAM";
            this.sANPHAMBindingSource1.DataSource = this.quanLySanPhamBindingSource;
            // 
            // sANPHAMBindingSource2
            // 
            this.sANPHAMBindingSource2.DataMember = "SANPHAM";
            this.sANPHAMBindingSource2.DataSource = this.quanLySanPhamBindingSource;
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.sANPHAMBindingSource3;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(256, 56);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.barManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(544, 444);
            this.gridControl1.TabIndex = 14;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.DoubleClick += new System.EventHandler(this.gridControl1_DoubleClick);
            // 
            // sANPHAMBindingSource3
            // 
            this.sANPHAMBindingSource3.DataMember = "SANPHAM";
            this.sANPHAMBindingSource3.DataSource = this.quanLySanPhamBindingSource;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMASP,
            this.colTENSP,
            this.colKICHCO,
            this.colMAUSAC,
            this.colmaloai});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // colMASP
            // 
            this.colMASP.Caption = "Mã sản phẩm";
            this.colMASP.FieldName = "MASP";
            this.colMASP.MinWidth = 25;
            this.colMASP.Name = "colMASP";
            this.colMASP.Visible = true;
            this.colMASP.VisibleIndex = 0;
            this.colMASP.Width = 94;
            // 
            // colTENSP
            // 
            this.colTENSP.Caption = "Tên sản phẩm";
            this.colTENSP.FieldName = "TENSP";
            this.colTENSP.MinWidth = 25;
            this.colTENSP.Name = "colTENSP";
            this.colTENSP.Visible = true;
            this.colTENSP.VisibleIndex = 1;
            this.colTENSP.Width = 94;
            // 
            // colKICHCO
            // 
            this.colKICHCO.Caption = "Kích Cỡ";
            this.colKICHCO.FieldName = "KICHCO";
            this.colKICHCO.MinWidth = 25;
            this.colKICHCO.Name = "colKICHCO";
            this.colKICHCO.Visible = true;
            this.colKICHCO.VisibleIndex = 2;
            this.colKICHCO.Width = 94;
            // 
            // colMAUSAC
            // 
            this.colMAUSAC.Caption = "Màu sắc";
            this.colMAUSAC.FieldName = "MAUSAC";
            this.colMAUSAC.MinWidth = 25;
            this.colMAUSAC.Name = "colMAUSAC";
            this.colMAUSAC.Visible = true;
            this.colMAUSAC.VisibleIndex = 3;
            this.colMAUSAC.Width = 94;
            // 
            // colmaloai
            // 
            this.colmaloai.FieldName = "maloai";
            this.colmaloai.MinWidth = 25;
            this.colmaloai.Name = "colmaloai";
            this.colmaloai.Width = 94;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.gpb_TimKiem);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "Form1";
            this.Text = "QUẢN LÝ SẢN PHẨM";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpb_TimKiem)).EndInit();
            this.gpb_TimKiem.ResumeLayout(false);
            this.gpb_TimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit_LoaiSP.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_MauSac.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbb_KichCo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TenSP.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPhamBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sANPHAMBindingSource3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.BarButtonItem btn_Them;
        private DevExpress.XtraBars.BarButtonItem btn_in;
        private DevExpress.XtraBars.BarButtonItem btn_LamMoi;
        private DevExpress.XtraBars.BarButtonItem btn_Xoa;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarStaticItem barStaticItem2;
        private DevExpress.XtraBars.BarStaticItem txt_TimKiem;
        private DevExpress.XtraBars.BarStaticItem barStaticItem1;
        private DevExpress.XtraEditors.GroupControl gpb_TimKiem;
        private DevExpress.XtraEditors.TextEdit txt_TenSP;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.ComboBoxEdit cbb_KichCo;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txt_MauSac;
        private DevExpress.XtraEditors.SimpleButton btn_ReSet;
        private DevExpress.XtraEditors.SimpleButton btn_TimKiem;
        private QuanLySanPham quanLySanPham;
        private System.Windows.Forms.BindingSource sANPHAMBindingSource;
        private QuanLySanPhamTableAdapters.SANPHAMTableAdapter sANPHAMTableAdapter;
        private System.Windows.Forms.BindingSource quanLySanPhamBindingSource;
        private System.Windows.Forms.BindingSource sANPHAMBindingSource1;
        private System.Windows.Forms.BindingSource sANPHAMBindingSource2;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.BindingSource sANPHAMBindingSource3;
        private DevExpress.XtraGrid.Columns.GridColumn colMASP;
        private DevExpress.XtraGrid.Columns.GridColumn colTENSP;
        private DevExpress.XtraGrid.Columns.GridColumn colKICHCO;
        private DevExpress.XtraGrid.Columns.GridColumn colMAUSAC;
        private DevExpress.XtraGrid.Columns.GridColumn colmaloai;
        private DevExpress.XtraEditors.SearchLookUpEdit searchLookUpEdit_LoaiSP;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
    }
}

