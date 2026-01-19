namespace Multi_App_Des_Dev.Pages
{
    partial class ContactForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContactForm));
            txt_massege = new System.Windows.Forms.TextBox();
            send = new DevExpress.XtraEditors.SimpleButton();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            lbl_send = new System.Windows.Forms.Label();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            lbl_file = new System.Windows.Forms.Label();
            simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txt_massege
            // 
            txt_massege.BackColor = System.Drawing.Color.White;
            txt_massege.Location = new System.Drawing.Point(14, 132);
            txt_massege.Multiline = true;
            txt_massege.Name = "txt_massege";
            txt_massege.Size = new System.Drawing.Size(341, 132);
            txt_massege.TabIndex = 0;
            txt_massege.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // send
            // 
            send.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            send.Appearance.ForeColor = System.Drawing.Color.Gray;
            send.Appearance.Options.UseFont = true;
            send.Appearance.Options.UseForeColor = true;
            send.Cursor = System.Windows.Forms.Cursors.Hand;
            send.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("send.ImageOptions.Image");
            send.Location = new System.Drawing.Point(104, 331);
            send.Name = "send";
            send.Size = new System.Drawing.Size(150, 49);
            send.TabIndex = 1;
            send.Text = "ارسال";
            send.Click += send_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(131, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(114, 87);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lbl_send
            // 
            lbl_send.AutoSize = true;
            lbl_send.BackColor = System.Drawing.Color.Transparent;
            lbl_send.ForeColor = System.Drawing.Color.Red;
            lbl_send.Location = new System.Drawing.Point(230, 102);
            lbl_send.Name = "lbl_send";
            lbl_send.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            lbl_send.Size = new System.Drawing.Size(0, 25);
            lbl_send.TabIndex = 3;
            lbl_send.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl_send.Visible = false;
            // 
            // simpleButton1
            // 
            simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButton1.Appearance.ForeColor = System.Drawing.Color.Gray;
            simpleButton1.Appearance.Options.UseFont = true;
            simpleButton1.Appearance.Options.UseForeColor = true;
            simpleButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            simpleButton1.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("simpleButton1.ImageOptions.SvgImage");
            simpleButton1.Location = new System.Drawing.Point(14, 270);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new System.Drawing.Size(35, 31);
            simpleButton1.TabIndex = 4;
            simpleButton1.Click += simpleButton1_Click;
            // 
            // lbl_file
            // 
            lbl_file.AutoSize = true;
            lbl_file.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
            lbl_file.Location = new System.Drawing.Point(55, 274);
            lbl_file.Name = "lbl_file";
            lbl_file.Size = new System.Drawing.Size(93, 25);
            lbl_file.TabIndex = 5;
            lbl_file.Text = "ارفاق ملف";
            // 
            // simpleButton2
            // 
            simpleButton2.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButton2.Appearance.ForeColor = System.Drawing.Color.Gray;
            simpleButton2.Appearance.Options.UseFont = true;
            simpleButton2.Appearance.Options.UseForeColor = true;
            simpleButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            simpleButton2.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("simpleButton2.ImageOptions.SvgImage");
            simpleButton2.Location = new System.Drawing.Point(319, 274);
            simpleButton2.Name = "simpleButton2";
            simpleButton2.Size = new System.Drawing.Size(36, 27);
            simpleButton2.TabIndex = 6;
            simpleButton2.Visible = false;
            simpleButton2.Click += simpleButton2_Click;
            // 
            // ContactForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            ClientSize = new System.Drawing.Size(367, 405);
            Controls.Add(simpleButton2);
            Controls.Add(lbl_file);
            Controls.Add(simpleButton1);
            Controls.Add(lbl_send);
            Controls.Add(pictureBox1);
            Controls.Add(send);
            Controls.Add(txt_massege);
            Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ContactForm";
            RightToLeftLayout = true;
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton send;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_send;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label lbl_file;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        public System.Windows.Forms.TextBox txt_massege;
    }
}