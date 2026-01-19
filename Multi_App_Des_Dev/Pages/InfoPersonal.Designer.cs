namespace Multi_App_Des_Dev.Pages
{
    partial class InfoPersonal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoPersonal));
            pnl_info = new System.Windows.Forms.Panel();
            panel1 = new System.Windows.Forms.Panel();
            pictureBox4 = new System.Windows.Forms.PictureBox();
            grp_box = new System.Windows.Forms.GroupBox();
            panel2 = new System.Windows.Forms.Panel();
            btn_del = new DevExpress.XtraEditors.SimpleButton();
            btn_upload = new DevExpress.XtraEditors.SimpleButton();
            upload_image = new System.Windows.Forms.PictureBox();
            btn_save = new DevExpress.XtraEditors.SimpleButton();
            txt_pass = new System.Windows.Forms.TextBox();
            txt_email = new System.Windows.Forms.TextBox();
            txt_name = new System.Windows.Forms.TextBox();
            pnl_info.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            grp_box.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)upload_image).BeginInit();
            SuspendLayout();
            // 
            // pnl_info
            // 
            pnl_info.Controls.Add(panel1);
            pnl_info.Controls.Add(grp_box);
            pnl_info.Dock = System.Windows.Forms.DockStyle.Fill;
            pnl_info.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            pnl_info.Location = new System.Drawing.Point(0, 0);
            pnl_info.Name = "pnl_info";
            pnl_info.Size = new System.Drawing.Size(1044, 512);
            pnl_info.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox4);
            panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            panel1.Location = new System.Drawing.Point(0, 467);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1044, 45);
            panel1.TabIndex = 12;
            // 
            // pictureBox4
            // 
            pictureBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            pictureBox4.BackColor = System.Drawing.Color.Transparent;
            pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            pictureBox4.Image = (System.Drawing.Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new System.Drawing.Point(3, 5);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new System.Drawing.Size(37, 35);
            pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 14;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click_1;
            // 
            // grp_box
            // 
            grp_box.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grp_box.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            grp_box.Controls.Add(panel2);
            grp_box.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            grp_box.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            grp_box.ForeColor = System.Drawing.Color.Silver;
            grp_box.Location = new System.Drawing.Point(59, 77);
            grp_box.Name = "grp_box";
            grp_box.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            grp_box.Size = new System.Drawing.Size(901, 362);
            grp_box.TabIndex = 11;
            grp_box.TabStop = false;
            grp_box.Text = "المعلومات الشخصية";
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_del);
            panel2.Controls.Add(btn_upload);
            panel2.Controls.Add(upload_image);
            panel2.Controls.Add(btn_save);
            panel2.Controls.Add(txt_pass);
            panel2.Controls.Add(txt_email);
            panel2.Controls.Add(txt_name);
            panel2.Dock = System.Windows.Forms.DockStyle.Right;
            panel2.Location = new System.Drawing.Point(3, 26);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(895, 333);
            panel2.TabIndex = 0;
            // 
            // btn_del
            // 
            btn_del.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_del.Appearance.Options.UseFont = true;
            btn_del.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_del.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_del.ImageOptions.Image");
            btn_del.Location = new System.Drawing.Point(69, 211);
            btn_del.Name = "btn_del";
            btn_del.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_del.Size = new System.Drawing.Size(38, 36);
            btn_del.TabIndex = 16;
            btn_del.Click += btn_del_Click_1;
            // 
            // btn_upload
            // 
            btn_upload.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_upload.Appearance.Options.UseFont = true;
            btn_upload.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_upload.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btn_upload.ImageOptions.SvgImage");
            btn_upload.Location = new System.Drawing.Point(120, 211);
            btn_upload.Name = "btn_upload";
            btn_upload.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_upload.Size = new System.Drawing.Size(114, 36);
            btn_upload.TabIndex = 15;
            btn_upload.Text = "رفع صورة";
            btn_upload.Click += btn_upload_Click_1;
            // 
            // upload_image
            // 
            upload_image.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            upload_image.Image = (System.Drawing.Image)resources.GetObject("upload_image.Image");
            upload_image.Location = new System.Drawing.Point(68, 49);
            upload_image.Name = "upload_image";
            upload_image.Size = new System.Drawing.Size(166, 156);
            upload_image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            upload_image.TabIndex = 14;
            upload_image.TabStop = false;
            // 
            // btn_save
            // 
            btn_save.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_save.Appearance.Options.UseFont = true;
            btn_save.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_save.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_save.ImageOptions.Image");
            btn_save.Location = new System.Drawing.Point(375, 234);
            btn_save.Name = "btn_save";
            btn_save.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_save.Size = new System.Drawing.Size(335, 49);
            btn_save.TabIndex = 13;
            btn_save.Text = "حفظ التغيرات";
            btn_save.Click += btn_save_Click_1;
            // 
            // txt_pass
            // 
            txt_pass.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_pass.ForeColor = System.Drawing.Color.Gray;
            txt_pass.Location = new System.Drawing.Point(375, 162);
            txt_pass.Multiline = true;
            txt_pass.Name = "txt_pass";
            txt_pass.Size = new System.Drawing.Size(335, 47);
            txt_pass.TabIndex = 10;
            txt_pass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_email
            // 
            txt_email.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_email.ForeColor = System.Drawing.Color.Gray;
            txt_email.Location = new System.Drawing.Point(375, 49);
            txt_email.Multiline = true;
            txt_email.Name = "txt_email";
            txt_email.ReadOnly = true;
            txt_email.Size = new System.Drawing.Size(335, 47);
            txt_email.TabIndex = 11;
            txt_email.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_name
            // 
            txt_name.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_name.ForeColor = System.Drawing.Color.Gray;
            txt_name.Location = new System.Drawing.Point(375, 106);
            txt_name.Multiline = true;
            txt_name.Name = "txt_name";
            txt_name.Size = new System.Drawing.Size(335, 47);
            txt_name.TabIndex = 12;
            txt_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // InfoPersonal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1044, 512);
            Controls.Add(pnl_info);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "InfoPersonal";
            ShowIcon = false;
            pnl_info.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            grp_box.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)upload_image).EndInit();
            ResumeLayout(false);
        }

        #endregion
        public System.Windows.Forms.GroupBox grp_box;
        public System.Windows.Forms.Panel pnl_info;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Panel panel2;
        private DevExpress.XtraEditors.SimpleButton btn_del;
        public DevExpress.XtraEditors.SimpleButton btn_upload;
        public System.Windows.Forms.PictureBox upload_image;
        private DevExpress.XtraEditors.SimpleButton btn_save;
        public System.Windows.Forms.TextBox txt_pass;
        public System.Windows.Forms.TextBox txt_email;
        public System.Windows.Forms.TextBox txt_name;
    }
}