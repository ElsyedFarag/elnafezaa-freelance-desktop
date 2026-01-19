namespace Multi_App_Des_Dev.Pages
{
    partial class UserForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserForm));
            panel_container = new System.Windows.Forms.Panel();
            dataGUser = new Bunifu.UI.WinForms.BunifuDataGridView();
            userBindingSource = new System.Windows.Forms.BindingSource(components);
            pnl_footer = new System.Windows.Forms.Panel();
            btn_ReloadAll = new DevExpress.XtraEditors.SimpleButton();
            btn_add = new DevExpress.XtraEditors.SimpleButton();
            fullNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            userNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            passwordDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            roleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            UserActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            panel_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGUser).BeginInit();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).BeginInit();
            pnl_footer.SuspendLayout();
            SuspendLayout();
            // 
            // panel_container
            // 
            panel_container.Controls.Add(dataGUser);
            panel_container.Controls.Add(pnl_footer);
            panel_container.Dock = System.Windows.Forms.DockStyle.Fill;
            panel_container.Location = new System.Drawing.Point(0, 0);
            panel_container.Name = "panel_container";
            panel_container.Size = new System.Drawing.Size(1227, 516);
            panel_container.TabIndex = 0;
            // 
            // dataGUser
            // 
            dataGUser.AllowCustomTheming = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 251, 255);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGUser.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGUser.AutoGenerateColumns = false;
            dataGUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGUser.BackgroundColor = System.Drawing.Color.White;
            dataGUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGUser.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGUser.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(24, 115, 204);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGUser.ColumnHeadersHeight = 40;
            dataGUser.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { fullNameDataGridViewTextBoxColumn, userNameDataGridViewTextBoxColumn, passwordDataGridViewTextBoxColumn, roleDataGridViewTextBoxColumn, Id, UserActive });
            dataGUser.CurrentTheme.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(248, 251, 255);
            dataGUser.CurrentTheme.AlternatingRowsStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGUser.CurrentTheme.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Black;
            dataGUser.CurrentTheme.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 232, 255);
            dataGUser.CurrentTheme.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            dataGUser.CurrentTheme.BackColor = System.Drawing.Color.White;
            dataGUser.CurrentTheme.GridColor = System.Drawing.Color.FromArgb(221, 238, 255);
            dataGUser.CurrentTheme.HeaderStyle.BackColor = System.Drawing.Color.DodgerBlue;
            dataGUser.CurrentTheme.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.75F, System.Drawing.FontStyle.Bold);
            dataGUser.CurrentTheme.HeaderStyle.ForeColor = System.Drawing.Color.White;
            dataGUser.CurrentTheme.HeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 115, 204);
            dataGUser.CurrentTheme.HeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            dataGUser.CurrentTheme.Name = null;
            dataGUser.CurrentTheme.RowsStyle.BackColor = System.Drawing.Color.White;
            dataGUser.CurrentTheme.RowsStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGUser.CurrentTheme.RowsStyle.ForeColor = System.Drawing.Color.Black;
            dataGUser.CurrentTheme.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 232, 255);
            dataGUser.CurrentTheme.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            dataGUser.DataSource = userBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(210, 232, 255);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGUser.DefaultCellStyle = dataGridViewCellStyle3;
            dataGUser.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGUser.EnableHeadersVisualStyles = false;
            dataGUser.GridColor = System.Drawing.Color.FromArgb(221, 238, 255);
            dataGUser.HeaderBackColor = System.Drawing.Color.DodgerBlue;
            dataGUser.HeaderBgColor = System.Drawing.Color.Empty;
            dataGUser.HeaderForeColor = System.Drawing.Color.White;
            dataGUser.Location = new System.Drawing.Point(0, 0);
            dataGUser.Name = "dataGUser";
            dataGUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            dataGUser.RowHeadersVisible = false;
            dataGUser.RowTemplate.Height = 40;
            dataGUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGUser.Size = new System.Drawing.Size(1227, 455);
            dataGUser.TabIndex = 11;
            dataGUser.Theme = Bunifu.UI.WinForms.BunifuDataGridView.PresetThemes.Light;
            dataGUser.MouseDown += dataGUser_MouseDown;
            // 
            // userBindingSource
            // 
            userBindingSource.DataSource = typeof(Model.User);
            // 
            // pnl_footer
            // 
            pnl_footer.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            pnl_footer.Controls.Add(btn_ReloadAll);
            pnl_footer.Controls.Add(btn_add);
            pnl_footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnl_footer.Location = new System.Drawing.Point(0, 455);
            pnl_footer.Name = "pnl_footer";
            pnl_footer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnl_footer.Size = new System.Drawing.Size(1227, 61);
            pnl_footer.TabIndex = 10;
            // 
            // btn_ReloadAll
            // 
            btn_ReloadAll.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_ReloadAll.Appearance.Options.UseFont = true;
            btn_ReloadAll.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_ReloadAll.ImageOptions.Image");
            btn_ReloadAll.Location = new System.Drawing.Point(190, 10);
            btn_ReloadAll.Name = "btn_ReloadAll";
            btn_ReloadAll.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_ReloadAll.Size = new System.Drawing.Size(164, 45);
            btn_ReloadAll.TabIndex = 0;
            btn_ReloadAll.Text = "تحديث";
            // 
            // btn_add
            // 
            btn_add.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_add.Appearance.Options.UseFont = true;
            btn_add.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_add.ImageOptions.Image");
            btn_add.Location = new System.Drawing.Point(26, 10);
            btn_add.Name = "btn_add";
            btn_add.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_add.Size = new System.Drawing.Size(158, 45);
            btn_add.TabIndex = 0;
            btn_add.Text = "اضافة مستخدم";
            btn_add.Click += btn_add_Click;
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            fullNameDataGridViewTextBoxColumn.DataPropertyName = "FullName";
            fullNameDataGridViewTextBoxColumn.HeaderText = "الاسم";
            fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            fullNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // userNameDataGridViewTextBoxColumn
            // 
            userNameDataGridViewTextBoxColumn.DataPropertyName = "UserName";
            userNameDataGridViewTextBoxColumn.HeaderText = "البريد الالكترونى";
            userNameDataGridViewTextBoxColumn.Name = "userNameDataGridViewTextBoxColumn";
            userNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // passwordDataGridViewTextBoxColumn
            // 
            passwordDataGridViewTextBoxColumn.DataPropertyName = "Password";
            passwordDataGridViewTextBoxColumn.HeaderText = "كلمة المرور";
            passwordDataGridViewTextBoxColumn.Name = "passwordDataGridViewTextBoxColumn";
            passwordDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // roleDataGridViewTextBoxColumn
            // 
            roleDataGridViewTextBoxColumn.DataPropertyName = "Role";
            roleDataGridViewTextBoxColumn.HeaderText = "الدور";
            roleDataGridViewTextBoxColumn.Name = "roleDataGridViewTextBoxColumn";
            roleDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.Visible = false;
            // 
            // UserActive
            // 
            UserActive.DataPropertyName = "UserActive";
            UserActive.HeaderText = "الحالة";
            UserActive.Name = "UserActive";
            UserActive.ReadOnly = true;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1227, 516);
            Controls.Add(panel_container);
            Cursor = System.Windows.Forms.Cursors.Hand;
            Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(5);
            Name = "UserForm";
            Text = "UserForm";
            panel_container.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGUser).EndInit();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).EndInit();
            pnl_footer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public System.Windows.Forms.Panel panel_container;
        private System.Windows.Forms.Panel pnl_footer;
        private DevExpress.XtraEditors.SimpleButton btn_ReloadAll;
        private DevExpress.XtraEditors.SimpleButton btn_add;
        private Bunifu.UI.WinForms.BunifuDataGridView dataGUser;
        private System.Windows.Forms.BindingSource userBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn userNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewCheckBoxColumn UserActive;
    }
}