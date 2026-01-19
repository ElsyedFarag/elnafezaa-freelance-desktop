namespace Multi_App_Des_Dev.Pages
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panel_cat = new CustomPanel();
            flowLayout = new System.Windows.Forms.FlowLayoutPanel();
            pnl_footer = new System.Windows.Forms.Panel();
            panel1 = new System.Windows.Forms.Panel();
            btn_search = new System.Windows.Forms.Button();
            txt_search = new System.Windows.Forms.TextBox();
            btn_ReloadAll = new DevExpress.XtraEditors.SimpleButton();
            btn_Delete = new DevExpress.XtraEditors.SimpleButton();
            btn_add = new DevExpress.XtraEditors.SimpleButton();
            panel_cat.SuspendLayout();
            pnl_footer.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel_cat
            // 
            panel_cat.BackColor = System.Drawing.Color.Transparent;
            panel_cat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            panel_cat.Controls.Add(flowLayout);
            panel_cat.Controls.Add(pnl_footer);
            panel_cat.Dock = System.Windows.Forms.DockStyle.Fill;
            panel_cat.Location = new System.Drawing.Point(0, 0);
            panel_cat.Name = "panel_cat";
            panel_cat.Size = new System.Drawing.Size(952, 586);
            panel_cat.TabIndex = 0;
            // 
            // flowLayout
            // 
            flowLayout.AutoScroll = true;
            flowLayout.BackColor = System.Drawing.Color.Transparent;
            flowLayout.BackgroundImage = (System.Drawing.Image)resources.GetObject("flowLayout.BackgroundImage");
            flowLayout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            flowLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            flowLayout.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flowLayout.Location = new System.Drawing.Point(0, 0);
            flowLayout.Name = "flowLayout";
            flowLayout.Size = new System.Drawing.Size(952, 524);
            flowLayout.TabIndex = 6;
            // 
            // pnl_footer
            // 
            pnl_footer.BackColor = System.Drawing.SystemColors.ScrollBar;
            pnl_footer.Controls.Add(panel1);
            pnl_footer.Controls.Add(btn_ReloadAll);
            pnl_footer.Controls.Add(btn_Delete);
            pnl_footer.Controls.Add(btn_add);
            pnl_footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnl_footer.Location = new System.Drawing.Point(0, 524);
            pnl_footer.Name = "pnl_footer";
            pnl_footer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnl_footer.Size = new System.Drawing.Size(952, 62);
            pnl_footer.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_search);
            panel1.Controls.Add(txt_search);
            panel1.Dock = System.Windows.Forms.DockStyle.Right;
            panel1.Location = new System.Drawing.Point(564, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(388, 62);
            panel1.TabIndex = 1;
            // 
            // btn_search
            // 
            btn_search.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btn_search.BackColor = System.Drawing.Color.Transparent;
            btn_search.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_search.Image = (System.Drawing.Image)resources.GetObject("btn_search.Image");
            btn_search.Location = new System.Drawing.Point(337, 1);
            btn_search.Name = "btn_search";
            btn_search.Size = new System.Drawing.Size(50, 61);
            btn_search.TabIndex = 5;
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // txt_search
            // 
            txt_search.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_search.Location = new System.Drawing.Point(41, 13);
            txt_search.Name = "txt_search";
            txt_search.Size = new System.Drawing.Size(315, 39);
            txt_search.TabIndex = 6;
            txt_search.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_ReloadAll
            // 
            btn_ReloadAll.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_ReloadAll.Appearance.Options.UseFont = true;
            btn_ReloadAll.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_ReloadAll.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_ReloadAll.ImageOptions.Image");
            btn_ReloadAll.Location = new System.Drawing.Point(357, 10);
            btn_ReloadAll.Name = "btn_ReloadAll";
            btn_ReloadAll.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_ReloadAll.Size = new System.Drawing.Size(201, 45);
            btn_ReloadAll.TabIndex = 0;
            btn_ReloadAll.Text = "تحديث";
            btn_ReloadAll.Click += btn_ReloadAll_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_Delete.Appearance.Options.UseFont = true;
            btn_Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_Delete.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_Delete.ImageOptions.Image");
            btn_Delete.Location = new System.Drawing.Point(195, 10);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_Delete.Size = new System.Drawing.Size(156, 45);
            btn_Delete.TabIndex = 0;
            btn_Delete.Text = "حذف";
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_add
            // 
            btn_add.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_add.Appearance.Options.UseFont = true;
            btn_add.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_add.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_add.ImageOptions.Image");
            btn_add.Location = new System.Drawing.Point(36, 10);
            btn_add.Name = "btn_add";
            btn_add.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_add.Size = new System.Drawing.Size(153, 45);
            btn_add.TabIndex = 0;
            btn_add.Text = "اضافة موقع";
            btn_add.Click += btn_add_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(952, 586);
            Controls.Add(panel_cat);
            Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(5);
            Name = "MainForm";
            Text = "MainForm";
            panel_cat.ResumeLayout(false);
            pnl_footer.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        public CustomPanel panel_cat;
        private System.Windows.Forms.Panel pnl_footer;
        private DevExpress.XtraEditors.SimpleButton btn_ReloadAll;
        private DevExpress.XtraEditors.SimpleButton btn_Delete;
        private DevExpress.XtraEditors.SimpleButton btn_add;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_search;
        public System.Windows.Forms.FlowLayoutPanel flowLayout;
        private System.Windows.Forms.TextBox txt_search;
    }
}