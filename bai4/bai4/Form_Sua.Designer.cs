
namespace bai4
{
    partial class Form_Sua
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Sua));
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.btn_Reset = new DevExpress.XtraEditors.SimpleButton();
            this.btn_LuuChinhSua = new DevExpress.XtraEditors.SimpleButton();
            this.cbb_KichCo = new DevExpress.XtraEditors.ComboBoxEdit();
            this.searchLookUpEdit_LoaiSP = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.textEdit_Mausac = new DevExpress.XtraEditors.TextEdit();
            this.textEdit_Tensp = new DevExpress.XtraEditors.TextEdit();
            this.textEdit_Masp = new DevExpress.XtraEditors.TextEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbb_KichCo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit_LoaiSP.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Mausac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Tensp.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Masp.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.btn_Reset);
            this.groupControl1.Controls.Add(this.btn_LuuChinhSua);
            this.groupControl1.Controls.Add(this.cbb_KichCo);
            this.groupControl1.Controls.Add(this.searchLookUpEdit_LoaiSP);
            this.groupControl1.Controls.Add(this.textEdit_Mausac);
            this.groupControl1.Controls.Add(this.textEdit_Tensp);
            this.groupControl1.Controls.Add(this.textEdit_Masp);
            this.groupControl1.Controls.Add(this.labelControl5);
            this.groupControl1.Controls.Add(this.labelControl4);
            this.groupControl1.Controls.Add(this.labelControl3);
            this.groupControl1.Controls.Add(this.labelControl2);
            this.groupControl1.Controls.Add(this.labelControl1);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(709, 443);
            this.groupControl1.TabIndex = 0;
            this.groupControl1.Text = "Sản phẩm";
            this.groupControl1.Paint += new System.Windows.Forms.PaintEventHandler(this.groupControl1_Paint);
            // 
            // btn_Reset
            // 
            this.btn_Reset.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Reset.ImageOptions.Image")));
            this.btn_Reset.Location = new System.Drawing.Point(179, 312);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(138, 51);
            this.btn_Reset.TabIndex = 14;
            this.btn_Reset.Text = "Reset";
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // btn_LuuChinhSua
            // 
            this.btn_LuuChinhSua.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_LuuChinhSua.ImageOptions.Image")));
            this.btn_LuuChinhSua.Location = new System.Drawing.Point(395, 312);
            this.btn_LuuChinhSua.Name = "btn_LuuChinhSua";
            this.btn_LuuChinhSua.Size = new System.Drawing.Size(146, 51);
            this.btn_LuuChinhSua.TabIndex = 13;
            this.btn_LuuChinhSua.Text = "lưu thay đổi";
            this.btn_LuuChinhSua.Click += new System.EventHandler(this.btn_LuuChinhSua_Click);
            // 
            // cbb_KichCo
            // 
            this.cbb_KichCo.EditValue = "-- Chọn kích cỡ --";
            this.cbb_KichCo.Location = new System.Drawing.Point(429, 59);
            this.cbb_KichCo.Name = "cbb_KichCo";
            this.cbb_KichCo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbb_KichCo.Properties.NullText = "-- Chọn kích cỡ --";
            this.cbb_KichCo.Size = new System.Drawing.Size(207, 22);
            this.cbb_KichCo.TabIndex = 12;
            // 
            // searchLookUpEdit_LoaiSP
            // 
            this.searchLookUpEdit_LoaiSP.Location = new System.Drawing.Point(132, 227);
            this.searchLookUpEdit_LoaiSP.Name = "searchLookUpEdit_LoaiSP";
            this.searchLookUpEdit_LoaiSP.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchLookUpEdit_LoaiSP.Properties.PopupView = this.searchLookUpEdit1View;
            this.searchLookUpEdit_LoaiSP.Size = new System.Drawing.Size(207, 22);
            this.searchLookUpEdit_LoaiSP.TabIndex = 11;

            // 
            // searchLookUpEdit1View
            // 
            this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // textEdit_Mausac
            // 
            this.textEdit_Mausac.Location = new System.Drawing.Point(429, 143);
            this.textEdit_Mausac.Name = "textEdit_Mausac";
            this.textEdit_Mausac.Size = new System.Drawing.Size(207, 22);
            this.textEdit_Mausac.TabIndex = 7;
            // 
            // textEdit_Tensp
            // 
            this.textEdit_Tensp.Location = new System.Drawing.Point(132, 143);
            this.textEdit_Tensp.Name = "textEdit_Tensp";
            this.textEdit_Tensp.Size = new System.Drawing.Size(207, 22);
            this.textEdit_Tensp.TabIndex = 6;
            // 
            // textEdit_Masp
            // 
            this.textEdit_Masp.Enabled = false;
            this.textEdit_Masp.Location = new System.Drawing.Point(132, 59);
            this.textEdit_Masp.Name = "textEdit_Masp";
            this.textEdit_Masp.Size = new System.Drawing.Size(207, 22);
            this.textEdit_Masp.TabIndex = 5;
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(87, 232);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(29, 17);
            this.labelControl5.TabIndex = 4;
            this.labelControl5.Text = "Loại:";
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(358, 62);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(49, 17);
            this.labelControl4.TabIndex = 3;
            this.labelControl4.Text = "Kích cỡ:";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(358, 146);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(54, 17);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Màu sắc:";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(28, 146);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(92, 17);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Tên sản phẩm:";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(28, 62);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(88, 17);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Mã Sản phẩm:";
            // 
            // Form_Sua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(709, 443);
            this.Controls.Add(this.groupControl1);
            this.Name = "Form_Sua";
            this.Text = "Chỉnh sửa sản phẩm";
            this.Load += new System.EventHandler(this.Form_Sua_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbb_KichCo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit_LoaiSP.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Mausac.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Tensp.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Masp.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.TextEdit textEdit_Mausac;
        private DevExpress.XtraEditors.TextEdit textEdit_Tensp;
        private DevExpress.XtraEditors.TextEdit textEdit_Masp;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SearchLookUpEdit searchLookUpEdit_LoaiSP;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
        private DevExpress.XtraEditors.ComboBoxEdit cbb_KichCo;
        private DevExpress.XtraEditors.SimpleButton btn_Reset;
        private DevExpress.XtraEditors.SimpleButton btn_LuuChinhSua;
    }
}