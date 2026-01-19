namespace Multi_App_Des_Dev.Pages
{
    partial class PasswordForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PasswordForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            pnl_footer = new System.Windows.Forms.Panel();
            btn_reload = new DevExpress.XtraEditors.SimpleButton();
            btn_save = new DevExpress.XtraEditors.SimpleButton();
            btn_Delete = new DevExpress.XtraEditors.SimpleButton();
            btn_add = new DevExpress.XtraEditors.SimpleButton();
            panel_cat = new System.Windows.Forms.Panel();
            dataGrid = new Bunifu.UI.WinForms.BunifuDataGridView();
            Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            usernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            accountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            passwordDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            webSiteDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            passwordModelBindingSource = new System.Windows.Forms.BindingSource(components);
            pnl_footer.SuspendLayout();
            panel_cat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)passwordModelBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnl_footer
            // 
            pnl_footer.BackColor = System.Drawing.SystemColors.ScrollBar;
            pnl_footer.Controls.Add(btn_reload);
            pnl_footer.Controls.Add(btn_save);
            pnl_footer.Controls.Add(btn_Delete);
            pnl_footer.Controls.Add(btn_add);
            pnl_footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnl_footer.Location = new System.Drawing.Point(0, 522);
            pnl_footer.Name = "pnl_footer";
            pnl_footer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnl_footer.Size = new System.Drawing.Size(952, 64);
            pnl_footer.TabIndex = 5;
            // 
            // btn_reload
            // 
            btn_reload.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_reload.Appearance.Options.UseFont = true;
            btn_reload.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_reload.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_reload.ImageOptions.Image");
            btn_reload.Location = new System.Drawing.Point(513, 10);
            btn_reload.Name = "btn_reload";
            btn_reload.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_reload.Size = new System.Drawing.Size(153, 45);
            btn_reload.TabIndex = 2;
            btn_reload.Text = "تحديث";
            btn_reload.Click += btn_reload_Click;
            // 
            // btn_save
            // 
            btn_save.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_save.Appearance.Options.UseFont = true;
            btn_save.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_save.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_save.ImageOptions.Image");
            btn_save.Location = new System.Drawing.Point(195, 10);
            btn_save.Name = "btn_save";
            btn_save.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_save.Size = new System.Drawing.Size(153, 45);
            btn_save.TabIndex = 0;
            btn_save.Text = "حفظ";
            // 
            // btn_Delete
            // 
            btn_Delete.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_Delete.Appearance.Options.UseFont = true;
            btn_Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_Delete.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_Delete.ImageOptions.Image");
            btn_Delete.Location = new System.Drawing.Point(354, 10);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_Delete.Size = new System.Drawing.Size(153, 45);
            btn_Delete.TabIndex = 0;
            btn_Delete.Text = "حذف الكل";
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
            btn_add.Text = "اضافة ";
            btn_add.Click += btn_add_Click;
            // 
            // panel_cat
            // 
            panel_cat.Controls.Add(dataGrid);
            panel_cat.Controls.Add(pnl_footer);
            panel_cat.Dock = System.Windows.Forms.DockStyle.Fill;
            panel_cat.Location = new System.Drawing.Point(0, 0);
            panel_cat.Name = "panel_cat";
            panel_cat.Size = new System.Drawing.Size(952, 586);
            panel_cat.TabIndex = 1;
            // 
            // dataGrid
            // 
            dataGrid.AllowCustomTheming = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(203, 211, 211);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGrid.AutoGenerateColumns = false;
            dataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.BackgroundColor = System.Drawing.Color.White;
            dataGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 11.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(37, 63, 63);
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGrid.ColumnHeadersHeight = 40;
            dataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Id, usernameDataGridViewTextBoxColumn, accountDataGridViewTextBoxColumn, passwordDataGridViewTextBoxColumn, webSiteDataGridViewTextBoxColumn });
            dataGrid.CurrentTheme.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(203, 211, 211);
            dataGrid.CurrentTheme.AlternatingRowsStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGrid.CurrentTheme.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Black;
            dataGrid.CurrentTheme.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(130, 149, 149);
            dataGrid.CurrentTheme.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.White;
            dataGrid.CurrentTheme.BackColor = System.Drawing.Color.DarkSlateGray;
            dataGrid.CurrentTheme.GridColor = System.Drawing.Color.FromArgb(192, 202, 202);
            dataGrid.CurrentTheme.HeaderStyle.BackColor = System.Drawing.Color.DarkSlateGray;
            dataGrid.CurrentTheme.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.75F, System.Drawing.FontStyle.Bold);
            dataGrid.CurrentTheme.HeaderStyle.ForeColor = System.Drawing.Color.White;
            dataGrid.CurrentTheme.HeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(37, 63, 63);
            dataGrid.CurrentTheme.HeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            dataGrid.CurrentTheme.Name = null;
            dataGrid.CurrentTheme.RowsStyle.BackColor = System.Drawing.Color.FromArgb(213, 219, 219);
            dataGrid.CurrentTheme.RowsStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGrid.CurrentTheme.RowsStyle.ForeColor = System.Drawing.Color.Black;
            dataGrid.CurrentTheme.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(130, 149, 149);
            dataGrid.CurrentTheme.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            dataGrid.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGrid.DataSource = passwordModelBindingSource;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(213, 219, 219);
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(130, 149, 149);
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGrid.DefaultCellStyle = dataGridViewCellStyle6;
            dataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGrid.EnableHeadersVisualStyles = false;
            dataGrid.GridColor = System.Drawing.Color.FromArgb(192, 202, 202);
            dataGrid.HeaderBackColor = System.Drawing.Color.DarkSlateGray;
            dataGrid.HeaderBgColor = System.Drawing.Color.Empty;
            dataGrid.HeaderForeColor = System.Drawing.Color.White;
            dataGrid.Location = new System.Drawing.Point(0, 0);
            dataGrid.Name = "dataGrid";
            dataGrid.RowHeadersVisible = false;
            dataGrid.RowTemplate.Height = 40;
            dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGrid.Size = new System.Drawing.Size(952, 522);
            dataGrid.TabIndex = 6;
            dataGrid.Theme = Bunifu.UI.WinForms.BunifuDataGridView.PresetThemes.DarkSlateGray;
            dataGrid.MouseDown += dataGrid_MouseDown;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // usernameDataGridViewTextBoxColumn
            // 
            usernameDataGridViewTextBoxColumn.DataPropertyName = "Username";
            usernameDataGridViewTextBoxColumn.HeaderText = "اسم المستخدم";
            usernameDataGridViewTextBoxColumn.Name = "usernameDataGridViewTextBoxColumn";
            usernameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // accountDataGridViewTextBoxColumn
            // 
            accountDataGridViewTextBoxColumn.DataPropertyName = "Account";
            accountDataGridViewTextBoxColumn.HeaderText = "الحساب";
            accountDataGridViewTextBoxColumn.Name = "accountDataGridViewTextBoxColumn";
            accountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // passwordDataGridViewTextBoxColumn
            // 
            passwordDataGridViewTextBoxColumn.DataPropertyName = "Password";
            passwordDataGridViewTextBoxColumn.HeaderText = "كلمة المرور";
            passwordDataGridViewTextBoxColumn.Name = "passwordDataGridViewTextBoxColumn";
            passwordDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // webSiteDataGridViewTextBoxColumn
            // 
            webSiteDataGridViewTextBoxColumn.DataPropertyName = "WebSite";
            webSiteDataGridViewTextBoxColumn.HeaderText = "رابط الموقع";
            webSiteDataGridViewTextBoxColumn.Name = "webSiteDataGridViewTextBoxColumn";
            webSiteDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // passwordModelBindingSource
            // 
            passwordModelBindingSource.DataSource = typeof(Model.PasswordModel);
            // 
            // PasswordForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(952, 586);
            Controls.Add(panel_cat);
            Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(5);
            Name = "PasswordForm";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "PasswordForm";
            pnl_footer.ResumeLayout(false);
            panel_cat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)passwordModelBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.Panel pnl_footer;
        private DevExpress.XtraEditors.SimpleButton btn_reload;
        private DevExpress.XtraEditors.SimpleButton btn_Delete;
        private DevExpress.XtraEditors.SimpleButton btn_add;
        public System.Windows.Forms.Panel panel_cat;
        public DevExpress.XtraEditors.SimpleButton btn_save;
        private Bunifu.UI.WinForms.BunifuDataGridView dataGrid;
        private System.Windows.Forms.BindingSource passwordModelBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn webSiteDataGridViewTextBoxColumn;
    }
}