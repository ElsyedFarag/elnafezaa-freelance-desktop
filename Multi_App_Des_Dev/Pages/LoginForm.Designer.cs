namespace Multi_App_Des_Dev.Pages
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties1 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties2 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties3 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties4 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            txt_password = new Bunifu.UI.WinForms.BunifuTextBox();
            btn_login = new DevExpress.XtraEditors.SimpleButton();
            btn_close = new DevExpress.XtraEditors.SimpleButton();
            txt_username = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)txt_username.Properties).BeginInit();
            SuspendLayout();
            // 
            // txt_password
            // 
            txt_password.AcceptsReturn = false;
            txt_password.AcceptsTab = false;
            txt_password.AnimationSpeed = 200;
            txt_password.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            txt_password.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            txt_password.AutoSizeHeight = true;
            txt_password.BackColor = System.Drawing.Color.Transparent;
            txt_password.BackgroundImage = (System.Drawing.Image)resources.GetObject("txt_password.BackgroundImage");
            txt_password.BorderColorActive = System.Drawing.Color.DodgerBlue;
            txt_password.BorderColorDisabled = System.Drawing.Color.FromArgb(204, 204, 204);
            txt_password.BorderColorHover = System.Drawing.Color.FromArgb(105, 181, 255);
            txt_password.BorderColorIdle = System.Drawing.Color.Silver;
            txt_password.BorderRadius = 1;
            txt_password.BorderThickness = 1;
            txt_password.CharacterCase = Bunifu.UI.WinForms.BunifuTextBox.CharacterCases.Normal;
            txt_password.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            txt_password.DefaultFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_password.DefaultText = "";
            txt_password.FillColor = System.Drawing.Color.White;
            txt_password.HideSelection = true;
            txt_password.IconLeft = (System.Drawing.Image)resources.GetObject("txt_password.IconLeft");
            txt_password.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            txt_password.IconPadding = 10;
            txt_password.IconRight = null;
            txt_password.IconRightCursor = System.Windows.Forms.Cursors.IBeam;
            txt_password.Location = new System.Drawing.Point(55, 315);
            txt_password.MaxLength = 32767;
            txt_password.MinimumSize = new System.Drawing.Size(1, 1);
            txt_password.Modified = false;
            txt_password.Multiline = false;
            txt_password.Name = "txt_password";
            stateProperties1.BorderColor = System.Drawing.Color.DodgerBlue;
            stateProperties1.FillColor = System.Drawing.Color.Empty;
            stateProperties1.ForeColor = System.Drawing.Color.Empty;
            stateProperties1.PlaceholderForeColor = System.Drawing.Color.Empty;
            txt_password.OnActiveState = stateProperties1;
            stateProperties2.BorderColor = System.Drawing.Color.FromArgb(204, 204, 204);
            stateProperties2.FillColor = System.Drawing.Color.FromArgb(240, 240, 240);
            stateProperties2.ForeColor = System.Drawing.Color.FromArgb(109, 109, 109);
            stateProperties2.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            txt_password.OnDisabledState = stateProperties2;
            stateProperties3.BorderColor = System.Drawing.Color.FromArgb(105, 181, 255);
            stateProperties3.FillColor = System.Drawing.Color.Empty;
            stateProperties3.ForeColor = System.Drawing.Color.Empty;
            stateProperties3.PlaceholderForeColor = System.Drawing.Color.Empty;
            txt_password.OnHoverState = stateProperties3;
            stateProperties4.BorderColor = System.Drawing.Color.Silver;
            stateProperties4.FillColor = System.Drawing.Color.White;
            stateProperties4.ForeColor = System.Drawing.Color.Empty;
            stateProperties4.PlaceholderForeColor = System.Drawing.Color.Empty;
            txt_password.OnIdleState = stateProperties4;
            txt_password.Padding = new System.Windows.Forms.Padding(3);
            txt_password.PasswordChar = '\0';
            txt_password.PlaceholderForeColor = System.Drawing.Color.Gray;
            txt_password.PlaceholderText = "ادخل كلمة المرور";
            txt_password.ReadOnly = false;
            txt_password.ScrollBars = System.Windows.Forms.ScrollBars.None;
            txt_password.SelectedText = "";
            txt_password.SelectionLength = 0;
            txt_password.SelectionStart = 0;
            txt_password.ShortcutsEnabled = true;
            txt_password.Size = new System.Drawing.Size(306, 44);
            txt_password.Style = Bunifu.UI.WinForms.BunifuTextBox._Style.Bunifu;
            txt_password.TabIndex = 0;
            txt_password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txt_password.TextMarginBottom = 0;
            txt_password.TextMarginLeft = 3;
            txt_password.TextMarginTop = 1;
            txt_password.TextPlaceholder = "ادخل كلمة المرور";
            txt_password.UseSystemPasswordChar = true;
            txt_password.WordWrap = true;
            // 
            // btn_login
            // 
            btn_login.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_login.Appearance.ForeColor = System.Drawing.Color.Gray;
            btn_login.Appearance.Options.UseFont = true;
            btn_login.Appearance.Options.UseForeColor = true;
            btn_login.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_login.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_login.ImageOptions.Image");
            btn_login.Location = new System.Drawing.Point(107, 369);
            btn_login.Name = "btn_login";
            btn_login.Size = new System.Drawing.Size(201, 43);
            btn_login.TabIndex = 1;
            btn_login.Text = "تسجيل الدخول";
            btn_login.Click += btn_login_Click;
            // 
            // btn_close
            // 
            btn_close.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_close.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_close.ImageOptions.Image");
            btn_close.Location = new System.Drawing.Point(365, 7);
            btn_close.Name = "btn_close";
            btn_close.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_close.Size = new System.Drawing.Size(39, 32);
            btn_close.TabIndex = 6;
            btn_close.Click += btn_close_Click;
            // 
            // txt_username
            // 
            txt_username.Cursor = System.Windows.Forms.Cursors.PanSouth;
            txt_username.EditValue = "elsayedfarag@gmail.com";
            txt_username.Location = new System.Drawing.Point(55, 264);
            txt_username.Name = "txt_username";
            txt_username.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_username.Properties.Appearance.ForeColor = System.Drawing.Color.Gray;
            txt_username.Properties.Appearance.Options.UseFont = true;
            txt_username.Properties.Appearance.Options.UseForeColor = true;
            txt_username.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            txt_username.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            txt_username.Size = new System.Drawing.Size(306, 36);
            txt_username.TabIndex = 7;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(408, 441);
            ControlBox = false;
            Controls.Add(txt_username);
            Controls.Add(btn_close);
            Controls.Add(btn_login);
            Controls.Add(txt_password);
            DoubleBuffered = true;
            Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Margin = new System.Windows.Forms.Padding(5);
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)txt_username.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton btn_login;
        public Bunifu.UI.WinForms.BunifuTextBox txt_password;
        private DevExpress.XtraEditors.SimpleButton btn_close;
        private DevExpress.XtraEditors.ComboBoxEdit txt_username;
    }
}