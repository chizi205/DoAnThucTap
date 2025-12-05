
namespace bai1
{
    partial class frm_menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_menu));
            this.pan_top = new DevExpress.XtraEditors.PanelControl();
            this.btn_Thoat = new DevExpress.XtraEditors.SimpleButton();
            this.btn_min = new DevExpress.XtraEditors.SimpleButton();
            this.lbl_HoTen = new System.Windows.Forms.Label();
            this.lbl_ma = new DevExpress.XtraEditors.LabelControl();
            this.pic_User = new DevExpress.XtraEditors.PictureEdit();
            this.tileGroup2 = new DevExpress.XtraEditors.TileGroup();
            this.pan_fill = new DevExpress.XtraEditors.PanelControl();
            this.tileControl1 = new DevExpress.XtraEditors.TileControl();
            ((System.ComponentModel.ISupportInitialize)(this.pan_top)).BeginInit();
            this.pan_top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_User.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pan_fill)).BeginInit();
            this.pan_fill.SuspendLayout();
            this.SuspendLayout();
            // 
            // pan_top
            // 
            this.pan_top.Controls.Add(this.btn_Thoat);
            this.pan_top.Controls.Add(this.btn_min);
            this.pan_top.Controls.Add(this.lbl_HoTen);
            this.pan_top.Controls.Add(this.lbl_ma);
            this.pan_top.Controls.Add(this.pic_User);
            this.pan_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pan_top.Location = new System.Drawing.Point(0, 0);
            this.pan_top.Name = "pan_top";
            this.pan_top.Size = new System.Drawing.Size(971, 118);
            this.pan_top.TabIndex = 0;
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Thoat.ImageOptions.Image")));
            this.btn_Thoat.Location = new System.Drawing.Point(912, 5);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(47, 33);
            this.btn_Thoat.TabIndex = 4;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // btn_min
            // 
            this.btn_min.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_min.ImageOptions.Image")));
            this.btn_min.Location = new System.Drawing.Point(833, 5);
            this.btn_min.Name = "btn_min";
            this.btn_min.Size = new System.Drawing.Size(54, 36);
            this.btn_min.TabIndex = 3;
            this.btn_min.Click += new System.EventHandler(this.btn_min_Click);
            // 
            // lbl_HoTen
            // 
            this.lbl_HoTen.Font = new System.Drawing.Font("Segoe UI Black", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HoTen.ForeColor = System.Drawing.Color.Blue;
            this.lbl_HoTen.Location = new System.Drawing.Point(88, 17);
            this.lbl_HoTen.Name = "lbl_HoTen";
            this.lbl_HoTen.Size = new System.Drawing.Size(96, 50);
            this.lbl_HoTen.TabIndex = 2;
            this.lbl_HoTen.Text = "BÙI KIM THOA";
            // 
            // lbl_ma
            // 
            this.lbl_ma.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ma.Appearance.ForeColor = System.Drawing.Color.Red;
            this.lbl_ma.Appearance.Options.UseFont = true;
            this.lbl_ma.Appearance.Options.UseForeColor = true;
            this.lbl_ma.Location = new System.Drawing.Point(25, 83);
            this.lbl_ma.Name = "lbl_ma";
            this.lbl_ma.Size = new System.Drawing.Size(35, 17);
            this.lbl_ma.TabIndex = 1;
            this.lbl_ma.Text = "04307";
            // 
            // pic_User
            // 
            this.pic_User.EditValue = global::bai1.Properties.Resources.profile;
            this.pic_User.Location = new System.Drawing.Point(12, 12);
            this.pic_User.Name = "pic_User";
            this.pic_User.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pic_User.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.pic_User.Size = new System.Drawing.Size(60, 52);
            this.pic_User.TabIndex = 0;
            // 
            // tileGroup2
            // 
            this.tileGroup2.Name = "tileGroup2";
            // 
            // pan_fill
            // 
            this.pan_fill.Controls.Add(this.tileControl1);
            this.pan_fill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pan_fill.Location = new System.Drawing.Point(0, 118);
            this.pan_fill.Name = "pan_fill";
            this.pan_fill.Size = new System.Drawing.Size(971, 424);
            this.pan_fill.TabIndex = 1;
            // 
            // tileControl1
            // 
            this.tileControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileControl1.Location = new System.Drawing.Point(2, 2);
            this.tileControl1.MaxId = 18;
            this.tileControl1.Name = "tileControl1";
            this.tileControl1.Size = new System.Drawing.Size(967, 420);
            this.tileControl1.TabIndex = 0;
            this.tileControl1.Text = "tileControl1";
            // 
            // frm_menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(971, 542);
            this.Controls.Add(this.pan_fill);
            this.Controls.Add(this.pan_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_menu";
            this.Text = "frm_menu";
            this.Load += new System.EventHandler(this.frm_menu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pan_top)).EndInit();
            this.pan_top.ResumeLayout(false);
            this.pan_top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_User.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pan_fill)).EndInit();
            this.pan_fill.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pan_top;
        private DevExpress.XtraEditors.PictureEdit pic_User;
        private System.Windows.Forms.Label lbl_HoTen;
        private DevExpress.XtraEditors.LabelControl lbl_ma;
        private DevExpress.XtraEditors.SimpleButton btn_Thoat;
        private DevExpress.XtraEditors.SimpleButton btn_min;
        private DevExpress.XtraEditors.TileGroup tileGroup2;
        private DevExpress.XtraEditors.PanelControl pan_fill;
        private DevExpress.XtraEditors.TileControl tileControl1;
    }
}