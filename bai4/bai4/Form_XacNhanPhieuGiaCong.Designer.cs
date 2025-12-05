
namespace bai4
{
    partial class Form_XacNhanPhieuGiaCong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_XacNhanPhieuGiaCong));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btn_XoaDong = new DevExpress.XtraEditors.SimpleButton();
            this.btn_MoKhoaPhieu = new DevExpress.XtraEditors.SimpleButton();
            this.btn_XuatFileExcel = new DevExpress.XtraEditors.SimpleButton();
            this.chk_QuetHet = new DevExpress.XtraEditors.CheckEdit();
            this.textEdit1 = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.gridControl_data = new DevExpress.XtraGrid.GridControl();
            this.bTPXuatKhoChiTietBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLySanPham = new bai4.QuanLySanPham();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colBarcodeGRBTP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTemBarCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLenhSX = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMua = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaHang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colChungLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBanMay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSLXuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSLNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTemBarCodeMoi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiQuetxuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThoiGianQuetxuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNguoiXacNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThoiGianXacNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bTP_XuatKhoChiTietTableAdapter = new bai4.QuanLySanPhamTableAdapters.BTP_XuatKhoChiTietTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chk_QuetHet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bTPXuatKhoChiTietBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btn_XoaDong);
            this.splitContainerControl1.Panel1.Controls.Add(this.btn_MoKhoaPhieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.btn_XuatFileExcel);
            this.splitContainerControl1.Panel1.Controls.Add(this.chk_QuetHet);
            this.splitContainerControl1.Panel1.Controls.Add(this.textEdit1);
            this.splitContainerControl1.Panel1.Controls.Add(this.labelControl1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.gridControl_data);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1924, 450);
            this.splitContainerControl1.SplitterPosition = 78;
            this.splitContainerControl1.TabIndex = 0;
            // 
            // btn_XoaDong
            // 
            this.btn_XoaDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_XoaDong.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XoaDong.Appearance.Options.UseFont = true;
            this.btn_XoaDong.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_XoaDong.ImageOptions.Image")));
            this.btn_XoaDong.Location = new System.Drawing.Point(1754, 19);
            this.btn_XoaDong.Name = "btn_XoaDong";
            this.btn_XoaDong.Size = new System.Drawing.Size(145, 39);
            this.btn_XoaDong.TabIndex = 5;
            this.btn_XoaDong.Text = "Xóa dòng";
            this.btn_XoaDong.Click += new System.EventHandler(this.btn_XoaDong_Click);
            // 
            // btn_MoKhoaPhieu
            // 
            this.btn_MoKhoaPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_MoKhoaPhieu.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MoKhoaPhieu.Appearance.Options.UseFont = true;
            this.btn_MoKhoaPhieu.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_MoKhoaPhieu.ImageOptions.Image")));
            this.btn_MoKhoaPhieu.Location = new System.Drawing.Point(1538, 19);
            this.btn_MoKhoaPhieu.Name = "btn_MoKhoaPhieu";
            this.btn_MoKhoaPhieu.Size = new System.Drawing.Size(183, 39);
            this.btn_MoKhoaPhieu.TabIndex = 4;
            this.btn_MoKhoaPhieu.Text = "Mở khóa phiếu";
            // 
            // btn_XuatFileExcel
            // 
            this.btn_XuatFileExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_XuatFileExcel.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XuatFileExcel.Appearance.Options.UseFont = true;
            this.btn_XuatFileExcel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_XuatFileExcel.ImageOptions.Image")));
            this.btn_XuatFileExcel.Location = new System.Drawing.Point(1352, 19);
            this.btn_XuatFileExcel.Name = "btn_XuatFileExcel";
            this.btn_XuatFileExcel.Size = new System.Drawing.Size(145, 39);
            this.btn_XuatFileExcel.TabIndex = 3;
            this.btn_XuatFileExcel.Text = "Xuất EXCEL";
            // 
            // chk_QuetHet
            // 
            this.chk_QuetHet.Location = new System.Drawing.Point(405, 27);
            this.chk_QuetHet.Name = "chk_QuetHet";
            this.chk_QuetHet.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_QuetHet.Properties.Appearance.ForeColor = System.Drawing.Color.Blue;
            this.chk_QuetHet.Properties.Appearance.Options.UseFont = true;
            this.chk_QuetHet.Properties.Appearance.Options.UseForeColor = true;
            this.chk_QuetHet.Properties.Caption = "QUÉT HẾT";
            this.chk_QuetHet.Size = new System.Drawing.Size(114, 24);
            this.chk_QuetHet.TabIndex = 2;
            // 
            // textEdit1
            // 
            this.textEdit1.Location = new System.Drawing.Point(119, 21);
            this.textEdit1.Name = "textEdit1";
            this.textEdit1.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.textEdit1.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEdit1.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.textEdit1.Properties.Appearance.Options.UseBackColor = true;
            this.textEdit1.Properties.Appearance.Options.UseFont = true;
            this.textEdit1.Properties.Appearance.Options.UseForeColor = true;
            this.textEdit1.Size = new System.Drawing.Size(269, 36);
            this.textEdit1.TabIndex = 1;
            this.textEdit1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textEdit1_KeyDown);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Blue;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 29);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(101, 19);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "BarcodeBTP:";
            // 
            // gridControl_data
            // 
            this.gridControl_data.DataSource = this.bTPXuatKhoChiTietBindingSource;
            this.gridControl_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl_data.Location = new System.Drawing.Point(0, 0);
            this.gridControl_data.MainView = this.gridView1;
            this.gridControl_data.Name = "gridControl_data";
            this.gridControl_data.Size = new System.Drawing.Size(1924, 360);
            this.gridControl_data.TabIndex = 0;
            this.gridControl_data.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // bTPXuatKhoChiTietBindingSource
            // 
            this.bTPXuatKhoChiTietBindingSource.DataMember = "BTP_XuatKhoChiTiet";
            this.bTPXuatKhoChiTietBindingSource.DataSource = this.quanLySanPham;
            // 
            // quanLySanPham
            // 
            this.quanLySanPham.DataSetName = "QuanLySanPham";
            this.quanLySanPham.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colBarcodeGRBTP,
            this.colTemBarCode,
            this.colLenhSX,
            this.colMua,
            this.colMaHang,
            this.colChungLoai,
            this.colSize,
            this.colBanMay,
            this.colSLXuat,
            this.colSLNhan,
            this.colTemBarCodeMoi,
            this.colNguoiQuetxuat,
            this.colThoiGianQuetxuat,
            this.colNguoiXacNhan,
            this.colThoiGianXacNhan});
            this.gridView1.GridControl = this.gridControl_data;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsFind.AlwaysVisible = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowViewCaption = true;
            this.gridView1.ViewCaption = "DANH SÁCH BTP ĐÃ QUÉT";
            // 
            // colBarcodeGRBTP
            // 
            this.colBarcodeGRBTP.FieldName = "BarcodeGRBTP";
            this.colBarcodeGRBTP.MinWidth = 25;
            this.colBarcodeGRBTP.Name = "colBarcodeGRBTP";
            this.colBarcodeGRBTP.Width = 94;
            // 
            // colTemBarCode
            // 
            this.colTemBarCode.Caption = "TemBarcode";
            this.colTemBarCode.FieldName = "TemBarCode";
            this.colTemBarCode.MinWidth = 25;
            this.colTemBarCode.Name = "colTemBarCode";
            this.colTemBarCode.Visible = true;
            this.colTemBarCode.VisibleIndex = 0;
            this.colTemBarCode.Width = 94;
            // 
            // colLenhSX
            // 
            this.colLenhSX.Caption = "Lệnh SX";
            this.colLenhSX.FieldName = "LenhSX";
            this.colLenhSX.MinWidth = 25;
            this.colLenhSX.Name = "colLenhSX";
            this.colLenhSX.Visible = true;
            this.colLenhSX.VisibleIndex = 1;
            this.colLenhSX.Width = 94;
            // 
            // colMua
            // 
            this.colMua.Caption = "Mùa";
            this.colMua.FieldName = "Mua";
            this.colMua.MinWidth = 25;
            this.colMua.Name = "colMua";
            this.colMua.Visible = true;
            this.colMua.VisibleIndex = 2;
            this.colMua.Width = 94;
            // 
            // colMaHang
            // 
            this.colMaHang.Caption = "Mã Hàng";
            this.colMaHang.FieldName = "MaHang";
            this.colMaHang.MinWidth = 25;
            this.colMaHang.Name = "colMaHang";
            this.colMaHang.Visible = true;
            this.colMaHang.VisibleIndex = 3;
            this.colMaHang.Width = 94;
            // 
            // colChungLoai
            // 
            this.colChungLoai.Caption = "Chủng loại";
            this.colChungLoai.FieldName = "ChungLoai";
            this.colChungLoai.MinWidth = 25;
            this.colChungLoai.Name = "colChungLoai";
            this.colChungLoai.Visible = true;
            this.colChungLoai.VisibleIndex = 4;
            this.colChungLoai.Width = 94;
            // 
            // colSize
            // 
            this.colSize.Caption = "Size";
            this.colSize.FieldName = "Size";
            this.colSize.MinWidth = 25;
            this.colSize.Name = "colSize";
            this.colSize.Visible = true;
            this.colSize.VisibleIndex = 5;
            this.colSize.Width = 94;
            // 
            // colBanMay
            // 
            this.colBanMay.Caption = "Bàn may";
            this.colBanMay.FieldName = "BanMay";
            this.colBanMay.MinWidth = 25;
            this.colBanMay.Name = "colBanMay";
            this.colBanMay.Visible = true;
            this.colBanMay.VisibleIndex = 6;
            this.colBanMay.Width = 94;
            // 
            // colSLXuat
            // 
            this.colSLXuat.Caption = "SL xuất";
            this.colSLXuat.FieldName = "SLXuat";
            this.colSLXuat.MinWidth = 25;
            this.colSLXuat.Name = "colSLXuat";
            this.colSLXuat.Visible = true;
            this.colSLXuat.VisibleIndex = 7;
            this.colSLXuat.Width = 94;
            // 
            // colSLNhan
            // 
            this.colSLNhan.Caption = "SL nhận";
            this.colSLNhan.FieldName = "SLNhan";
            this.colSLNhan.MinWidth = 25;
            this.colSLNhan.Name = "colSLNhan";
            this.colSLNhan.Visible = true;
            this.colSLNhan.VisibleIndex = 8;
            this.colSLNhan.Width = 94;
            // 
            // colTemBarCodeMoi
            // 
            this.colTemBarCodeMoi.Caption = "TemBarcode mới";
            this.colTemBarCodeMoi.FieldName = "TemBarCodeMoi";
            this.colTemBarCodeMoi.MinWidth = 25;
            this.colTemBarCodeMoi.Name = "colTemBarCodeMoi";
            this.colTemBarCodeMoi.Visible = true;
            this.colTemBarCodeMoi.VisibleIndex = 9;
            this.colTemBarCodeMoi.Width = 94;
            // 
            // colNguoiQuetxuat
            // 
            this.colNguoiQuetxuat.Caption = "Người quét xuất";
            this.colNguoiQuetxuat.FieldName = "NguoiQuetxuat";
            this.colNguoiQuetxuat.MinWidth = 25;
            this.colNguoiQuetxuat.Name = "colNguoiQuetxuat";
            this.colNguoiQuetxuat.Visible = true;
            this.colNguoiQuetxuat.VisibleIndex = 10;
            this.colNguoiQuetxuat.Width = 94;
            // 
            // colThoiGianQuetxuat
            // 
            this.colThoiGianQuetxuat.Caption = "Thời gian quét xuất";
            this.colThoiGianQuetxuat.FieldName = "ThoiGianQuetxuat";
            this.colThoiGianQuetxuat.MinWidth = 25;
            this.colThoiGianQuetxuat.Name = "colThoiGianQuetxuat";
            this.colThoiGianQuetxuat.Visible = true;
            this.colThoiGianQuetxuat.VisibleIndex = 11;
            this.colThoiGianQuetxuat.Width = 94;
            // 
            // colNguoiXacNhan
            // 
            this.colNguoiXacNhan.Caption = "Người quét nhận";
            this.colNguoiXacNhan.FieldName = "NguoiXacNhan";
            this.colNguoiXacNhan.MinWidth = 25;
            this.colNguoiXacNhan.Name = "colNguoiXacNhan";
            this.colNguoiXacNhan.Visible = true;
            this.colNguoiXacNhan.VisibleIndex = 12;
            this.colNguoiXacNhan.Width = 94;
            // 
            // colThoiGianXacNhan
            // 
            this.colThoiGianXacNhan.Caption = "Thời gian quét nhận";
            this.colThoiGianXacNhan.FieldName = "ThoiGianXacNhan";
            this.colThoiGianXacNhan.MinWidth = 25;
            this.colThoiGianXacNhan.Name = "colThoiGianXacNhan";
            this.colThoiGianXacNhan.Visible = true;
            this.colThoiGianXacNhan.VisibleIndex = 13;
            this.colThoiGianXacNhan.Width = 94;
            // 
            // bTP_XuatKhoChiTietTableAdapter
            // 
            this.bTP_XuatKhoChiTietTableAdapter.ClearBeforeFill = true;
            // 
            // Form_XacNhanPhieuGiaCong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 450);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "Form_XacNhanPhieuGiaCong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "XÁC NHẬN BTP GIA CÔNG PHIẾU XUẤT KHO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_XacNhanPhieuGiaCong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chk_QuetHet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bTPXuatKhoChiTietBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.SimpleButton btn_XoaDong;
        private DevExpress.XtraEditors.SimpleButton btn_MoKhoaPhieu;
        private DevExpress.XtraEditors.SimpleButton btn_XuatFileExcel;
        private DevExpress.XtraEditors.CheckEdit chk_QuetHet;
        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.GridControl gridControl_data;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private QuanLySanPham quanLySanPham;
        private System.Windows.Forms.BindingSource bTPXuatKhoChiTietBindingSource;
        private QuanLySanPhamTableAdapters.BTP_XuatKhoChiTietTableAdapter bTP_XuatKhoChiTietTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colBarcodeGRBTP;
        private DevExpress.XtraGrid.Columns.GridColumn colTemBarCode;
        private DevExpress.XtraGrid.Columns.GridColumn colLenhSX;
        private DevExpress.XtraGrid.Columns.GridColumn colMua;
        private DevExpress.XtraGrid.Columns.GridColumn colMaHang;
        private DevExpress.XtraGrid.Columns.GridColumn colChungLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colSize;
        private DevExpress.XtraGrid.Columns.GridColumn colBanMay;
        private DevExpress.XtraGrid.Columns.GridColumn colSLXuat;
        private DevExpress.XtraGrid.Columns.GridColumn colSLNhan;
        private DevExpress.XtraGrid.Columns.GridColumn colTemBarCodeMoi;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiQuetxuat;
        private DevExpress.XtraGrid.Columns.GridColumn colThoiGianQuetxuat;
        private DevExpress.XtraGrid.Columns.GridColumn colNguoiXacNhan;
        private DevExpress.XtraGrid.Columns.GridColumn colThoiGianXacNhan;
    }
}