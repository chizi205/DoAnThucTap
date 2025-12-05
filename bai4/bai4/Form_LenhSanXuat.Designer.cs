
namespace bai4
{
    partial class Form_LenhSanXuat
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
            this.gridControl_data = new DevExpress.XtraGrid.GridControl();
            this.lenhSanXuatBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLySanPham = new bai4.QuanLySanPham();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMaHang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLenhSanXuat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colChungLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenPhongBan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongLenh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongChuaCat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongDongBo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongDaCat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongDaTrai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongQuetKho = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoLuongDaCapNhatViTri = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBTPGiaoChuyen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBTPChuaGiaoChuyen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lenhSanXuatTableAdapter = new bai4.QuanLySanPhamTableAdapters.LenhSanXuatTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lenhSanXuatBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl_data
            // 
            this.gridControl_data.DataSource = this.lenhSanXuatBindingSource;
            this.gridControl_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl_data.Location = new System.Drawing.Point(0, 0);
            this.gridControl_data.MainView = this.gridView1;
            this.gridControl_data.Name = "gridControl_data";
            this.gridControl_data.Size = new System.Drawing.Size(800, 450);
            this.gridControl_data.TabIndex = 0;
            this.gridControl_data.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // lenhSanXuatBindingSource
            // 
            this.lenhSanXuatBindingSource.DataMember = "LenhSanXuat";
            this.lenhSanXuatBindingSource.DataSource = this.quanLySanPham;
            // 
            // quanLySanPham
            // 
            this.quanLySanPham.DataSetName = "QuanLySanPham";
            this.quanLySanPham.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMaHang,
            this.colLenhSanXuat,
            this.colChungLoai,
            this.colTenPhongBan,
            this.colSoLuongLenh,
            this.colSoLuongChuaCat,
            this.colSoLuongDongBo,
            this.colSoLuongDaCat,
            this.colSoLuongDaTrai,
            this.colSoLuongQuetKho,
            this.colSoLuongDaCapNhatViTri,
            this.colBTPGiaoChuyen,
            this.colBTPChuaGiaoChuyen});
            this.gridView1.GridControl = this.gridControl_data;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsFind.AlwaysVisible = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowViewCaption = true;
            this.gridView1.ViewCaption = "Tiến độ cắt-Cutting progess";
            // 
            // colMaHang
            // 
            this.colMaHang.Caption = "Mã hàng";
            this.colMaHang.FieldName = "MaHang";
            this.colMaHang.MinWidth = 25;
            this.colMaHang.Name = "colMaHang";
            this.colMaHang.Visible = true;
            this.colMaHang.VisibleIndex = 0;
            this.colMaHang.Width = 94;
            // 
            // colLenhSanXuat
            // 
            this.colLenhSanXuat.Caption = "Lệnh sản xuất";
            this.colLenhSanXuat.FieldName = "LenhSanXuat";
            this.colLenhSanXuat.MinWidth = 25;
            this.colLenhSanXuat.Name = "colLenhSanXuat";
            this.colLenhSanXuat.Visible = true;
            this.colLenhSanXuat.VisibleIndex = 1;
            this.colLenhSanXuat.Width = 94;
            // 
            // colChungLoai
            // 
            this.colChungLoai.Caption = "Chủng loại";
            this.colChungLoai.FieldName = "ChungLoai";
            this.colChungLoai.MinWidth = 25;
            this.colChungLoai.Name = "colChungLoai";
            this.colChungLoai.Visible = true;
            this.colChungLoai.VisibleIndex = 2;
            this.colChungLoai.Width = 94;
            // 
            // colTenPhongBan
            // 
            this.colTenPhongBan.Caption = "Tên phòng ban";
            this.colTenPhongBan.FieldName = "TenPhongBan";
            this.colTenPhongBan.MinWidth = 25;
            this.colTenPhongBan.Name = "colTenPhongBan";
            this.colTenPhongBan.Visible = true;
            this.colTenPhongBan.VisibleIndex = 3;
            this.colTenPhongBan.Width = 94;
            // 
            // colSoLuongLenh
            // 
            this.colSoLuongLenh.Caption = "Số lượng lệnh";
            this.colSoLuongLenh.FieldName = "SoLuongLenh";
            this.colSoLuongLenh.MinWidth = 25;
            this.colSoLuongLenh.Name = "colSoLuongLenh";
            this.colSoLuongLenh.Visible = true;
            this.colSoLuongLenh.VisibleIndex = 4;
            this.colSoLuongLenh.Width = 94;
            // 
            // colSoLuongChuaCat
            // 
            this.colSoLuongChuaCat.Caption = "Số lượng chưa cắt";
            this.colSoLuongChuaCat.FieldName = "SoLuongChuaCat";
            this.colSoLuongChuaCat.MinWidth = 25;
            this.colSoLuongChuaCat.Name = "colSoLuongChuaCat";
            this.colSoLuongChuaCat.Visible = true;
            this.colSoLuongChuaCat.VisibleIndex = 5;
            this.colSoLuongChuaCat.Width = 94;
            // 
            // colSoLuongDongBo
            // 
            this.colSoLuongDongBo.Caption = "Số lượng đồng bộ";
            this.colSoLuongDongBo.FieldName = "SoLuongDongBo";
            this.colSoLuongDongBo.MinWidth = 25;
            this.colSoLuongDongBo.Name = "colSoLuongDongBo";
            this.colSoLuongDongBo.Visible = true;
            this.colSoLuongDongBo.VisibleIndex = 6;
            this.colSoLuongDongBo.Width = 94;
            // 
            // colSoLuongDaCat
            // 
            this.colSoLuongDaCat.Caption = "Số lượng đã cắt";
            this.colSoLuongDaCat.FieldName = "SoLuongDaCat";
            this.colSoLuongDaCat.MinWidth = 25;
            this.colSoLuongDaCat.Name = "colSoLuongDaCat";
            this.colSoLuongDaCat.Visible = true;
            this.colSoLuongDaCat.VisibleIndex = 7;
            this.colSoLuongDaCat.Width = 94;
            // 
            // colSoLuongDaTrai
            // 
            this.colSoLuongDaTrai.Caption = "Số lượng đã trải";
            this.colSoLuongDaTrai.FieldName = "SoLuongDaTrai";
            this.colSoLuongDaTrai.MinWidth = 25;
            this.colSoLuongDaTrai.Name = "colSoLuongDaTrai";
            this.colSoLuongDaTrai.Visible = true;
            this.colSoLuongDaTrai.VisibleIndex = 8;
            this.colSoLuongDaTrai.Width = 94;
            // 
            // colSoLuongQuetKho
            // 
            this.colSoLuongQuetKho.Caption = "Số lượng quét kho";
            this.colSoLuongQuetKho.FieldName = "SoLuongQuetKho";
            this.colSoLuongQuetKho.MinWidth = 25;
            this.colSoLuongQuetKho.Name = "colSoLuongQuetKho";
            this.colSoLuongQuetKho.Width = 94;
            // 
            // colSoLuongDaCapNhatViTri
            // 
            this.colSoLuongDaCapNhatViTri.FieldName = "SoLuongDaCapNhatViTri";
            this.colSoLuongDaCapNhatViTri.MinWidth = 25;
            this.colSoLuongDaCapNhatViTri.Name = "colSoLuongDaCapNhatViTri";
            this.colSoLuongDaCapNhatViTri.Width = 94;
            // 
            // colBTPGiaoChuyen
            // 
            this.colBTPGiaoChuyen.Caption = "BTN Giao chuyền";
            this.colBTPGiaoChuyen.FieldName = "BTPGiaoChuyen";
            this.colBTPGiaoChuyen.MinWidth = 25;
            this.colBTPGiaoChuyen.Name = "colBTPGiaoChuyen";
            this.colBTPGiaoChuyen.Visible = true;
            this.colBTPGiaoChuyen.VisibleIndex = 9;
            this.colBTPGiaoChuyen.Width = 94;
            // 
            // colBTPChuaGiaoChuyen
            // 
            this.colBTPChuaGiaoChuyen.Caption = "BTN Chưa giao chuyền";
            this.colBTPChuaGiaoChuyen.FieldName = "BTPChuaGiaoChuyen";
            this.colBTPChuaGiaoChuyen.MinWidth = 25;
            this.colBTPChuaGiaoChuyen.Name = "colBTPChuaGiaoChuyen";
            this.colBTPChuaGiaoChuyen.Visible = true;
            this.colBTPChuaGiaoChuyen.VisibleIndex = 10;
            this.colBTPChuaGiaoChuyen.Width = 94;
            // 
            // lenhSanXuatTableAdapter
            // 
            this.lenhSanXuatTableAdapter.ClearBeforeFill = true;
            // 
            // Form_LenhSanXuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridControl_data);
            this.Name = "Form_LenhSanXuat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lệnh Sản Xuất";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_LenhSanXuat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lenhSanXuatBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl_data;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private QuanLySanPham quanLySanPham;
        private System.Windows.Forms.BindingSource lenhSanXuatBindingSource;
        private QuanLySanPhamTableAdapters.LenhSanXuatTableAdapter lenhSanXuatTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colMaHang;
        private DevExpress.XtraGrid.Columns.GridColumn colLenhSanXuat;
        private DevExpress.XtraGrid.Columns.GridColumn colChungLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colTenPhongBan;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongLenh;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongChuaCat;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongDongBo;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongDaCat;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongDaTrai;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongQuetKho;
        private DevExpress.XtraGrid.Columns.GridColumn colSoLuongDaCapNhatViTri;
        private DevExpress.XtraGrid.Columns.GridColumn colBTPGiaoChuyen;
        private DevExpress.XtraGrid.Columns.GridColumn colBTPChuaGiaoChuyen;
    }
}