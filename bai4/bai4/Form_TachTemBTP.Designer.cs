
namespace bai4
{
    partial class Form_TachTemBTP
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
            DevExpress.XtraPrinting.BarCode.QRCodeGenerator qrCodeGenerator1 = new DevExpress.XtraPrinting.BarCode.QRCodeGenerator();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_TachTemBTP));
            this.BarcodeBTP = new DevExpress.XtraEditors.BarCodeControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.txt_lsx = new DevExpress.XtraEditors.TextEdit();
            this.txt_loai = new DevExpress.XtraEditors.TextEdit();
            this.txt_mahang = new DevExpress.XtraEditors.TextEdit();
            this.txt_size = new DevExpress.XtraEditors.TextEdit();
            this.txt_mua = new DevExpress.XtraEditors.TextEdit();
            this.spinEdit_slconlai = new DevExpress.XtraEditors.SpinEdit();
            this.spinEdit_slxuat = new DevExpress.XtraEditors.SpinEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txt_lsx.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_loai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_mahang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_size.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_mua.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEdit_slconlai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEdit_slxuat.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // BarcodeBTP
            // 
            this.BarcodeBTP.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BarcodeBTP.Appearance.Options.UseFont = true;
            this.BarcodeBTP.HorizontalAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.BarcodeBTP.HorizontalTextAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.BarcodeBTP.Location = new System.Drawing.Point(35, 12);
            this.BarcodeBTP.Name = "BarcodeBTP";
            this.BarcodeBTP.Padding = new System.Windows.Forms.Padding(10, 2, 10, 0);
            this.BarcodeBTP.Size = new System.Drawing.Size(684, 142);
            qrCodeGenerator1.Version = DevExpress.XtraPrinting.BarCode.QRCodeVersion.Version1;
            this.BarcodeBTP.Symbology = qrCodeGenerator1;
            this.BarcodeBTP.TabIndex = 0;
            this.BarcodeBTP.Text = "BTP0808000003";
            this.BarcodeBTP.VerticalAlignment = DevExpress.Utils.VertAlignment.Center;
            this.BarcodeBTP.VerticalTextAlignment = DevExpress.Utils.VertAlignment.Center;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(35, 174);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(38, 19);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "LSX:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(35, 227);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(87, 19);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "MÃ HÀNG:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(35, 282);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(114, 19);
            this.labelControl3.TabIndex = 3;
            this.labelControl3.Text = "CHỦNG LOẠI:";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(35, 342);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(98, 19);
            this.labelControl4.TabIndex = 4;
            this.labelControl4.Text = "SL CÒN LẠI:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(400, 227);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(42, 19);
            this.labelControl5.TabIndex = 5;
            this.labelControl5.Text = "SIZE:";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(397, 282);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(45, 19);
            this.labelControl6.TabIndex = 6;
            this.labelControl6.Text = "MÙA:";
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(397, 342);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(73, 19);
            this.labelControl7.TabIndex = 7;
            this.labelControl7.Text = "SL XUẤT:";
            // 
            // txt_lsx
            // 
            this.txt_lsx.EditValue = "SADA";
            this.txt_lsx.Enabled = false;
            this.txt_lsx.Location = new System.Drawing.Point(88, 171);
            this.txt_lsx.Name = "txt_lsx";
            this.txt_lsx.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_lsx.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_lsx.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.txt_lsx.Properties.Appearance.Options.UseBackColor = true;
            this.txt_lsx.Properties.Appearance.Options.UseFont = true;
            this.txt_lsx.Properties.Appearance.Options.UseForeColor = true;
            this.txt_lsx.Size = new System.Drawing.Size(631, 26);
            this.txt_lsx.TabIndex = 8;
            // 
            // txt_loai
            // 
            this.txt_loai.EditValue = "SADA";
            this.txt_loai.Enabled = false;
            this.txt_loai.Location = new System.Drawing.Point(155, 279);
            this.txt_loai.Name = "txt_loai";
            this.txt_loai.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_loai.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_loai.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.txt_loai.Properties.Appearance.Options.UseBackColor = true;
            this.txt_loai.Properties.Appearance.Options.UseFont = true;
            this.txt_loai.Properties.Appearance.Options.UseForeColor = true;
            this.txt_loai.Size = new System.Drawing.Size(224, 26);
            this.txt_loai.TabIndex = 9;
            // 
            // txt_mahang
            // 
            this.txt_mahang.EditValue = "SADA";
            this.txt_mahang.Enabled = false;
            this.txt_mahang.Location = new System.Drawing.Point(155, 224);
            this.txt_mahang.Name = "txt_mahang";
            this.txt_mahang.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_mahang.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mahang.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.txt_mahang.Properties.Appearance.Options.UseBackColor = true;
            this.txt_mahang.Properties.Appearance.Options.UseFont = true;
            this.txt_mahang.Properties.Appearance.Options.UseForeColor = true;
            this.txt_mahang.Size = new System.Drawing.Size(224, 26);
            this.txt_mahang.TabIndex = 10;
            // 
            // txt_size
            // 
            this.txt_size.EditValue = "SADA";
            this.txt_size.Enabled = false;
            this.txt_size.Location = new System.Drawing.Point(495, 224);
            this.txt_size.Name = "txt_size";
            this.txt_size.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_size.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_size.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.txt_size.Properties.Appearance.Options.UseBackColor = true;
            this.txt_size.Properties.Appearance.Options.UseFont = true;
            this.txt_size.Properties.Appearance.Options.UseForeColor = true;
            this.txt_size.Size = new System.Drawing.Size(224, 26);
            this.txt_size.TabIndex = 11;
            // 
            // txt_mua
            // 
            this.txt_mua.EditValue = "SADA";
            this.txt_mua.Enabled = false;
            this.txt_mua.Location = new System.Drawing.Point(495, 279);
            this.txt_mua.Name = "txt_mua";
            this.txt_mua.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_mua.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mua.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.txt_mua.Properties.Appearance.Options.UseBackColor = true;
            this.txt_mua.Properties.Appearance.Options.UseFont = true;
            this.txt_mua.Properties.Appearance.Options.UseForeColor = true;
            this.txt_mua.Size = new System.Drawing.Size(224, 26);
            this.txt_mua.TabIndex = 12;
            // 
            // spinEdit_slconlai
            // 
            this.spinEdit_slconlai.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEdit_slconlai.Enabled = false;
            this.spinEdit_slconlai.Location = new System.Drawing.Point(155, 339);
            this.spinEdit_slconlai.Name = "spinEdit_slconlai";
            this.spinEdit_slconlai.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.spinEdit_slconlai.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEdit_slconlai.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.spinEdit_slconlai.Properties.Appearance.Options.UseBackColor = true;
            this.spinEdit_slconlai.Properties.Appearance.Options.UseFont = true;
            this.spinEdit_slconlai.Properties.Appearance.Options.UseForeColor = true;
            this.spinEdit_slconlai.Properties.Appearance.Options.UseTextOptions = true;
            this.spinEdit_slconlai.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.spinEdit_slconlai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEdit_slconlai.Size = new System.Drawing.Size(224, 26);
            this.spinEdit_slconlai.TabIndex = 13;
            // 
            // spinEdit_slxuat
            // 
            this.spinEdit_slxuat.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEdit_slxuat.Location = new System.Drawing.Point(495, 339);
            this.spinEdit_slxuat.Name = "spinEdit_slxuat";
            this.spinEdit_slxuat.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.spinEdit_slxuat.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEdit_slxuat.Properties.Appearance.Options.UseBackColor = true;
            this.spinEdit_slxuat.Properties.Appearance.Options.UseFont = true;
            this.spinEdit_slxuat.Properties.Appearance.Options.UseTextOptions = true;
            this.spinEdit_slxuat.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.spinEdit_slxuat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEdit_slxuat.Properties.IsFloatValue = false;
            this.spinEdit_slxuat.Properties.Mask.EditMask = "n0";
            this.spinEdit_slxuat.Size = new System.Drawing.Size(224, 26);
            this.spinEdit_slxuat.TabIndex = 14;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.simpleButton1.Location = new System.Drawing.Point(35, 395);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(684, 44);
            this.simpleButton1.TabIndex = 15;
            this.simpleButton1.Text = "Xác nhận";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // Form_TachTemBTP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 465);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.spinEdit_slxuat);
            this.Controls.Add(this.spinEdit_slconlai);
            this.Controls.Add(this.txt_mua);
            this.Controls.Add(this.txt_size);
            this.Controls.Add(this.txt_mahang);
            this.Controls.Add(this.txt_loai);
            this.Controls.Add(this.txt_lsx);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.BarcodeBTP);
            this.Name = "Form_TachTemBTP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "XÁC NHẬN BTP GIA CÔNG";
            this.Load += new System.EventHandler(this.Form_TachTemBTP_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txt_lsx.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_loai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_mahang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_size.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_mua.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEdit_slconlai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEdit_slxuat.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.BarCodeControl BarcodeBTP;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit txt_lsx;
        private DevExpress.XtraEditors.TextEdit txt_loai;
        private DevExpress.XtraEditors.TextEdit txt_mahang;
        private DevExpress.XtraEditors.TextEdit txt_size;
        private DevExpress.XtraEditors.TextEdit txt_mua;
        private DevExpress.XtraEditors.SpinEdit spinEdit_slconlai;
        private DevExpress.XtraEditors.SpinEdit spinEdit_slxuat;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}