
namespace bai4
{
    partial class Form_ChiTietPhieuHoachToan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_ChiTietPhieuHoachToan));
            this.chiTietPhieuHoachToanBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLySanPham = new bai4.QuanLySanPham();
            this.chiTietPhieuHoachToanTableAdapter = new bai4.QuanLySanPhamTableAdapters.ChiTietPhieuHoachToanTableAdapter();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.gridControl_data = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colChungLoaiGop = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIdChiTiet = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIdPhieuTongHop = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhieuHoachToanId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNgay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLoaiNguyenLieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDinhMucSoDo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCoVoc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSLDauCay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThucTe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDauKhucPhatSinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTieuHao = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCayDoConLai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTonDauKhuc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colChenhLechThuaThieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongBTP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDinhMuc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDinhMucBoSung = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThucNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThayThan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguyenLieuCay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguyenLieuKhuc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMauVai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colisTheoMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTongSoLopDaTrai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btn_in = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.chiTietPhieuHoachToanBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // chiTietPhieuHoachToanBindingSource
            // 
            this.chiTietPhieuHoachToanBindingSource.DataMember = "ChiTietPhieuHoachToan";
            this.chiTietPhieuHoachToanBindingSource.DataSource = this.quanLySanPham;
            // 
            // quanLySanPham
            // 
            this.quanLySanPham.DataSetName = "QuanLySanPham";
            this.quanLySanPham.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // chiTietPhieuHoachToanTableAdapter
            // 
            this.chiTietPhieuHoachToanTableAdapter.ClearBeforeFill = true;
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
            this.btn_in});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 1;
            this.barManager1.StatusBar = this.bar1;
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(929, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 409);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(929, 41);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 379);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(929, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 379);
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 1;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar1.OptionsBar.AllowQuickCustomization = false;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.btn_in)});
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            this.bar2.Text = "Main menu";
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
            // gridControl_data
            // 
            this.gridControl_data.DataSource = this.chiTietPhieuHoachToanBindingSource;
            this.gridControl_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl_data.Location = new System.Drawing.Point(0, 30);
            this.gridControl_data.MainView = this.gridView1;
            this.gridControl_data.Name = "gridControl_data";
            this.gridControl_data.Size = new System.Drawing.Size(929, 379);
            this.gridControl_data.TabIndex = 4;
            this.gridControl_data.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colChungLoaiGop,
            this.colIdChiTiet,
            this.colIdPhieuTongHop,
            this.colPhieuHoachToanId,
            this.colNgay,
            this.colLoaiNguyenLieu,
            this.colArt,
            this.colDinhMucSoDo,
            this.colCoVoc,
            this.colSLDauCay,
            this.colThucTe,
            this.colDauKhucPhatSinh,
            this.colTieuHao,
            this.colCayDoConLai,
            this.colTonDauKhuc,
            this.colChenhLechThuaThieu,
            this.colSoLuongBTP,
            this.colDinhMuc,
            this.colDinhMucBoSung,
            this.colThucNhan,
            this.colThayThan,
            this.colNguyenLieuCay,
            this.colNguyenLieuKhuc,
            this.colMauVai,
            this.colisTheoMau,
            this.colTongSoLopDaTrai});
            this.gridView1.GridControl = this.gridControl_data;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsFind.AlwaysVisible = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowViewCaption = true;
            this.gridView1.ViewCaption = "CHI TIẾT PHIẾU HOẠCH TOÁN";
            // 
            // colChungLoaiGop
            // 
            this.colChungLoaiGop.Caption = "Chủng loại";
            this.colChungLoaiGop.FieldName = "ChungLoaiGop";
            this.colChungLoaiGop.MinWidth = 25;
            this.colChungLoaiGop.Name = "colChungLoaiGop";
            this.colChungLoaiGop.Width = 94;
            // 
            // colIdChiTiet
            // 
            this.colIdChiTiet.FieldName = "IdChiTiet";
            this.colIdChiTiet.MinWidth = 25;
            this.colIdChiTiet.Name = "colIdChiTiet";
            this.colIdChiTiet.Width = 94;
            // 
            // colIdPhieuTongHop
            // 
            this.colIdPhieuTongHop.FieldName = "IdPhieuTongHop";
            this.colIdPhieuTongHop.MinWidth = 25;
            this.colIdPhieuTongHop.Name = "colIdPhieuTongHop";
            this.colIdPhieuTongHop.Width = 94;
            // 
            // colPhieuHoachToanId
            // 
            this.colPhieuHoachToanId.Caption = "Phiếu hoạch toán";
            this.colPhieuHoachToanId.FieldName = "PhieuHoachToanId";
            this.colPhieuHoachToanId.MinWidth = 25;
            this.colPhieuHoachToanId.Name = "colPhieuHoachToanId";
            this.colPhieuHoachToanId.Visible = true;
            this.colPhieuHoachToanId.VisibleIndex = 0;
            this.colPhieuHoachToanId.Width = 94;
            // 
            // colNgay
            // 
            this.colNgay.Caption = "Ngày";
            this.colNgay.FieldName = "Ngay";
            this.colNgay.MinWidth = 25;
            this.colNgay.Name = "colNgay";
            this.colNgay.Visible = true;
            this.colNgay.VisibleIndex = 1;
            this.colNgay.Width = 94;
            // 
            // colLoaiNguyenLieu
            // 
            this.colLoaiNguyenLieu.Caption = "Chủng loại";
            this.colLoaiNguyenLieu.FieldName = "LoaiNguyenLieu";
            this.colLoaiNguyenLieu.MinWidth = 25;
            this.colLoaiNguyenLieu.Name = "colLoaiNguyenLieu";
            this.colLoaiNguyenLieu.Visible = true;
            this.colLoaiNguyenLieu.VisibleIndex = 2;
            this.colLoaiNguyenLieu.Width = 94;
            // 
            // colArt
            // 
            this.colArt.Caption = "Art";
            this.colArt.FieldName = "Art";
            this.colArt.MinWidth = 25;
            this.colArt.Name = "colArt";
            this.colArt.Visible = true;
            this.colArt.VisibleIndex = 3;
            this.colArt.Width = 94;
            // 
            // colDinhMucSoDo
            // 
            this.colDinhMucSoDo.Caption = "ĐM sơ đồ";
            this.colDinhMucSoDo.FieldName = "DinhMucSoDo";
            this.colDinhMucSoDo.MinWidth = 25;
            this.colDinhMucSoDo.Name = "colDinhMucSoDo";
            this.colDinhMucSoDo.Visible = true;
            this.colDinhMucSoDo.VisibleIndex = 4;
            this.colDinhMucSoDo.Width = 94;
            // 
            // colCoVoc
            // 
            this.colCoVoc.Caption = "Cỡ vóc";
            this.colCoVoc.FieldName = "CoVoc";
            this.colCoVoc.MinWidth = 25;
            this.colCoVoc.Name = "colCoVoc";
            this.colCoVoc.Visible = true;
            this.colCoVoc.VisibleIndex = 5;
            this.colCoVoc.Width = 94;
            // 
            // colSLDauCay
            // 
            this.colSLDauCay.FieldName = "SLDauCay";
            this.colSLDauCay.MinWidth = 25;
            this.colSLDauCay.Name = "colSLDauCay";
            this.colSLDauCay.Visible = true;
            this.colSLDauCay.VisibleIndex = 6;
            this.colSLDauCay.Width = 94;
            // 
            // colThucTe
            // 
            this.colThucTe.Caption = "Thực tế";
            this.colThucTe.FieldName = "ThucTe";
            this.colThucTe.MinWidth = 25;
            this.colThucTe.Name = "colThucTe";
            this.colThucTe.Visible = true;
            this.colThucTe.VisibleIndex = 7;
            this.colThucTe.Width = 94;
            // 
            // colDauKhucPhatSinh
            // 
            this.colDauKhucPhatSinh.Caption = "Đầu khúc phát sinh";
            this.colDauKhucPhatSinh.FieldName = "DauKhucPhatSinh";
            this.colDauKhucPhatSinh.MinWidth = 25;
            this.colDauKhucPhatSinh.Name = "colDauKhucPhatSinh";
            this.colDauKhucPhatSinh.Visible = true;
            this.colDauKhucPhatSinh.VisibleIndex = 8;
            this.colDauKhucPhatSinh.Width = 94;
            // 
            // colTieuHao
            // 
            this.colTieuHao.Caption = "Tiêu hao";
            this.colTieuHao.FieldName = "TieuHao";
            this.colTieuHao.MinWidth = 25;
            this.colTieuHao.Name = "colTieuHao";
            this.colTieuHao.Visible = true;
            this.colTieuHao.VisibleIndex = 9;
            this.colTieuHao.Width = 94;
            // 
            // colCayDoConLai
            // 
            this.colCayDoConLai.Caption = "Cây dở còn lại";
            this.colCayDoConLai.FieldName = "CayDoConLai";
            this.colCayDoConLai.MinWidth = 25;
            this.colCayDoConLai.Name = "colCayDoConLai";
            this.colCayDoConLai.Visible = true;
            this.colCayDoConLai.VisibleIndex = 10;
            this.colCayDoConLai.Width = 94;
            // 
            // colTonDauKhuc
            // 
            this.colTonDauKhuc.FieldName = "TonDauKhuc";
            this.colTonDauKhuc.MinWidth = 25;
            this.colTonDauKhuc.Name = "colTonDauKhuc";
            this.colTonDauKhuc.Visible = true;
            this.colTonDauKhuc.VisibleIndex = 11;
            this.colTonDauKhuc.Width = 94;
            // 
            // colChenhLechThuaThieu
            // 
            this.colChenhLechThuaThieu.FieldName = "ChenhLechThuaThieu";
            this.colChenhLechThuaThieu.MinWidth = 25;
            this.colChenhLechThuaThieu.Name = "colChenhLechThuaThieu";
            this.colChenhLechThuaThieu.Visible = true;
            this.colChenhLechThuaThieu.VisibleIndex = 12;
            this.colChenhLechThuaThieu.Width = 94;
            // 
            // colSoLuongBTP
            // 
            this.colSoLuongBTP.FieldName = "SoLuongBTP";
            this.colSoLuongBTP.MinWidth = 25;
            this.colSoLuongBTP.Name = "colSoLuongBTP";
            this.colSoLuongBTP.Visible = true;
            this.colSoLuongBTP.VisibleIndex = 13;
            this.colSoLuongBTP.Width = 94;
            // 
            // colDinhMuc
            // 
            this.colDinhMuc.Caption = "Định mức";
            this.colDinhMuc.FieldName = "DinhMuc";
            this.colDinhMuc.MinWidth = 25;
            this.colDinhMuc.Name = "colDinhMuc";
            this.colDinhMuc.Visible = true;
            this.colDinhMuc.VisibleIndex = 14;
            this.colDinhMuc.Width = 94;
            // 
            // colDinhMucBoSung
            // 
            this.colDinhMucBoSung.Caption = "Định mức bổ sung";
            this.colDinhMucBoSung.FieldName = "DinhMucBoSung";
            this.colDinhMucBoSung.MinWidth = 25;
            this.colDinhMucBoSung.Name = "colDinhMucBoSung";
            this.colDinhMucBoSung.Visible = true;
            this.colDinhMucBoSung.VisibleIndex = 15;
            this.colDinhMucBoSung.Width = 94;
            // 
            // colThucNhan
            // 
            this.colThucNhan.Caption = "Thực nhận";
            this.colThucNhan.FieldName = "ThucNhan";
            this.colThucNhan.MinWidth = 25;
            this.colThucNhan.Name = "colThucNhan";
            this.colThucNhan.Visible = true;
            this.colThucNhan.VisibleIndex = 16;
            this.colThucNhan.Width = 94;
            // 
            // colThayThan
            // 
            this.colThayThan.Caption = "Thay Thân";
            this.colThayThan.FieldName = "ThayThan";
            this.colThayThan.MinWidth = 25;
            this.colThayThan.Name = "colThayThan";
            this.colThayThan.Visible = true;
            this.colThayThan.VisibleIndex = 17;
            this.colThayThan.Width = 94;
            // 
            // colNguyenLieuCay
            // 
            this.colNguyenLieuCay.FieldName = "NguyenLieuCay";
            this.colNguyenLieuCay.MinWidth = 25;
            this.colNguyenLieuCay.Name = "colNguyenLieuCay";
            this.colNguyenLieuCay.Visible = true;
            this.colNguyenLieuCay.VisibleIndex = 18;
            this.colNguyenLieuCay.Width = 94;
            // 
            // colNguyenLieuKhuc
            // 
            this.colNguyenLieuKhuc.FieldName = "NguyenLieuKhuc";
            this.colNguyenLieuKhuc.MinWidth = 25;
            this.colNguyenLieuKhuc.Name = "colNguyenLieuKhuc";
            this.colNguyenLieuKhuc.Visible = true;
            this.colNguyenLieuKhuc.VisibleIndex = 19;
            this.colNguyenLieuKhuc.Width = 94;
            // 
            // colMauVai
            // 
            this.colMauVai.Caption = "Màu vải";
            this.colMauVai.FieldName = "MauVai";
            this.colMauVai.MinWidth = 25;
            this.colMauVai.Name = "colMauVai";
            this.colMauVai.Visible = true;
            this.colMauVai.VisibleIndex = 20;
            this.colMauVai.Width = 94;
            // 
            // colisTheoMau
            // 
            this.colisTheoMau.FieldName = "isTheoMau";
            this.colisTheoMau.MinWidth = 25;
            this.colisTheoMau.Name = "colisTheoMau";
            this.colisTheoMau.Width = 94;
            // 
            // colTongSoLopDaTrai
            // 
            this.colTongSoLopDaTrai.FieldName = "TongSoLopDaTrai";
            this.colTongSoLopDaTrai.MinWidth = 25;
            this.colTongSoLopDaTrai.Name = "colTongSoLopDaTrai";
            this.colTongSoLopDaTrai.Visible = true;
            this.colTongSoLopDaTrai.VisibleIndex = 21;
            this.colTongSoLopDaTrai.Width = 94;
            // 
            // btn_in
            // 
            this.btn_in.Caption = "In";
            this.btn_in.Id = 0;
            this.btn_in.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_in.ImageOptions.Image")));
            this.btn_in.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btn_in.ImageOptions.LargeImage")));
            this.btn_in.Name = "btn_in";
            this.btn_in.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btn_in.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_in_ItemClick);
            // 
            // Form_ChiTietPhieuHoachToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(929, 450);
            this.Controls.Add(this.gridControl_data);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "Form_ChiTietPhieuHoachToan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết phiếu hoạch toán";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_ChiTietPhieuHoachToan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chiTietPhieuHoachToanBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private QuanLySanPham quanLySanPham;
        private System.Windows.Forms.BindingSource chiTietPhieuHoachToanBindingSource;
        private QuanLySanPhamTableAdapters.ChiTietPhieuHoachToanTableAdapter chiTietPhieuHoachToanTableAdapter;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.BarButtonItem btn_in;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraGrid.GridControl gridControl_data;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colChungLoaiGop;
        private DevExpress.XtraGrid.Columns.GridColumn colIdChiTiet;
        private DevExpress.XtraGrid.Columns.GridColumn colIdPhieuTongHop;
        private DevExpress.XtraGrid.Columns.GridColumn colPhieuHoachToanId;
        private DevExpress.XtraGrid.Columns.GridColumn colNgay;
        private DevExpress.XtraGrid.Columns.GridColumn colLoaiNguyenLieu;
        private DevExpress.XtraGrid.Columns.GridColumn colArt;
        private DevExpress.XtraGrid.Columns.GridColumn colDinhMucSoDo;
        private DevExpress.XtraGrid.Columns.GridColumn colCoVoc;
        private DevExpress.XtraGrid.Columns.GridColumn colSLDauCay;
        private DevExpress.XtraGrid.Columns.GridColumn colThucTe;
        private DevExpress.XtraGrid.Columns.GridColumn colDauKhucPhatSinh;
        private DevExpress.XtraGrid.Columns.GridColumn colTieuHao;
        private DevExpress.XtraGrid.Columns.GridColumn colCayDoConLai;
        private DevExpress.XtraGrid.Columns.GridColumn colTonDauKhuc;
        private DevExpress.XtraGrid.Columns.GridColumn colChenhLechThuaThieu;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongBTP;
        private DevExpress.XtraGrid.Columns.GridColumn colDinhMuc;
        private DevExpress.XtraGrid.Columns.GridColumn colDinhMucBoSung;
        private DevExpress.XtraGrid.Columns.GridColumn colThucNhan;
        private DevExpress.XtraGrid.Columns.GridColumn colThayThan;
        private DevExpress.XtraGrid.Columns.GridColumn colNguyenLieuCay;
        private DevExpress.XtraGrid.Columns.GridColumn colNguyenLieuKhuc;
        private DevExpress.XtraGrid.Columns.GridColumn colMauVai;
        private DevExpress.XtraGrid.Columns.GridColumn colisTheoMau;
        private DevExpress.XtraGrid.Columns.GridColumn colTongSoLopDaTrai;
    }
}