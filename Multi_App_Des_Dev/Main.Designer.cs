using DevExpress.CodeParser;
using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Properties;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Bunifu.UI.WinForms;


namespace Multi_App_Des_Dev
{
    partial class Main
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
        private async void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            panel1 = new System.Windows.Forms.Panel();
            btn_settingtabe = new DevExpress.XtraEditors.SimpleButton();
            loading = new System.Windows.Forms.Panel();
            bunifuLoader2 = new BunifuLoader();
            lbl_loading = new DevExpress.XtraEditors.LabelControl();
            lbl_title = new System.Windows.Forms.Label();
            btn_logout = new DevExpress.XtraEditors.SimpleButton();
            btn_min = new DevExpress.XtraEditors.SimpleButton();
            btn_max = new DevExpress.XtraEditors.SimpleButton();
            btn_close = new DevExpress.XtraEditors.SimpleButton();
            pnl_nav = new System.Windows.Forms.Panel();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            btn_main = new DevExpress.XtraEditors.SimpleButton();
            btn_pass = new DevExpress.XtraEditors.SimpleButton();
            btn_users = new DevExpress.XtraEditors.SimpleButton();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            panel2 = new System.Windows.Forms.Panel();
            pnl_test = new System.Windows.Forms.Panel();
            btn_setting = new DevExpress.XtraEditors.SimpleButton();
            panel4 = new System.Windows.Forms.Panel();
            pnl_title = new System.Windows.Forms.Panel();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            lbl_role = new System.Windows.Forms.Label();
            lbl_name = new System.Windows.Forms.Label();
            flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            btn_manu = new DevExpress.XtraEditors.SimpleButton();
            pnl_cont = new System.Windows.Forms.Panel();
            pnl_person = new CustomPanel();
            panel6 = new System.Windows.Forms.Panel();
            pictureBox4 = new System.Windows.Forms.PictureBox();
            lbl_status = new System.Windows.Forms.Label();
            simpleTest = new DevExpress.XtraEditors.SimpleButton();
            panel3 = new System.Windows.Forms.Panel();
            panel5 = new System.Windows.Forms.Panel();
            lbl_hello = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            lbl_clock = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            pictureBox2 = new System.Windows.Forms.PictureBox();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            panel1.SuspendLayout();
            loading.SuspendLayout();
            pnl_nav.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            pnl_title.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            pnl_cont.SuspendLayout();
            pnl_person.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            panel1.Controls.Add(btn_settingtabe);
            panel1.Controls.Add(loading);
            panel1.Controls.Add(lbl_title);
            panel1.Controls.Add(btn_logout);
            panel1.Controls.Add(btn_min);
            panel1.Controls.Add(btn_max);
            panel1.Controls.Add(btn_close);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(951, 44);
            panel1.TabIndex = 0;
            // 
            // btn_settingtabe
            // 
            btn_settingtabe.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_settingtabe.ImageOptions.Image");
            btn_settingtabe.Location = new System.Drawing.Point(192, 8);
            btn_settingtabe.Name = "btn_settingtabe";
            btn_settingtabe.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_settingtabe.Size = new System.Drawing.Size(39, 32);
            btn_settingtabe.TabIndex = 2;
            btn_settingtabe.Click += btn_setting_Click;
            // 
            // loading
            // 
            loading.Controls.Add(bunifuLoader2);
            loading.Controls.Add(lbl_loading);
            loading.Location = new System.Drawing.Point(295, 0);
            loading.Name = "loading";
            loading.Size = new System.Drawing.Size(474, 44);
            loading.TabIndex = 7;
            loading.Visible = false;
            // 
            // bunifuLoader2
            // 
            bunifuLoader2.AllowStylePresets = true;
            bunifuLoader2.BackColor = System.Drawing.Color.Transparent;
            bunifuLoader2.CapStyle = BunifuLoader.CapStyles.Round;
            bunifuLoader2.Color = System.Drawing.Color.DodgerBlue;
            bunifuLoader2.Customization = "";
            bunifuLoader2.DashWidth = 0.5F;
            bunifuLoader2.Font = new System.Drawing.Font("Segoe UI", 9F);
            bunifuLoader2.Image = null;
            bunifuLoader2.Location = new System.Drawing.Point(16, 4);
            bunifuLoader2.Name = "bunifuLoader2";
            bunifuLoader2.NoRounding = false;
            bunifuLoader2.Preset = BunifuLoader.StylePresets.Solid;
            bunifuLoader2.RingStyle = BunifuLoader.RingStyles.Solid;
            bunifuLoader2.ShowText = false;
            bunifuLoader2.Size = new System.Drawing.Size(36, 35);
            bunifuLoader2.Speed = 7;
            bunifuLoader2.TabIndex = 28;
            bunifuLoader2.Text = "bunifuLoader2";
            bunifuLoader2.TextPadding = new System.Windows.Forms.Padding(0);
            bunifuLoader2.Thickness = 6;
            bunifuLoader2.Transparent = true;
            // 
            // lbl_loading
            // 
            lbl_loading.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lbl_loading.Appearance.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
            lbl_loading.Appearance.Options.UseFont = true;
            lbl_loading.Appearance.Options.UseForeColor = true;
            lbl_loading.Location = new System.Drawing.Point(74, 11);
            lbl_loading.Name = "lbl_loading";
            lbl_loading.Size = new System.Drawing.Size(127, 23);
            lbl_loading.TabIndex = 27;
            lbl_loading.Text = "جارى رفع الملف";
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lbl_title.ForeColor = System.Drawing.Color.Silver;
            lbl_title.Location = new System.Drawing.Point(531, 9);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new System.Drawing.Size(60, 23);
            lbl_title.TabIndex = 6;
            lbl_title.Text = "النافذة";
            // 
            // btn_logout
            // 
            btn_logout.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_logout.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_logout.ImageOptions.Image");
            btn_logout.Location = new System.Drawing.Point(147, 7);
            btn_logout.Name = "btn_logout";
            btn_logout.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_logout.Size = new System.Drawing.Size(39, 32);
            btn_logout.TabIndex = 2;
            btn_logout.Click += btn_logout_Click;
            // 
            // btn_min
            // 
            btn_min.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_min.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_min.ImageOptions.Image");
            btn_min.Location = new System.Drawing.Point(102, 7);
            btn_min.Name = "btn_min";
            btn_min.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_min.Size = new System.Drawing.Size(39, 32);
            btn_min.TabIndex = 3;
            btn_min.Click += btn_min_Click;
            // 
            // btn_max
            // 
            btn_max.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_max.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_max.ImageOptions.Image");
            btn_max.Location = new System.Drawing.Point(57, 7);
            btn_max.Name = "btn_max";
            btn_max.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_max.Size = new System.Drawing.Size(39, 32);
            btn_max.TabIndex = 4;
            btn_max.Click += btn_max_Click;
            // 
            // btn_close
            // 
            btn_close.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_close.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_close.ImageOptions.Image");
            btn_close.Location = new System.Drawing.Point(10, 7);
            btn_close.Name = "btn_close";
            btn_close.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_close.Size = new System.Drawing.Size(39, 32);
            btn_close.TabIndex = 5;
            btn_close.Click += btn_close_Click;
            // 
            // pnl_nav
            // 
            pnl_nav.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            pnl_nav.Controls.Add(flowLayoutPanel1);
            pnl_nav.Controls.Add(panel4);
            pnl_nav.Dock = System.Windows.Forms.DockStyle.Right;
            pnl_nav.Location = new System.Drawing.Point(951, 0);
            pnl_nav.Name = "pnl_nav";
            pnl_nav.Size = new System.Drawing.Size(199, 621);
            pnl_nav.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btn_main);
            flowLayoutPanel1.Controls.Add(btn_pass);
            flowLayoutPanel1.Controls.Add(btn_users);
            flowLayoutPanel1.Controls.Add(simpleButton1);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(pnl_test);
            flowLayoutPanel1.Controls.Add(btn_setting);
            flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            flowLayoutPanel1.Location = new System.Drawing.Point(0, 263);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new System.Drawing.Size(199, 358);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // btn_main
            // 
            btn_main.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_main.Appearance.ForeColor = System.Drawing.Color.White;
            btn_main.Appearance.Options.UseFont = true;
            btn_main.Appearance.Options.UseForeColor = true;
            btn_main.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_main.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_main.ImageOptions.Image");
            btn_main.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            btn_main.Location = new System.Drawing.Point(-5, 3);
            btn_main.Name = "btn_main";
            btn_main.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_main.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_main.Size = new System.Drawing.Size(201, 38);
            btn_main.TabIndex = 4;
            btn_main.Text = "الرئيسية";
            btn_main.Click += btn_main_Click;
            // 
            // btn_pass
            // 
            btn_pass.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_pass.Appearance.ForeColor = System.Drawing.Color.White;
            btn_pass.Appearance.Options.UseFont = true;
            btn_pass.Appearance.Options.UseForeColor = true;
            btn_pass.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_pass.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_pass.ImageOptions.Image");
            btn_pass.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            btn_pass.Location = new System.Drawing.Point(-5, 47);
            btn_pass.Name = "btn_pass";
            btn_pass.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_pass.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_pass.Size = new System.Drawing.Size(201, 38);
            btn_pass.TabIndex = 5;
            btn_pass.Text = "كلمات المرور";
            btn_pass.Click += btn_pass_Click;
            // 
            // btn_users
            // 
            btn_users.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_users.Appearance.ForeColor = System.Drawing.Color.White;
            btn_users.Appearance.Options.UseFont = true;
            btn_users.Appearance.Options.UseForeColor = true;
            btn_users.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_users.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_users.ImageOptions.Image");
            btn_users.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            btn_users.Location = new System.Drawing.Point(-5, 91);
            btn_users.Name = "btn_users";
            btn_users.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_users.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_users.Size = new System.Drawing.Size(201, 38);
            btn_users.TabIndex = 3;
            btn_users.Text = "المستخدمون";
            btn_users.Click += btn_users_Click;
            // 
            // simpleButton1
            // 
            simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            simpleButton1.Appearance.ForeColor = System.Drawing.Color.White;
            simpleButton1.Appearance.Options.UseFont = true;
            simpleButton1.Appearance.Options.UseForeColor = true;
            simpleButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            simpleButton1.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("simpleButton1.ImageOptions.Image");
            simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            simpleButton1.Location = new System.Drawing.Point(-5, 135);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            simpleButton1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            simpleButton1.Size = new System.Drawing.Size(201, 38);
            simpleButton1.TabIndex = 7;
            simpleButton1.Text = "التواصل";
            simpleButton1.Click += simpleButton1_Click;
            // 
            // panel2
            // 
            panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            panel2.Location = new System.Drawing.Point(0, 179);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(196, 0);
            panel2.TabIndex = 9;
            // 
            // pnl_test
            // 
            pnl_test.Location = new System.Drawing.Point(0, 185);
            pnl_test.Name = "pnl_test";
            pnl_test.Size = new System.Drawing.Size(196, 124);
            pnl_test.TabIndex = 10;
            // 
            // btn_setting
            // 
            btn_setting.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btn_setting.Appearance.ForeColor = System.Drawing.Color.White;
            btn_setting.Appearance.Options.UseFont = true;
            btn_setting.Appearance.Options.UseForeColor = true;
            btn_setting.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_setting.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_setting.ImageOptions.Image");
            btn_setting.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            btn_setting.Location = new System.Drawing.Point(-5, 315);
            btn_setting.Name = "btn_setting";
            btn_setting.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_setting.RightToLeft = System.Windows.Forms.RightToLeft.No;
            btn_setting.Size = new System.Drawing.Size(201, 38);
            btn_setting.TabIndex = 6;
            btn_setting.Text = "الاعدادات";
            btn_setting.Click += btn_setting_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(pnl_title);
            panel4.Controls.Add(flowLayoutPanel2);
            panel4.Dock = System.Windows.Forms.DockStyle.Top;
            panel4.Location = new System.Drawing.Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(199, 263);
            panel4.TabIndex = 0;
            // 
            // pnl_title
            // 
            pnl_title.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            pnl_title.Controls.Add(pictureBox1);
            pnl_title.Controls.Add(lbl_role);
            pnl_title.Controls.Add(lbl_name);
            pnl_title.Location = new System.Drawing.Point(11, 44);
            pnl_title.Name = "pnl_title";
            pnl_title.Size = new System.Drawing.Size(178, 213);
            pnl_title.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(13, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(149, 134);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // lbl_role
            // 
            lbl_role.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lbl_role.ForeColor = System.Drawing.Color.FromArgb(0, 192, 0);
            lbl_role.Location = new System.Drawing.Point(30, 169);
            lbl_role.Name = "lbl_role";
            lbl_role.Size = new System.Drawing.Size(123, 23);
            lbl_role.TabIndex = 7;
            lbl_role.Text = "مدير";
            lbl_role.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_name
            // 
            lbl_name.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lbl_name.ForeColor = System.Drawing.Color.White;
            lbl_name.Location = new System.Drawing.Point(3, 142);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new System.Drawing.Size(168, 23);
            lbl_name.TabIndex = 7;
            lbl_name.Text = "السيد فرج السيد";
            lbl_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(btn_manu);
            flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Right;
            flowLayoutPanel2.Location = new System.Drawing.Point(157, 0);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new System.Drawing.Size(42, 263);
            flowLayoutPanel2.TabIndex = 6;
            // 
            // btn_manu
            // 
            btn_manu.Cursor = System.Windows.Forms.Cursors.Hand;
            btn_manu.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btn_manu.ImageOptions.Image");
            btn_manu.Location = new System.Drawing.Point(0, 3);
            btn_manu.Name = "btn_manu";
            btn_manu.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_manu.Size = new System.Drawing.Size(39, 32);
            btn_manu.TabIndex = 5;
            btn_manu.Click += btn_manu_Click;
            // 
            // pnl_cont
            // 
            pnl_cont.BackColor = System.Drawing.Color.Transparent;
            pnl_cont.Controls.Add(pnl_person);
            pnl_cont.Dock = System.Windows.Forms.DockStyle.Fill;
            pnl_cont.Location = new System.Drawing.Point(0, 44);
            pnl_cont.Name = "pnl_cont";
            pnl_cont.Size = new System.Drawing.Size(951, 577);
            pnl_cont.TabIndex = 3;
            // 
            // pnl_person
            // 
            pnl_person.BackColor = System.Drawing.Color.Transparent;
            pnl_person.BackgroundImage = (System.Drawing.Image)resources.GetObject("pnl_person.BackgroundImage");
            pnl_person.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pnl_person.Controls.Add(panel6);
            pnl_person.Controls.Add(panel3);
            pnl_person.Dock = System.Windows.Forms.DockStyle.Fill;
            pnl_person.Location = new System.Drawing.Point(0, 0);
            pnl_person.Name = "pnl_person";
            pnl_person.Size = new System.Drawing.Size(951, 577);
            pnl_person.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.BackColor = System.Drawing.Color.Transparent;
            panel6.Controls.Add(pictureBox4);
            panel6.Controls.Add(lbl_status);
            panel6.Controls.Add(simpleTest);
            panel6.Dock = System.Windows.Forms.DockStyle.Bottom;
            panel6.Location = new System.Drawing.Point(0, 524);
            panel6.Name = "panel6";
            panel6.Size = new System.Drawing.Size(951, 53);
            panel6.TabIndex = 9;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = System.Drawing.Color.Transparent;
            pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            pictureBox4.Image = (System.Drawing.Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new System.Drawing.Point(12, 10);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new System.Drawing.Size(43, 35);
            pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click_1;
            // 
            // lbl_status
            // 
            lbl_status.AutoSize = true;
            lbl_status.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lbl_status.ForeColor = System.Drawing.Color.FromArgb(200, 0, 0);
            lbl_status.Location = new System.Drawing.Point(57, 18);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new System.Drawing.Size(0, 19);
            lbl_status.TabIndex = 9;
            lbl_status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // simpleTest
            // 
            simpleTest.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("simpleTest.ImageOptions.SvgImage");
            simpleTest.Location = new System.Drawing.Point(12, 13);
            simpleTest.Name = "simpleTest";
            simpleTest.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            simpleTest.Size = new System.Drawing.Size(39, 32);
            simpleTest.TabIndex = 2;
            simpleTest.Visible = false;
            simpleTest.Click += btn_logout_Click;
            // 
            // panel3
            // 
            panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(lbl_clock);
            panel3.Dock = System.Windows.Forms.DockStyle.Top;
            panel3.Location = new System.Drawing.Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(951, 72);
            panel3.TabIndex = 7;
            // 
            // panel5
            // 
            panel5.Controls.Add(lbl_hello);
            panel5.Controls.Add(labelControl1);
            panel5.Dock = System.Windows.Forms.DockStyle.Right;
            panel5.Location = new System.Drawing.Point(670, 0);
            panel5.Name = "panel5";
            panel5.Size = new System.Drawing.Size(277, 68);
            panel5.TabIndex = 6;
            // 
            // lbl_hello
            // 
            lbl_hello.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lbl_hello.Appearance.ForeColor = System.Drawing.Color.FromArgb(200, 0, 0);
            lbl_hello.Appearance.Options.UseFont = true;
            lbl_hello.Appearance.Options.UseForeColor = true;
            lbl_hello.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lbl_hello.Location = new System.Drawing.Point(14, 25);
            lbl_hello.Name = "lbl_hello";
            lbl_hello.Size = new System.Drawing.Size(156, 23);
            lbl_hello.TabIndex = 6;
            lbl_hello.Text = "السيد فرج السيد";
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl1.Appearance.ForeColor = System.Drawing.Color.DarkGray;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseForeColor = true;
            labelControl1.Location = new System.Drawing.Point(176, 9);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(82, 39);
            labelControl1.TabIndex = 5;
            labelControl1.Text = "مرحبا";
            // 
            // lbl_clock
            // 
            lbl_clock.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lbl_clock.Appearance.Options.UseFont = true;
            lbl_clock.Location = new System.Drawing.Point(12, 25);
            lbl_clock.Name = "lbl_clock";
            lbl_clock.Size = new System.Drawing.Size(0, 23);
            lbl_clock.TabIndex = 5;
            // 
            // labelControl3
            // 
            labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl3.Appearance.ForeColor = System.Drawing.Color.DarkGray;
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Appearance.Options.UseForeColor = true;
            labelControl3.Location = new System.Drawing.Point(724, 68);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(178, 29);
            labelControl3.TabIndex = 10;
            labelControl3.Text = "البريد الالكترونى";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new System.Drawing.Point(55, 59);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new System.Drawing.Size(179, 183);
            pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // labelControl4
            // 
            labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl4.Appearance.ForeColor = System.Drawing.Color.DarkGray;
            labelControl4.Appearance.Options.UseFont = true;
            labelControl4.Appearance.Options.UseForeColor = true;
            labelControl4.Location = new System.Drawing.Point(765, 204);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(135, 29);
            labelControl4.TabIndex = 6;
            labelControl4.Text = "كلمة  المرور";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl2.Appearance.ForeColor = System.Drawing.Color.DarkGray;
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Appearance.Options.UseForeColor = true;
            labelControl2.Location = new System.Drawing.Point(835, 138);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(67, 29);
            labelControl2.TabIndex = 6;
            labelControl2.Text = "الاسم";
            // 
            // Main
            // 
            Appearance.BackColor = System.Drawing.Color.White;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1150, 621);
            Controls.Add(pnl_cont);
            Controls.Add(panel1);
            Controls.Add(pnl_nav);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "Main";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Main_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            loading.ResumeLayout(false);
            loading.PerformLayout();
            pnl_nav.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            pnl_title.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            pnl_cont.ResumeLayout(false);
            pnl_person.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }



        #endregion
        // public AppDbContext appDbContext;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_nav;
        private System.Windows.Forms.Label lbl_title;
        private DevExpress.XtraEditors.SimpleButton btn_min;
        private DevExpress.XtraEditors.SimpleButton btn_max;
        private DevExpress.XtraEditors.SimpleButton btn_close;
        private System.Windows.Forms.Panel panel4;
        private DevExpress.XtraEditors.SimpleButton btn_manu;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.SimpleButton btn_setting;
        private System.Windows.Forms.Panel pnl_title;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Panel pnl_cont;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pnl_test;
        public System.Windows.Forms.Label lbl_role;
        public System.Windows.Forms.Label lbl_name;
        public DevExpress.XtraEditors.SimpleButton btn_users;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private System.Windows.Forms.Panel loading;
        public DevExpress.XtraEditors.LabelControl lbl_loading;
        private Bunifu.UI.WinForms.BunifuLoader bunifuLoader1;
        public DevExpress.XtraEditors.SimpleButton btn_main;
        public DevExpress.XtraEditors.SimpleButton btn_pass;
        public DevExpress.XtraEditors.SimpleButton btn_logout;
        private Bunifu.UI.WinForms.BunifuLoader bunifuLoader2;
        public System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBox4;
        public System.Windows.Forms.Label lbl_status;
        public DevExpress.XtraEditors.SimpleButton simpleTest;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        public DevExpress.XtraEditors.LabelControl lbl_hello;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lbl_clock;
        public CustomPanel pnl_person;
        private DevExpress.XtraEditors.SimpleButton btn_settingtabe;
    } 
}

    

