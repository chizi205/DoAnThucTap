
namespace bai4
{
    partial class Form_import_excel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_import_excel));
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barStaticItem2 = new DevExpress.XtraBars.BarStaticItem();
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.btn_Them = new DevExpress.XtraBars.BarButtonItem();
            this.btn_in = new DevExpress.XtraBars.BarButtonItem();
            this.btn_LamMoi = new DevExpress.XtraBars.BarButtonItem();
            this.btn_Xoa = new DevExpress.XtraBars.BarButtonItem();
            this.comboBoxSheets = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemComboBox1 = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.barButtonItem5 = new DevExpress.XtraBars.BarButtonItem();
            this.btn_XacNhan = new DevExpress.XtraBars.BarButtonItem();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.barStaticItem1 = new DevExpress.XtraBars.BarStaticItem();
            this.txt_TimKiem = new DevExpress.XtraBars.BarStaticItem();
            this.btn_Chon = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem2 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem3 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem4 = new DevExpress.XtraBars.BarButtonItem();
            this.gridControl_excel = new DevExpress.XtraGrid.GridControl();
            this.lICHXUATHANGW282025BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLySanPham = new bai4.QuanLySanPham();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colWEEK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colORDER = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIMAN = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSPL = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBRAND = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMODEL = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPRODUCT_NAME = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDESTINATION = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colORDERED_QTY = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colXN_XAC_NHAN = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEHD = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEHD_NEW = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCHD = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colChuyền_May = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFACTORY_SITE = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSEASON = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSố_lệnh_cấp = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCBMH = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGhi_chú = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colColumn20 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lICH_XUAT_HANG_W28_2025TableAdapter = new bai4.QuanLySanPhamTableAdapters.LICH_XUAT_HANG_W28_2025TableAdapter();
            this.timeSpanChartRangeControlClient1 = new DevExpress.XtraEditors.TimeSpanChartRangeControlClient();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_excel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lICHXUATHANGW282025BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeSpanChartRangeControlClient1)).BeginInit();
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
            this.txt_TimKiem,
            this.btn_Chon,
            this.comboBoxSheets,
            this.barButtonItem1,
            this.barButtonItem2,
            this.barButtonItem3,
            this.barButtonItem4,
            this.barButtonItem5,
            this.btn_XacNhan});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 15;
            this.barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemComboBox1});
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
            this.bar1.Visible = false;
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
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_Xoa),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.Width, this.comboBoxSheets, "", false, true, true, 79),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonItem5),
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_XacNhan)});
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
            this.btn_in.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_in_ItemClick);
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
            // comboBoxSheets
            // 
            this.comboBoxSheets.Caption = "barEditItem1";
            this.comboBoxSheets.Edit = this.repositoryItemComboBox1;
            this.comboBoxSheets.Id = 8;
            this.comboBoxSheets.Name = "comboBoxSheets";
            this.comboBoxSheets.EditValueChanged += new System.EventHandler(this.comboBoxSheets_EditValueChanged);
            // 
            // repositoryItemComboBox1
            // 
            this.repositoryItemComboBox1.AutoHeight = false;
            this.repositoryItemComboBox1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemComboBox1.Name = "repositoryItemComboBox1";
            // 
            // barButtonItem5
            // 
            this.barButtonItem5.Caption = "Lưu";
            this.barButtonItem5.Id = 13;
            this.barButtonItem5.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem5.ImageOptions.Image")));
            this.barButtonItem5.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonItem5.ImageOptions.LargeImage")));
            this.barButtonItem5.Name = "barButtonItem5";
            this.barButtonItem5.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.barButtonItem5.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem5_ItemClick);
            // 
            // btn_XacNhan
            // 
            this.btn_XacNhan.Caption = "Xác nhận";
            this.btn_XacNhan.Id = 14;
            this.btn_XacNhan.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_XacNhan.ImageOptions.Image")));
            this.btn_XacNhan.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btn_XacNhan.ImageOptions.LargeImage")));
            this.btn_XacNhan.Name = "btn_XacNhan";
            this.btn_XacNhan.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btn_XacNhan.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_XacNhan_ItemClick);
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
            this.barDockControlTop.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.barDockControlTop.Size = new System.Drawing.Size(713, 45);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 346);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.barDockControlBottom.Size = new System.Drawing.Size(713, 20);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 45);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 301);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(713, 45);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 301);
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
            // btn_Chon
            // 
            this.btn_Chon.Caption = "Chọn file";
            this.btn_Chon.Id = 7;
            this.btn_Chon.Name = "btn_Chon";
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "barButtonItem1";
            this.barButtonItem1.Id = 9;
            this.barButtonItem1.Name = "barButtonItem1";
            // 
            // barButtonItem2
            // 
            this.barButtonItem2.Caption = "barButtonItem2";
            this.barButtonItem2.Id = 10;
            this.barButtonItem2.Name = "barButtonItem2";
            // 
            // barButtonItem3
            // 
            this.barButtonItem3.Caption = "barButtonItem3";
            this.barButtonItem3.Id = 11;
            this.barButtonItem3.Name = "barButtonItem3";
            // 
            // barButtonItem4
            // 
            this.barButtonItem4.Id = 12;
            this.barButtonItem4.Name = "barButtonItem4";
            this.barButtonItem4.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem4_ItemClick);
            // 
            // gridControl_excel
            // 
            this.gridControl_excel.DataSource = this.lICHXUATHANGW282025BindingSource;
            this.gridControl_excel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl_excel.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gridControl_excel.Location = new System.Drawing.Point(0, 45);
            this.gridControl_excel.MainView = this.gridView1;
            this.gridControl_excel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gridControl_excel.MenuManager = this.barManager1;
            this.gridControl_excel.Name = "gridControl_excel";
            this.gridControl_excel.Size = new System.Drawing.Size(713, 301);
            this.gridControl_excel.TabIndex = 4;
            this.gridControl_excel.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // lICHXUATHANGW282025BindingSource
            // 
            this.lICHXUATHANGW282025BindingSource.DataMember = "LICH_XUAT_HANG_W28_2025";
            this.lICHXUATHANGW282025BindingSource.DataSource = this.quanLySanPham;
            // 
            // quanLySanPham
            // 
            this.quanLySanPham.DataSetName = "QuanLySanPham";
            this.quanLySanPham.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colWEEK,
            this.colORDER,
            this.colIMAN,
            this.colSPL,
            this.colBRAND,
            this.colMODEL,
            this.colPRODUCT_NAME,
            this.colDESTINATION,
            this.colORDERED_QTY,
            this.colXN_XAC_NHAN,
            this.colEHD,
            this.colEHD_NEW,
            this.colCHD,
            this.gridColumn1,
            this.colChuyền_May,
            this.colFACTORY_SITE,
            this.colSEASON,
            this.colSố_lệnh_cấp,
            this.colCBMH,
            this.colGhi_chú,
            this.colColumn20});
            this.gridView1.DetailHeight = 284;
            this.gridView1.GridControl = this.gridControl_excel;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowViewCaption = true;
            this.gridView1.ViewCaption = "LỊCH XUẤT HÀNG";
            // 
            // colWEEK
            // 
            this.colWEEK.FieldName = "WEEK";
            this.colWEEK.MinWidth = 19;
            this.colWEEK.Name = "colWEEK";
            this.colWEEK.Visible = true;
            this.colWEEK.VisibleIndex = 0;
            this.colWEEK.Width = 70;
            // 
            // colORDER
            // 
            this.colORDER.FieldName = "ORDER";
            this.colORDER.MinWidth = 19;
            this.colORDER.Name = "colORDER";
            this.colORDER.Visible = true;
            this.colORDER.VisibleIndex = 1;
            this.colORDER.Width = 70;
            // 
            // colIMAN
            // 
            this.colIMAN.FieldName = "IMAN";
            this.colIMAN.MinWidth = 19;
            this.colIMAN.Name = "colIMAN";
            this.colIMAN.Visible = true;
            this.colIMAN.VisibleIndex = 2;
            this.colIMAN.Width = 70;
            // 
            // colSPL
            // 
            this.colSPL.FieldName = "SPL";
            this.colSPL.MinWidth = 19;
            this.colSPL.Name = "colSPL";
            this.colSPL.Visible = true;
            this.colSPL.VisibleIndex = 3;
            this.colSPL.Width = 70;
            // 
            // colBRAND
            // 
            this.colBRAND.FieldName = "BRAND";
            this.colBRAND.MinWidth = 19;
            this.colBRAND.Name = "colBRAND";
            this.colBRAND.Visible = true;
            this.colBRAND.VisibleIndex = 4;
            this.colBRAND.Width = 70;
            // 
            // colMODEL
            // 
            this.colMODEL.FieldName = "MODEL";
            this.colMODEL.MinWidth = 19;
            this.colMODEL.Name = "colMODEL";
            this.colMODEL.Visible = true;
            this.colMODEL.VisibleIndex = 5;
            this.colMODEL.Width = 70;
            // 
            // colPRODUCT_NAME
            // 
            this.colPRODUCT_NAME.FieldName = "PRODUCT_NAME";
            this.colPRODUCT_NAME.MinWidth = 19;
            this.colPRODUCT_NAME.Name = "colPRODUCT_NAME";
            this.colPRODUCT_NAME.Visible = true;
            this.colPRODUCT_NAME.VisibleIndex = 6;
            this.colPRODUCT_NAME.Width = 70;
            // 
            // colDESTINATION
            // 
            this.colDESTINATION.FieldName = "DESTINATION";
            this.colDESTINATION.MinWidth = 19;
            this.colDESTINATION.Name = "colDESTINATION";
            this.colDESTINATION.Visible = true;
            this.colDESTINATION.VisibleIndex = 7;
            this.colDESTINATION.Width = 70;
            // 
            // colORDERED_QTY
            // 
            this.colORDERED_QTY.FieldName = "ORDERED_QTY";
            this.colORDERED_QTY.MinWidth = 19;
            this.colORDERED_QTY.Name = "colORDERED_QTY";
            this.colORDERED_QTY.Visible = true;
            this.colORDERED_QTY.VisibleIndex = 8;
            this.colORDERED_QTY.Width = 70;
            // 
            // colXN_XAC_NHAN
            // 
            this.colXN_XAC_NHAN.FieldName = "XN_XAC_NHAN";
            this.colXN_XAC_NHAN.MinWidth = 19;
            this.colXN_XAC_NHAN.Name = "colXN_XAC_NHAN";
            this.colXN_XAC_NHAN.Visible = true;
            this.colXN_XAC_NHAN.VisibleIndex = 9;
            this.colXN_XAC_NHAN.Width = 70;
            // 
            // colEHD
            // 
            this.colEHD.FieldName = "EHD";
            this.colEHD.MinWidth = 19;
            this.colEHD.Name = "colEHD";
            this.colEHD.Visible = true;
            this.colEHD.VisibleIndex = 10;
            this.colEHD.Width = 70;
            // 
            // colEHD_NEW
            // 
            this.colEHD_NEW.FieldName = "EHD_NEW";
            this.colEHD_NEW.MinWidth = 19;
            this.colEHD_NEW.Name = "colEHD_NEW";
            this.colEHD_NEW.Visible = true;
            this.colEHD_NEW.VisibleIndex = 11;
            this.colEHD_NEW.Width = 70;
            // 
            // colCHD
            // 
            this.colCHD.FieldName = "CHD";
            this.colCHD.MinWidth = 19;
            this.colCHD.Name = "colCHD";
            this.colCHD.Visible = true;
            this.colCHD.VisibleIndex = 12;
            this.colCHD.Width = 70;
            // 
            // gridColumn1
            // 
            this.gridColumn1.FieldName = "\"EHD_CHD\"_Alert";
            this.gridColumn1.MinWidth = 19;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 13;
            this.gridColumn1.Width = 70;
            // 
            // colChuyền_May
            // 
            this.colChuyền_May.FieldName = "Chuyền_May";
            this.colChuyền_May.MinWidth = 19;
            this.colChuyền_May.Name = "colChuyền_May";
            this.colChuyền_May.Visible = true;
            this.colChuyền_May.VisibleIndex = 14;
            this.colChuyền_May.Width = 70;
            // 
            // colFACTORY_SITE
            // 
            this.colFACTORY_SITE.FieldName = "FACTORY_SITE";
            this.colFACTORY_SITE.MinWidth = 19;
            this.colFACTORY_SITE.Name = "colFACTORY_SITE";
            this.colFACTORY_SITE.Visible = true;
            this.colFACTORY_SITE.VisibleIndex = 15;
            this.colFACTORY_SITE.Width = 70;
            // 
            // colSEASON
            // 
            this.colSEASON.FieldName = "SEASON";
            this.colSEASON.MinWidth = 19;
            this.colSEASON.Name = "colSEASON";
            this.colSEASON.Visible = true;
            this.colSEASON.VisibleIndex = 16;
            this.colSEASON.Width = 70;
            // 
            // colSố_lệnh_cấp
            // 
            this.colSố_lệnh_cấp.FieldName = "Số_lệnh_cấp";
            this.colSố_lệnh_cấp.MinWidth = 19;
            this.colSố_lệnh_cấp.Name = "colSố_lệnh_cấp";
            this.colSố_lệnh_cấp.Visible = true;
            this.colSố_lệnh_cấp.VisibleIndex = 17;
            this.colSố_lệnh_cấp.Width = 70;
            // 
            // colCBMH
            // 
            this.colCBMH.FieldName = "CBMH";
            this.colCBMH.MinWidth = 19;
            this.colCBMH.Name = "colCBMH";
            this.colCBMH.Visible = true;
            this.colCBMH.VisibleIndex = 18;
            this.colCBMH.Width = 70;
            // 
            // colGhi_chú
            // 
            this.colGhi_chú.FieldName = "Ghi_chú";
            this.colGhi_chú.MinWidth = 19;
            this.colGhi_chú.Name = "colGhi_chú";
            this.colGhi_chú.Visible = true;
            this.colGhi_chú.VisibleIndex = 19;
            this.colGhi_chú.Width = 70;
            // 
            // colColumn20
            // 
            this.colColumn20.FieldName = "Column20";
            this.colColumn20.MinWidth = 19;
            this.colColumn20.Name = "colColumn20";
            this.colColumn20.Visible = true;
            this.colColumn20.VisibleIndex = 20;
            this.colColumn20.Width = 70;
            // 
            // lICH_XUAT_HANG_W28_2025TableAdapter
            // 
            this.lICH_XUAT_HANG_W28_2025TableAdapter.ClearBeforeFill = true;
            // 
            // Form_import_excel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(713, 366);
            this.Controls.Add(this.gridControl_excel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form_import_excel";
            this.Text = "Form_import_excel";
            this.Load += new System.EventHandler(this.Form_import_excel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_excel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lICHXUATHANGW282025BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeSpanChartRangeControlClient1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarStaticItem barStaticItem2;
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
        private DevExpress.XtraBars.BarStaticItem barStaticItem1;
        private DevExpress.XtraBars.BarStaticItem txt_TimKiem;
        private DevExpress.XtraGrid.GridControl gridControl_excel;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraBars.BarButtonItem btn_Chon;
        private DevExpress.XtraBars.BarEditItem comboBoxSheets;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboBox1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraBars.BarButtonItem barButtonItem3;
        private DevExpress.XtraBars.BarButtonItem barButtonItem4;
        private DevExpress.XtraBars.BarButtonItem barButtonItem5;
        private DevExpress.XtraBars.BarButtonItem btn_XacNhan;
        private QuanLySanPham quanLySanPham;
        private System.Windows.Forms.BindingSource lICHXUATHANGW282025BindingSource;
        private QuanLySanPhamTableAdapters.LICH_XUAT_HANG_W28_2025TableAdapter lICH_XUAT_HANG_W28_2025TableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colWEEK;
        private DevExpress.XtraGrid.Columns.GridColumn colORDER;
        private DevExpress.XtraGrid.Columns.GridColumn colIMAN;
        private DevExpress.XtraGrid.Columns.GridColumn colSPL;
        private DevExpress.XtraGrid.Columns.GridColumn colBRAND;
        private DevExpress.XtraGrid.Columns.GridColumn colMODEL;
        private DevExpress.XtraGrid.Columns.GridColumn colPRODUCT_NAME;
        private DevExpress.XtraGrid.Columns.GridColumn colDESTINATION;
        private DevExpress.XtraGrid.Columns.GridColumn colORDERED_QTY;
        private DevExpress.XtraGrid.Columns.GridColumn colXN_XAC_NHAN;
        private DevExpress.XtraGrid.Columns.GridColumn colEHD;
        private DevExpress.XtraGrid.Columns.GridColumn colEHD_NEW;
        private DevExpress.XtraGrid.Columns.GridColumn colCHD;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn colChuyền_May;
        private DevExpress.XtraGrid.Columns.GridColumn colFACTORY_SITE;
        private DevExpress.XtraGrid.Columns.GridColumn colSEASON;
        private DevExpress.XtraGrid.Columns.GridColumn colSố_lệnh_cấp;
        private DevExpress.XtraGrid.Columns.GridColumn colCBMH;
        private DevExpress.XtraGrid.Columns.GridColumn colGhi_chú;
        private DevExpress.XtraGrid.Columns.GridColumn colColumn20;
        private DevExpress.XtraEditors.TimeSpanChartRangeControlClient timeSpanChartRangeControlClient1;
    }
}