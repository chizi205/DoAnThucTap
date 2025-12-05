
namespace bai4
{
    partial class Form_DanhMucSoKhoiTheoViTri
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
            this.vTongQuanViTriKho1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLySanPham = new bai4.QuanLySanPham();
            this.v_TongQuanViTriKho1TableAdapter = new bai4.QuanLySanPhamTableAdapters.v_TongQuanViTriKho1TableAdapter();
            this.treeList1 = new DevExpress.XtraTreeList.TreeList();
            this.colVTId = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colTenViTri = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colParentId = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colTongSoKhoi = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colTongSoKhoiDaChua = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colChiemDung = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colSoKhoiConLai = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            ((System.ComponentModel.ISupportInitialize)(this.vTongQuanViTriKho1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.treeList1)).BeginInit();
            this.SuspendLayout();
            // 
            // vTongQuanViTriKho1BindingSource
            // 
            this.vTongQuanViTriKho1BindingSource.DataMember = "v_TongQuanViTriKho1";
            this.vTongQuanViTriKho1BindingSource.DataSource = this.quanLySanPham;
            // 
            // quanLySanPham
            // 
            this.quanLySanPham.DataSetName = "QuanLySanPham";
            this.quanLySanPham.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // v_TongQuanViTriKho1TableAdapter
            // 
            this.v_TongQuanViTriKho1TableAdapter.ClearBeforeFill = true;
            // 
            // treeList1
            // 
            this.treeList1.Columns.AddRange(new DevExpress.XtraTreeList.Columns.TreeListColumn[] {
            this.colVTId,
            this.colTenViTri,
            this.colParentId,
            this.colTongSoKhoi,
            this.colTongSoKhoiDaChua,
            this.colChiemDung,
            this.colSoKhoiConLai});
            this.treeList1.DataSource = this.vTongQuanViTriKho1BindingSource;
            this.treeList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeList1.FixedLineWidth = 1;
            this.treeList1.Location = new System.Drawing.Point(0, 0);
            this.treeList1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeList1.MinWidth = 21;
            this.treeList1.Name = "treeList1";
            this.treeList1.Size = new System.Drawing.Size(1066, 478);
            this.treeList1.TabIndex = 4;
            this.treeList1.TreeLevelWidth = 17;
            // 
            // colVTId
            // 
            this.colVTId.Caption = "Mã vị trí";
            this.colVTId.FieldName = "VTId";
            this.colVTId.Name = "colVTId";
            this.colVTId.Visible = true;
            this.colVTId.VisibleIndex = 0;
            // 
            // colTenViTri
            // 
            this.colTenViTri.Caption = "Tên vị trí";
            this.colTenViTri.FieldName = "TenViTri";
            this.colTenViTri.Name = "colTenViTri";
            this.colTenViTri.Visible = true;
            this.colTenViTri.VisibleIndex = 2;
            // 
            // colParentId
            // 
            this.colParentId.FieldName = "ParentId";
            this.colParentId.Name = "colParentId";
            // 
            // colTongSoKhoi
            // 
            this.colTongSoKhoi.Caption = "Số khối tối  đa";
            this.colTongSoKhoi.FieldName = "TongSoKhoi";
            this.colTongSoKhoi.Name = "colTongSoKhoi";
            this.colTongSoKhoi.Visible = true;
            this.colTongSoKhoi.VisibleIndex = 4;
            // 
            // colTongSoKhoiDaChua
            // 
            this.colTongSoKhoiDaChua.Caption = "Số khối đã chứa";
            this.colTongSoKhoiDaChua.FieldName = "TongSoKhoiDaChua";
            this.colTongSoKhoiDaChua.Name = "colTongSoKhoiDaChua";
            this.colTongSoKhoiDaChua.Visible = true;
            this.colTongSoKhoiDaChua.VisibleIndex = 5;
            // 
            // colChiemDung
            // 
            this.colChiemDung.Caption = "Chiếm dụng";
            this.colChiemDung.FieldName = "ChiemDung";
            this.colChiemDung.Name = "colChiemDung";
            this.colChiemDung.Visible = true;
            this.colChiemDung.VisibleIndex = 3;
            // 
            // colSoKhoiConLai
            // 
            this.colSoKhoiConLai.Caption = "Số khối còn lại";
            this.colSoKhoiConLai.FieldName = "SoKhoiConLai";
            this.colSoKhoiConLai.Name = "colSoKhoiConLai";
            this.colSoKhoiConLai.Visible = true;
            this.colSoKhoiConLai.VisibleIndex = 1;
            // 
            // Form_DanhMucSoKhoiTheoViTri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1066, 478);
            this.Controls.Add(this.treeList1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form_DanhMucSoKhoiTheoViTri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_DanhMucSoKhoiTheoViTri";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_DanhMucSoKhoiTheoViTri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vTongQuanViTriKho1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLySanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.treeList1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private QuanLySanPham quanLySanPham;
        private System.Windows.Forms.BindingSource vTongQuanViTriKho1BindingSource;
        private QuanLySanPhamTableAdapters.v_TongQuanViTriKho1TableAdapter v_TongQuanViTriKho1TableAdapter;
        private DevExpress.XtraTreeList.TreeList treeList1;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colVTId;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colTenViTri;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colParentId;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colTongSoKhoi;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colTongSoKhoiDaChua;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colChiemDung;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colSoKhoiConLai;
    }
}