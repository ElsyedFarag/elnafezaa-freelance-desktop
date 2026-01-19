namespace Multi_App_Des_Dev.Pages
{
    partial class BrowesForm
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
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties1 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties2 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties3 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties4 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BrowesForm));
            panel1 = new System.Windows.Forms.Panel();
            panel2 = new System.Windows.Forms.Panel();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            txt_url = new Bunifu.UI.WinForms.BunifuTextBox();
            panel4 = new System.Windows.Forms.Panel();
            btn_forward = new DevExpress.XtraEditors.SimpleButton();
            translate = new DevExpress.XtraEditors.SimpleButton();
            btn_back = new DevExpress.XtraEditors.SimpleButton();
            simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1194, 583);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            panel2.Controls.Add(simpleButton2);
            panel2.Controls.Add(simpleButton1);
            panel2.Controls.Add(txt_url);
            panel2.Controls.Add(panel4);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Location = new System.Drawing.Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(1194, 52);
            panel2.TabIndex = 2;
            // 
            // simpleButton1
            // 
            simpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            simpleButton1.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("simpleButton1.ImageOptions.Image");
            simpleButton1.Location = new System.Drawing.Point(871, 8);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            simpleButton1.Size = new System.Drawing.Size(38, 34);
            simpleButton1.TabIndex = 5;
            // 
            // txt_url
            // 
            txt_url.AcceptsReturn = false;
            txt_url.AcceptsTab = false;
            txt_url.AnimationSpeed = 200;
            txt_url.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            txt_url.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            txt_url.AutoSizeHeight = true;
            txt_url.BackColor = System.Drawing.Color.Transparent;
            txt_url.BackgroundImage = (System.Drawing.Image)resources.GetObject("txt_url.BackgroundImage");
            txt_url.BorderColorActive = System.Drawing.Color.Gray;
            txt_url.BorderColorDisabled = System.Drawing.Color.FromArgb(204, 204, 204);
            txt_url.BorderColorHover = System.Drawing.Color.Gray;
            txt_url.BorderColorIdle = System.Drawing.Color.Transparent;
            txt_url.BorderRadius = 20;
            txt_url.BorderThickness = 1;
            txt_url.CharacterCase = Bunifu.UI.WinForms.BunifuTextBox.CharacterCases.Normal;
            txt_url.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            txt_url.DefaultFont = new System.Drawing.Font("Segoe UI", 9.25F);
            txt_url.DefaultText = "";
            txt_url.FillColor = System.Drawing.Color.FromArgb(192, 192, 255);
            txt_url.HideSelection = true;
            txt_url.IconLeft = null;
            txt_url.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            txt_url.IconPadding = 10;
            txt_url.IconRight = null;
            txt_url.IconRightCursor = System.Windows.Forms.Cursors.IBeam;
            txt_url.Location = new System.Drawing.Point(179, 8);
            txt_url.MaxLength = 32767;
            txt_url.MinimumSize = new System.Drawing.Size(1, 1);
            txt_url.Modified = false;
            txt_url.Multiline = false;
            txt_url.Name = "txt_url";
            stateProperties1.BorderColor = System.Drawing.Color.Gray;
            stateProperties1.FillColor = System.Drawing.Color.Empty;
            stateProperties1.ForeColor = System.Drawing.Color.Empty;
            stateProperties1.PlaceholderForeColor = System.Drawing.Color.Empty;
            txt_url.OnActiveState = stateProperties1;
            stateProperties2.BorderColor = System.Drawing.Color.FromArgb(204, 204, 204);
            stateProperties2.FillColor = System.Drawing.Color.FromArgb(240, 240, 240);
            stateProperties2.ForeColor = System.Drawing.Color.FromArgb(109, 109, 109);
            stateProperties2.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            txt_url.OnDisabledState = stateProperties2;
            stateProperties3.BorderColor = System.Drawing.Color.Gray;
            stateProperties3.FillColor = System.Drawing.Color.Empty;
            stateProperties3.ForeColor = System.Drawing.Color.Empty;
            stateProperties3.PlaceholderForeColor = System.Drawing.Color.Empty;
            txt_url.OnHoverState = stateProperties3;
            stateProperties4.BorderColor = System.Drawing.Color.Transparent;
            stateProperties4.FillColor = System.Drawing.Color.FromArgb(192, 192, 255);
            stateProperties4.ForeColor = System.Drawing.Color.Empty;
            stateProperties4.PlaceholderForeColor = System.Drawing.Color.Empty;
            txt_url.OnIdleState = stateProperties4;
            txt_url.Padding = new System.Windows.Forms.Padding(3);
            txt_url.PasswordChar = '\0';
            txt_url.PlaceholderForeColor = System.Drawing.Color.Silver;
            txt_url.PlaceholderText = "https://www.example.com";
            txt_url.ReadOnly = false;
            txt_url.ScrollBars = System.Windows.Forms.ScrollBars.None;
            txt_url.SelectedText = "";
            txt_url.SelectionLength = 0;
            txt_url.SelectionStart = 0;
            txt_url.ShortcutsEnabled = true;
            txt_url.Size = new System.Drawing.Size(605, 39);
            txt_url.Style = Bunifu.UI.WinForms.BunifuTextBox._Style.Bunifu;
            txt_url.TabIndex = 4;
            txt_url.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            txt_url.TextMarginBottom = 0;
            txt_url.TextMarginLeft = 3;
            txt_url.TextMarginTop = 1;
            txt_url.TextPlaceholder = "https://www.example.com";
            txt_url.UseSystemPasswordChar = false;
            txt_url.WordWrap = true;
            // 
            // panel4
            // 
            panel4.Controls.Add(btn_forward);
            panel4.Controls.Add(translate);
            panel4.Controls.Add(btn_back);
            panel4.Dock = System.Windows.Forms.DockStyle.Right;
            panel4.Location = new System.Drawing.Point(993, 0);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(201, 52);
            panel4.TabIndex = 3;
            // 
            // btn_forward
            // 
            btn_forward.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btn_forward.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_forward.ImageOptions.Image");
            btn_forward.Location = new System.Drawing.Point(148, 10);
            btn_forward.Name = "btn_forward";
            btn_forward.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_forward.Size = new System.Drawing.Size(35, 34);
            btn_forward.TabIndex = 2;
            // 
            // translate
            // 
            translate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            translate.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("translate.ImageOptions.Image");
            translate.Location = new System.Drawing.Point(3, 9);
            translate.Name = "translate";
            translate.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            translate.Size = new System.Drawing.Size(38, 34);
            translate.TabIndex = 3;
            // 
            // btn_back
            // 
            btn_back.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btn_back.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_back.ImageOptions.Image");
            btn_back.Location = new System.Drawing.Point(105, 10);
            btn_back.Name = "btn_back";
            btn_back.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_back.Size = new System.Drawing.Size(38, 34);
            btn_back.TabIndex = 3;
            // 
            // simpleButton2
            // 
            simpleButton2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            simpleButton2.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("simpleButton2.ImageOptions.Image");
            simpleButton2.Location = new System.Drawing.Point(67, 8);
            simpleButton2.Name = "simpleButton2";
            simpleButton2.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            simpleButton2.Size = new System.Drawing.Size(38, 34);
            simpleButton2.TabIndex = 6;
            // 
            // BrowesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1194, 583);
            Controls.Add(panel1);
            Cursor = System.Windows.Forms.Cursors.Hand;
            Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding(4);
            Name = "BrowesForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "BrowesForm";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private DevExpress.XtraEditors.SimpleButton btn_forward;
        private DevExpress.XtraEditors.SimpleButton btn_back;
        private DevExpress.XtraEditors.SimpleButton translate;
        private Bunifu.UI.WinForms.BunifuTextBox txt_url;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
    }
}