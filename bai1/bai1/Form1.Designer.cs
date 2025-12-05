
namespace bai1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Pan_left = new DevExpress.XtraEditors.PanelControl();
            this.pan_right = new DevExpress.XtraEditors.PanelControl();
            this.pic_Logo = new DevExpress.XtraEditors.PictureEdit();
            this.pic_Anh = new DevExpress.XtraEditors.PictureEdit();
            this.lbl_Welcom = new DevExpress.XtraEditors.LabelControl();
            this.txt_TenDangNhap = new DevExpress.XtraEditors.TextEdit();
            this.txt_MK = new DevExpress.XtraEditors.TextEdit();
            this.chk_NhoMK = new DevExpress.XtraEditors.CheckEdit();
            this.btn_DoiMK = new System.Windows.Forms.Button();
            this.btn_DangNhap = new System.Windows.Forms.Button();
            this.lbl_ = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.Pan_left)).BeginInit();
            this.Pan_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pan_right)).BeginInit();
            this.pan_right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Logo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Anh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TenDangNhap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_MK.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chk_NhoMK.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // Pan_left
            // 
            this.Pan_left.Appearance.BackColor = System.Drawing.Color.SkyBlue;
            this.Pan_left.Appearance.Options.UseBackColor = true;
            this.Pan_left.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.Pan_left.Controls.Add(this.pic_Anh);
            this.Pan_left.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pan_left.Location = new System.Drawing.Point(0, 0);
            this.Pan_left.Name = "Pan_left";
            this.Pan_left.Size = new System.Drawing.Size(519, 551);
            this.Pan_left.TabIndex = 0;
            // 
            // pan_right
            // 
            this.pan_right.Appearance.BackColor = System.Drawing.Color.White;
            this.pan_right.Appearance.Options.UseBackColor = true;
            this.pan_right.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pan_right.Controls.Add(this.simpleButton1);
            this.pan_right.Controls.Add(this.label1);
            this.pan_right.Controls.Add(this.lbl_);
            this.pan_right.Controls.Add(this.btn_DangNhap);
            this.pan_right.Controls.Add(this.btn_DoiMK);
            this.pan_right.Controls.Add(this.chk_NhoMK);
            this.pan_right.Controls.Add(this.txt_MK);
            this.pan_right.Controls.Add(this.txt_TenDangNhap);
            this.pan_right.Controls.Add(this.lbl_Welcom);
            this.pan_right.Controls.Add(this.pic_Logo);
            this.pan_right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pan_right.Location = new System.Drawing.Point(519, 0);
            this.pan_right.Name = "pan_right";
            this.pan_right.Size = new System.Drawing.Size(441, 551);
            this.pan_right.TabIndex = 1;
            // 
            // pic_Logo
            // 
            this.pic_Logo.EditValue = global::bai1.Properties.Resources.th;
            this.pic_Logo.Location = new System.Drawing.Point(163, 40);
            this.pic_Logo.Name = "pic_Logo";
            this.pic_Logo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pic_Logo.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pic_Logo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.pic_Logo.Size = new System.Drawing.Size(132, 111);
            this.pic_Logo.TabIndex = 0;
            // 
            // pic_Anh
            // 
            this.pic_Anh.EditValue = global::bai1.Properties.Resources.thi_cong_xay_dung_cong_ty_co_phan_dong_tien33121;
            this.pic_Anh.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pic_Anh.Location = new System.Drawing.Point(0, 103);
            this.pic_Anh.Name = "pic_Anh";
            this.pic_Anh.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pic_Anh.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.pic_Anh.Size = new System.Drawing.Size(519, 344);
            this.pic_Anh.TabIndex = 0;
            // 
            // lbl_Welcom
            // 
            this.lbl_Welcom.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Welcom.Appearance.Options.UseFont = true;
            this.lbl_Welcom.Location = new System.Drawing.Point(70, 169);
            this.lbl_Welcom.Name = "lbl_Welcom";
            this.lbl_Welcom.Size = new System.Drawing.Size(299, 37);
            this.lbl_Welcom.TabIndex = 1;
            this.lbl_Welcom.Text = "Welcome to Hi-Garment";
            // 
            // txt_TenDangNhap
            // 
            this.txt_TenDangNhap.Location = new System.Drawing.Point(23, 275);
            this.txt_TenDangNhap.Name = "txt_TenDangNhap";
            this.txt_TenDangNhap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TenDangNhap.Properties.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.txt_TenDangNhap.Properties.Appearance.Options.UseFont = true;
            this.txt_TenDangNhap.Properties.Appearance.Options.UseForeColor = true;
            this.txt_TenDangNhap.Size = new System.Drawing.Size(384, 30);
            this.txt_TenDangNhap.TabIndex = 2;
            // 
            // txt_MK
            // 
            this.txt_MK.Location = new System.Drawing.Point(23, 327);
            this.txt_MK.Name = "txt_MK";
            this.txt_MK.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MK.Properties.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.txt_MK.Properties.Appearance.Options.UseFont = true;
            this.txt_MK.Properties.Appearance.Options.UseForeColor = true;
            this.txt_MK.Size = new System.Drawing.Size(384, 30);
            this.txt_MK.TabIndex = 3;
            this.txt_MK.Click += new System.EventHandler(this.txt_MK_Click);
            // 
            // chk_NhoMK
            // 
            this.chk_NhoMK.Location = new System.Drawing.Point(23, 385);
            this.chk_NhoMK.Name = "chk_NhoMK";
            this.chk_NhoMK.Properties.Caption = "checkEdit1";
            this.chk_NhoMK.Size = new System.Drawing.Size(147, 24);
            this.chk_NhoMK.TabIndex = 4;
            // 
            // btn_DoiMK
            // 
            this.btn_DoiMK.FlatAppearance.BorderSize = 0;
            this.btn_DoiMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DoiMK.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DoiMK.ForeColor = System.Drawing.Color.Blue;
            this.btn_DoiMK.Location = new System.Drawing.Point(276, 376);
            this.btn_DoiMK.Name = "btn_DoiMK";
            this.btn_DoiMK.Size = new System.Drawing.Size(131, 33);
            this.btn_DoiMK.TabIndex = 6;
            this.btn_DoiMK.Text = "Đổi mật khẩu";
            this.btn_DoiMK.UseVisualStyleBackColor = true;
            // 
            // btn_DangNhap
            // 
            this.btn_DangNhap.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btn_DangNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangNhap.ForeColor = System.Drawing.Color.White;
            this.btn_DangNhap.Location = new System.Drawing.Point(23, 430);
            this.btn_DangNhap.Name = "btn_DangNhap";
            this.btn_DangNhap.Size = new System.Drawing.Size(384, 59);
            this.btn_DangNhap.TabIndex = 7;
            this.btn_DangNhap.Text = "Đăng nhập";
            this.btn_DangNhap.UseVisualStyleBackColor = false;
            this.btn_DangNhap.Click += new System.EventHandler(this.btn_DangNhap_Click);
            // 
            // lbl_
            // 
            this.lbl_.AutoSize = true;
            this.lbl_.Location = new System.Drawing.Point(20, 525);
            this.lbl_.Name = "lbl_";
            this.lbl_.Size = new System.Drawing.Size(185, 17);
            this.lbl_.TabIndex = 1;
            this.lbl_.Text = "Copyright @ 2020 - NVSOFT";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(311, 523);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "Debug mode";
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(382, 3);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(47, 38);
            this.simpleButton1.TabIndex = 9;
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 551);
            this.Controls.Add(this.pan_right);
            this.Controls.Add(this.Pan_left);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Pan_left)).EndInit();
            this.Pan_left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pan_right)).EndInit();
            this.pan_right.ResumeLayout(false);
            this.pan_right.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Logo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Anh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TenDangNhap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_MK.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chk_NhoMK.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl Pan_left;
        private DevExpress.XtraEditors.PanelControl pan_right;
        private DevExpress.XtraEditors.PictureEdit pic_Anh;
        private DevExpress.XtraEditors.PictureEdit pic_Logo;
        private DevExpress.XtraEditors.TextEdit txt_TenDangNhap;
        private DevExpress.XtraEditors.LabelControl lbl_Welcom;
        private DevExpress.XtraEditors.TextEdit txt_MK;
        private DevExpress.XtraEditors.CheckEdit chk_NhoMK;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_;
        private System.Windows.Forms.Button btn_DangNhap;
        private System.Windows.Forms.Button btn_DoiMK;
    }
}

