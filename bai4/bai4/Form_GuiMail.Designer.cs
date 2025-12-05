
namespace bai4
{
    partial class Form_GuiMail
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
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txt_NguoiNhan = new DevExpress.XtraEditors.TextEdit();
            this.txt_TieuDe = new DevExpress.XtraEditors.TextEdit();
            this.txt_NoiDung = new System.Windows.Forms.RichTextBox();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txt_FileGui = new DevExpress.XtraEditors.TextEdit();
            this.btn_Gui = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txt_NguoiNhan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TieuDe.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_FileGui.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(33, 35);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(90, 21);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Người nhận:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(33, 101);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(62, 21);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Tiêu đề:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.Location = new System.Drawing.Point(33, 177);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(71, 21);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Nội dung:";
            // 
            // txt_NguoiNhan
            // 
            this.txt_NguoiNhan.EditValue = "";
            this.txt_NguoiNhan.Location = new System.Drawing.Point(129, 36);
            this.txt_NguoiNhan.Name = "txt_NguoiNhan";
            this.txt_NguoiNhan.Size = new System.Drawing.Size(270, 22);
            this.txt_NguoiNhan.TabIndex = 3;
            // 
            // txt_TieuDe
            // 
            this.txt_TieuDe.EditValue = "Gửi file Excel sheet đã chọn";
            this.txt_TieuDe.Location = new System.Drawing.Point(129, 102);
            this.txt_TieuDe.Name = "txt_TieuDe";
            this.txt_TieuDe.Size = new System.Drawing.Size(270, 22);
            this.txt_TieuDe.TabIndex = 4;
            // 
            // txt_NoiDung
            // 
            this.txt_NoiDung.Location = new System.Drawing.Point(129, 178);
            this.txt_NoiDung.Name = "txt_NoiDung";
            this.txt_NoiDung.Size = new System.Drawing.Size(270, 110);
            this.txt_NoiDung.TabIndex = 5;
            this.txt_NoiDung.Text = "";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Appearance.Options.UseForeColor = true;
            this.labelControl4.Location = new System.Drawing.Point(33, 334);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(60, 21);
            this.labelControl4.TabIndex = 6;
            this.labelControl4.Text = "File gửi:";
            // 
            // txt_FileGui
            // 
            this.txt_FileGui.Enabled = false;
            this.txt_FileGui.Location = new System.Drawing.Point(129, 335);
            this.txt_FileGui.Name = "txt_FileGui";
            this.txt_FileGui.Size = new System.Drawing.Size(270, 22);
            this.txt_FileGui.TabIndex = 7;
            // 
            // btn_Gui
            // 
            this.btn_Gui.Location = new System.Drawing.Point(305, 403);
            this.btn_Gui.Name = "btn_Gui";
            this.btn_Gui.Size = new System.Drawing.Size(94, 29);
            this.btn_Gui.TabIndex = 8;
            this.btn_Gui.Text = "Gửi";
            this.btn_Gui.Click += new System.EventHandler(this.btn_Gui_Click);
            // 
            // Form_GuiMail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(474, 474);
            this.Controls.Add(this.btn_Gui);
            this.Controls.Add(this.txt_FileGui);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.txt_NoiDung);
            this.Controls.Add(this.txt_TieuDe);
            this.Controls.Add(this.txt_NguoiNhan);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Name = "Form_GuiMail";
            this.Text = "Gửi mail";
            this.Load += new System.EventHandler(this.Form_GuiMail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txt_NguoiNhan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TieuDe.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_FileGui.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txt_NguoiNhan;
        private DevExpress.XtraEditors.TextEdit txt_TieuDe;
        private System.Windows.Forms.RichTextBox txt_NoiDung;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit txt_FileGui;
        private DevExpress.XtraEditors.SimpleButton btn_Gui;
    }
}