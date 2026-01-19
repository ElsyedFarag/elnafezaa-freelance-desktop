using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Panel = System.Windows.Forms.Panel;

namespace Multi_App_Des_Dev.Pages
{
    public partial class MainForm : Form
    {
        private static CoreWebView2Environment webView2Environment;
        private List<(string SiteTitle, string SiteLink, int SessionId)> allSessions = new();
        private int currentIndex = 0;
        private const int batchSize = 10;
        private bool isLoading = false;

        EditSite editSite;
        AddSite addSiteForm;
        private Panel currentPanel;
        private LabelControl currentLabel;
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BrowesForm));
        private Main main;
        public int GetKey { get; set; }

        public MainForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            main = new();
            flowLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            _ = InitializeAsync();
        }


        private async Task InitializeAsync()
        {
            await InitializeWebView2Environment();
            await LoadSessionsAsync();
            LoadMoreWindows();
        }

        private async Task InitializeWebView2Environment()
        {
            try
            {
                if (webView2Environment == null)
                {
                    string globalDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebViewProfiles");
                    Directory.CreateDirectory(globalDataFolder);

                    var runtimeVersion = CoreWebView2Environment.GetAvailableBrowserVersionString();
                    if (string.IsNullOrEmpty(runtimeVersion))
                    {
                        throw new Exception("لم يتم العثور على WebView2 Runtime. يرجى تثبيته.");
                    }

                    webView2Environment = await CoreWebView2Environment.CreateAsync(null, globalDataFolder);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تهيئة WebView2: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadSessionsAsync()
        {
            try
            {
                using var dbContext = new AppDbContext();
                var user = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                    .FirstOrDefaultAsync(dbContext.Users, x => x.UserState == true);
                if (user != null)
                {
                    var sessions = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                      .ToListAsync(
                                ((IQueryable<MakeSessions>)dbContext.MakeSessions)
                                .Include(ms => ms.Session)
                                .Where(ms => ms.UserId == user.Id)
                                .Select(ms => new
                                {
                                    ms.Session.SiteTitle,
                                    ms.Session.SiteLink,
                                    ms.Session.SessionId
                                })
                      );

                   

                    allSessions = sessions.Select(s => (s.SiteTitle, s.SiteLink, s.SessionId)).ToList();
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على مستخدم نشط.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل الجلسات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadMoreWindows()
        {
            if (isLoading) return;
            isLoading = true;

            if (allSessions.Count == 0)
            {
                isLoading = false;
                return;
            }

            int remaining = allSessions.Count - currentIndex;
            int countToLoad = Math.Min(allSessions.Count, remaining);

            if (countToLoad > 0)
            {
                for (int i = 0; i < countToLoad; i++)
                {
                    var session = allSessions[currentIndex];
                    var panel = await AddPanelToFlowPanel(session.SiteTitle, session.SiteLink, session.SessionId);

                    if (panel != null)
                    {
                        if (flowLayout.InvokeRequired)
                        {
                            flowLayout.Invoke(new Action(() => flowLayout.Controls.Add(panel)));
                        }
                        else
                        {
                            flowLayout.Controls.Add(panel);
                        }
                    }

                    currentIndex++;
                }
            }

            isLoading = false;
        }

        private async Task<CoreWebView2Environment> GetWebView2Environment(string userDataFolder)
        {
            try
            {
                return await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                string webView2FixedPath = Path.Combine(Application.StartupPath, "WebView2Runtime");

                if (Directory.Exists(webView2FixedPath))
                {
                    return await CoreWebView2Environment.CreateAsync(webView2FixedPath, userDataFolder);
                }
                else
                {
                    MessageBox.Show("خطأ: لم يتم العثور على WebView2. يرجى تثبيت WebView2 Runtime أو تضمين النسخة الثابتة في WebView2Runtime.",
                                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
        }
    
        public async Task<Control> AddPanelToFlowPanel(string siteName, string siteUrl, int id)
        {
            using var dbContext = new AppDbContext();
            var setting = dbContext.Settings.FirstOrDefault();

            var panel_container_new = new Panel();
            var panel_main_new = new Panel();
            var panel_right = new Panel();
            var btn_exit_new = new SimpleButton();
            var lbl_address_new = new LabelControl();
            var btn_relod_new = new SimpleButton();
            var btn_zoom_new = new SimpleButton();
            panel_main_new.Name = "main";
            panel_right.Width = 80;
            panel_main_new.Dock = DockStyle.Top;
            panel_main_new.Controls.Add(panel_right);
            panel_right.Dock = DockStyle.Right;

            lbl_address_new.Cursor = Cursors.Hand;
            btn_exit_new.Cursor = Cursors.Hand;
            btn_relod_new.Cursor = Cursors.Hand;
            btn_zoom_new.Cursor = Cursors.Hand;
            btn_exit_new.Name = "exit";

            string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebViewProfiles", id.ToString());
            Directory.CreateDirectory(userDataFolder);

            webView2Environment = await GetWebView2Environment(userDataFolder);
            if (webView2Environment == null) return null;

            var webview_show_new = new WebView2
            {
                DefaultBackgroundColor = System.Drawing.Color.DarkGray,
                BackColor = System.Drawing.Color.DimGray,
                Width = setting.WidthWeb + 4,
                Height = setting.HeightWeb - 32,
                Location = new System.Drawing.Point(3, 32),
                Name = "webview_show",
                Size = new System.Drawing.Size(setting.WidthWeb + 4, setting.HeightWeb - 32),
            };

            panel_container_new.Controls.Add(webview_show_new);

            await webview_show_new.EnsureCoreWebView2Async(webView2Environment);
            webview_show_new.Source = new Uri(siteUrl);
            webview_show_new.Tag = siteUrl;
            panel_container_new.Name ="maimPanl";
            panel_container_new.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            panel_container_new.Controls.Add(panel_main_new);
            panel_container_new.Location = new System.Drawing.Point(722, 3);
            panel_container_new.Size = new System.Drawing.Size(setting.WidthWeb + 10, setting.HeightWeb + 2);
            panel_container_new.TabIndex = 6;
            panel_container_new.Tag = id.ToString();

            panel_main_new.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            panel_right.Controls.Add(btn_exit_new);
            panel_main_new.Controls.Add(lbl_address_new);
            panel_main_new.Controls.Add(btn_relod_new);
            panel_right.Controls.Add(btn_zoom_new);
            panel_main_new.Dock = DockStyle.Top;
            panel_main_new.Size = new System.Drawing.Size(227, 35);

            btn_exit_new.ImageOptions.Image = Properties.Resources.cancel_32x32;
            btn_exit_new.Location = new System.Drawing.Point(40, -1);
            btn_exit_new.Size = new System.Drawing.Size(37, 33);
            btn_exit_new.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_exit_new.Tag = id;
            btn_exit_new.Click += Btn_exit_new_Click;

            lbl_address_new.Font = new System.Drawing.Font("Tahoma", 12F);
            lbl_address_new.ForeColor = System.Drawing.Color.Silver;
            lbl_address_new.Location = new System.Drawing.Point(50, 7);
            lbl_address_new.Text = siteName;
            lbl_address_new.Click += Lbl_address_new_Click;
            lbl_address_new.Tag = id;

            btn_relod_new.ImageOptions.Image = Properties.Resources.home_32x32;
            btn_relod_new.Location = new System.Drawing.Point(2, 2);
            btn_relod_new.Size = new System.Drawing.Size(34, 32);
            btn_relod_new.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_relod_new.Click += Btn_relod_new_Click;

            btn_zoom_new.Text = "تكبير";
            btn_zoom_new.Font = new System.Drawing.Font("Arail", 12);

            btn_zoom_new.ForeColor= System.Drawing.Color.White;
            btn_zoom_new.Location = new System.Drawing.Point(1, -1);
            btn_zoom_new.Size = new System.Drawing.Size(37, 33);
            btn_zoom_new.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            btn_zoom_new.Click += BtnZoom_Click;

            panel_container_new.ResumeLayout(false);
            panel_main_new.ResumeLayout(false);
            panel_main_new.PerformLayout();

            return panel_container_new;
        }


        private async void btn_add_Click(object sender, EventArgs e)
        {
            addSiteForm = new AddSite();

            if (addSiteForm.ShowDialog() != DialogResult.OK)
                return;

            string validationMessage = ValidationFields(addSiteForm);
            if (!string.IsNullOrEmpty(validationMessage))
            {
                MessageBox.Show(validationMessage, "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string siteName = addSiteForm.SiteName.Trim();
            string siteUrl = addSiteForm.SiteUrl.Trim();

            try
            {
                using (var dbContext = new Multi_App_Des_Dev.Data.AppDbContext())
                {
                    var user = dbContext.Users.FirstOrDefault(x => x.UserState == true);
                    if (user == null) return;

                    var newSession = new Multi_App_Des_Dev.Model.Session
                    {
                        SiteTitle = siteName,
                        SiteLink = siteUrl,
                        CreatedAt = DateTime.Now
                    };

                    dbContext.Sessions.Add(newSession);
                    await dbContext.SaveChangesAsync();

                    dbContext.MakeSessions.Add(new MakeSessions
                    {
                        SessionId = newSession.SessionId,
                        UserId = user.Id
                    });
                    await dbContext.SaveChangesAsync();

                    var control = await AddPanelToFlowPanel(siteName, siteUrl, newSession.SessionId);

                    flowLayout.Invoke(new Action(() => flowLayout.Controls.Add(control)));
                }
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show($"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding site: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private string ValidationFields(AddSite addSite)
        {
            if (string.IsNullOrWhiteSpace(addSite.txt_name.Text))
                return "الرجاء إدخال اسم الموقع.";

            if (string.IsNullOrWhiteSpace(addSite.txt_link.Text))
                return "الرجاء إدخال رابط الموقع.";

            if (!IsValidUrl(addSite.txt_link.Text))
                return "يرجى إدخال رابط موقع إلكتروني صالح يبدأ بـ http:// أو https://.";

            return string.Empty;
        }

        private string ValidationFields(EditSite editSite)
        {
            if (string.IsNullOrWhiteSpace(editSite.txt_title.Text))
                return "الرجاء إدخال اسم الموقع.";

            if (string.IsNullOrWhiteSpace(editSite.txt_link.Text))
                return "الرجاء إدخال رابط الموقع.";

            if (!IsValidUrl(editSite.txt_link.Text))
                return "يرجى إدخال رابط موقع إلكتروني صالح يبدأ بـ http:// أو https://.";

            return string.Empty;
        }

        private bool IsValidUrl(string url)
        {
            string pattern = @"^(https?:\/\/)(www\.)?([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}(\S*)?$";
            return Regex.IsMatch(url, pattern);
        }


        private async void Btn_relod_new_Click(object sender, EventArgs e)
        {
            if (sender is SimpleButton reloadButton)
            {
                // الحصول على اللوحة الأم التي تحتوي على WebView2
                Panel parentPanel = reloadButton.Parent?.Parent as Panel;
                if (parentPanel != null)
                {
                    // البحث عن عنصر WebView2 داخل اللوحة
                    WebView2 webView = parentPanel.Controls.OfType<WebView2>().FirstOrDefault();
                    if (webView != null)
                    {
                        try
                        {
                            // التأكد من أن CoreWebView2 مهيأ
                            if (webView.CoreWebView2 == null)
                            {
                                await webView.EnsureCoreWebView2Async();
                            }

                            // استرجاع الرابط الأساسي من Tag وإعادة تحميل الصفحة الأصلية
                            if (webView.Tag is string baseUrl && Uri.IsWellFormedUriString(baseUrl, UriKind.Absolute))
                            {
                                webView.Source = new Uri(baseUrl);
                            }
                            else
                            {
                                MessageBox.Show("لم يتم العثور على الرابط الأساسي!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"حدث خطأ أثناء إعادة التوجيه: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("لم يتم العثور على عنصر WebView2!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على اللوحة الأم!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_exit_new_Click(object sender, EventArgs e)
        {
            SimpleButton deleteButton = sender as SimpleButton;

            // التحقق من أن الزر ليس فارغًا
            if (deleteButton != null)
            {

                // الحصول على اللوحة الرئيسية من زر الحذف
                Panel childPanel = deleteButton.Parent?.Parent.Parent as Panel;

                // التأكد من أن اللوحة موجودة في الـ FlowLayoutPanel
                if (childPanel != null && flowLayout.Controls.Contains(childPanel))
                {
                    // التأكد من وجود الـ Tag وتحويله إلى معرف الجلسة
                    if (deleteButton.Tag != null && int.TryParse(deleteButton.Tag.ToString(), out int sessionId))
                    {
                        try
                        {
                            // تأكيد الحذف من المستخدم
                            var confirmResult = MessageBox.Show("هل أنت متأكد من أنك تريد حذف هذه الجلسة؟",
                                                                "تأكيد الحذف",
                                                                MessageBoxButtons.YesNo,
                                                                MessageBoxIcon.Warning);

                            if (confirmResult == DialogResult.Yes)
                            {
                                using (var dbContext = new Multi_App_Des_Dev.Data.AppDbContext())
                                {
                                    // البحث عن الجلسة وحذفها
                                    var session = dbContext.Sessions.FirstOrDefault(x => x.SessionId == sessionId);

                                    if (session != null)
                                    {
                                        dbContext.Sessions.Remove(session);
                                        dbContext.SaveChanges();

                                        // إزالة اللوحة من الواجهة
                                        flowLayout.Controls.Remove(childPanel);
                                        childPanel.Dispose();
                                    }
                                    else
                                    {
                                        MessageBox.Show("لم يتم العثور على الجلسة في قاعدة البيانات.",
                                                        "خطأ",
                                                        MessageBoxButtons.OK,
                                                        MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"حدث خطأ أثناء حذف الموقع: {ex.Message}",
                                            "خطأ",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("معرف الجلسة غير صالح أو مفقود.",
                                        "خطأ",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("اللوحة غير موجودة في الـ FlowLayoutPanel.",
                                    "خطأ",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
        }








        private void Btn_exit_Click(object sender, EventArgs e)
        {
            SimpleButton deleteButton = sender as SimpleButton;

            // التحقق من أن الزر ليس فارغًا
            if (deleteButton != null)
            {
                // الحصول على اللوحة الرئيسية من زر الحذف
                Panel childPanel = deleteButton.Parent?.Parent as Panel;

                // التأكد من أن اللوحة موجودة في الـ FlowLayoutPanel
                if (childPanel != null && flowLayout.Controls.Contains(childPanel))
                {
                    // التأكد من وجود الـ Tag وتحويله إلى معرف الجلسة
                    if (deleteButton.Tag != null && int.TryParse(deleteButton.Tag.ToString(), out int sessionId))
                    {
                        try
                        {
                            // تأكيد الحذف من المستخدم
                            var confirmResult = MessageBox.Show("هل أنت متأكد من أنك تريد حذف هذه الجلسة؟",
                                                                "تأكيد الحذف",
                                                                MessageBoxButtons.YesNo,
                                                                MessageBoxIcon.Warning);

                            if (confirmResult == DialogResult.Yes)
                            {
                                using (var dbContext = new Multi_App_Des_Dev.Data.AppDbContext())
                                {
                                    // البحث عن الجلسة وحذفها
                                    var session = dbContext.Sessions.FirstOrDefault(x => x.SessionId == sessionId);

                                    if (session != null)
                                    {
                                        dbContext.Sessions.Remove(session);
                                        dbContext.SaveChanges();

                                        // إزالة اللوحة من الواجهة
                                        flowLayout.Controls.Remove(childPanel);
                                        childPanel.Dispose();
                                    }
                                    else
                                    {
                                        MessageBox.Show("لم يتم العثور على الجلسة في قاعدة البيانات.",
                                                        "خطأ",
                                                        MessageBoxButtons.OK,
                                                        MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"حدث خطأ أثناء حذف الموقع: {ex.Message}",
                                            "خطأ",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("معرف الجلسة غير صالح أو مفقود.",
                                        "خطأ",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("اللوحة غير موجودة في الـ FlowLayoutPanel.",
                                    "خطأ",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
        }





        private async Task RefreshAllWebViews(Control container)
        {
            if (container.Controls.Count == 0)
            {
                // رسالة إذا لم يتم العثور على WebView2 في الحاوية
                MessageBox.Show("لا توجد مواقع لتحديثها");
                return;
            }

            foreach (Control control in container.Controls)
            {
                if (control is WebView2 webView)
                {
                    try
                    {
                        // التأكد من تهيئة CoreWebView2
                        if (webView.CoreWebView2 == null)
                        {
                            await webView.EnsureCoreWebView2Async();
                        }
                        webView.Reload(); // إعادة تحميل الموقع
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطأ أثناء تحديث WebView2: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (control.HasChildren)
                {
                    // استدعاء الدالة نفسها بشكل متكرر للعناصر الفرعية
                    await RefreshAllWebViews(control);
                }
            }
        }





        private void btn_search_Click(object sender, EventArgs e)
        {
            string query = txt_search.Text.ToLower();

            if (!string.IsNullOrEmpty(query))
            {
                using (var dbContext = new AppDbContext())
                {
                    // البحث عن الجلسة في قاعدة البيانات
                    var session = dbContext.Sessions
                        .FirstOrDefault(x => x.SiteTitle.ToLower().Contains(query));

                    if (session != null)
                    {
                        // إظهار/إخفاء الـ Panels بناءً على SessionId
                        foreach (var control in flowLayout.Controls.OfType<Panel>())
                        {
                            if (control.Tag.ToString() != session.SessionId.ToString())
                            {
                                control.Visible = false; // إخفاء البانل الذي لا يتطابق
                            }
                            else
                            {
                                control.Visible = true; // إظهار البانل الذي يتطابق
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("لم يتم العثور على أي جلسة تطابق النص المدخل.");
                    }
                }
            }
            else
            {
                MessageBox.Show("من فضلك أدخل نص البحث.");
            }
        }



        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (flowLayout.Controls.Count != 0)
            {
                // تأكيد من المستخدم قبل الحذف
                var confirmResult = MessageBox.Show(
                    "هل أنت متأكد أنك تريد حذف جميع المواقع؟ لا يمكن التراجع عن هذا الإجراء.",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    // مسح جميع العناصر من flowLayout
                    flowLayout.Controls.Clear();

                    // حذف جميع الجلسات من قاعدة البيانات
                    using (var dbContext = new AppDbContext())
                    {
                        dbContext.Sessions.RemoveRange(dbContext.Sessions); // طريقة أكثر كفاءة للحذف
                        dbContext.SaveChanges();
                    }

                    // رسالة تأكيد
                    MessageBox.Show("تم حذف جميع المواقع بنجاح.", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else
            {
                // رسالة تأكيد
                MessageBox.Show("لا توجد مواقع بالفعل للحذف.", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


        }

        private async void btn_ReloadAll_Click(object sender, EventArgs e)
        {
            foreach (var control in flowLayout.Controls.OfType<Panel>())
                control.Visible = true;
        }

        private void txt_search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // لمنع صوت الـ Beep عند الضغط على Enter
                btn_search_Click(sender, e);
            }
        }





        private void Btn_edit_Click(object sender, EventArgs e)
        {
            using (var dbContext = new AppDbContext())
            {
                var session = dbContext.Sessions.FirstOrDefault(s => s.SessionId == GetKey);
                if (session == null)
                {
                    MessageBox.Show("لم يتم العثور على الموقع المحدد.");
                    return;
                }

                string validationMessage = ValidationFields(editSite);
                if (!string.IsNullOrEmpty(validationMessage))
                {
                    MessageBox.Show(validationMessage, "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // تحديث بيانات الجلسة
                session.SiteTitle = editSite.txt_title.Text.Trim();
                session.SiteLink = editSite.txt_link.Text.Trim();
                session.LastUpdatedAt = DateTime.Now;

                // حفظ التغييرات في قاعدة البيانات
                dbContext.SaveChanges();
                MessageBox.Show("تم تعديل الموقع بنجاح");

                // تحديث النص في LabelControl
                if (currentLabel != null)
                    currentLabel.Text = session.SiteTitle;

                // البحث عن WebView2 في الـ Panel الحالي
                var webView2 = currentPanel?.Controls.OfType<WebView2>().FirstOrDefault();
                if (webView2 != null)
                {
                    // إضافة البروتوكول إذا لم يكن موجودًا
                    string siteLink = session.SiteLink;
                    if (!siteLink.StartsWith("http://") && !siteLink.StartsWith("https://"))
                    {
                        siteLink = "https://" + siteLink;
                    }

                    Debug.WriteLine($"Updating WebView2 with URL: {siteLink}");

                    // تعيين المصدر الجديد لـ WebView2
                    webView2.Source = new Uri(siteLink);

                    // إعادة تحميل WebView2
                    webView2.Reload();

                    // التأكد من تهيئة WebView2 إذا لم يكن مهيأ
                    webView2.EnsureCoreWebView2Async(null);
                }

                // إغلاق نافذة التعديل
                editSite.Close();
            }
        }

        private void Lbl_address_new_Click(object sender, EventArgs e)
        {


            if (sender is LabelControl linkLabel && linkLabel.Tag != null)
            {
                editSite = new EditSite();
                using (AppDbContext db = new AppDbContext())
                {
                    // استخدم dbContext المُعرّف في أعلى الـ form
                    var session = db.Sessions.FirstOrDefault(x => x.SessionId == Convert.ToInt32(linkLabel.Tag));
                    if (session != null)
                    {
                        // عرض النص الحالي
                        editSite.txt_show.Text = session.SiteTitle;
                        editSite.txt_link.Text = session.SiteLink;
                        editSite.txt_title.Text = session.SiteTitle;
                        GetKey = session.SessionId;

                        // تخزين الـ Panel و الـ LabelControl المرتبطين
                        currentLabel = linkLabel;
                        currentPanel = flowLayout.Controls
                            .OfType<Panel>()
                            .FirstOrDefault(p => p.Tag?.ToString() == linkLabel.Tag.ToString());

                        // إزالة الاشتراك بالحدث وإعادة الاشتراك
                        editSite.edit.Click -= Btn_edit_Click;
                        editSite.edit.Click += Btn_edit_Click;
                        editSite.ShowDialog();
                    }
                }
            }
            else
            {
                MessageBox.Show("LinkLabel or its Tag is invalid!");
            }
        }




        private async void BtnZoom_Click(object sender, EventArgs e)
        {
            if (sender is SimpleButton zoomButton && zoomButton.Parent?.Parent?.Parent is Panel childPanel)
            {
                WebView2 webView = childPanel.Controls.OfType<WebView2>().FirstOrDefault();
                FlowLayoutPanel parentFlowPanel = childPanel.Parent as FlowLayoutPanel;

                if (webView == null || parentFlowPanel == null)
                {
                    return; // Exit if required controls are not found
                }

                bool isMaximized = childPanel.Tag as bool? ?? false;

                using (var dbContext = new AppDbContext())
                {
                    var setting = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(dbContext.Settings);

                    if (setting == null)
                    {
                        return; // Exit if no settings are found
                    }

                    if (!isMaximized)
                    {
                        await MaximizePanelAsync(childPanel, parentFlowPanel, webView, setting);
                    }
                    else
                    {
                        await RestorePanelsAsync(childPanel, parentFlowPanel, webView, setting);
                    }

                    childPanel.Tag = !isMaximized;
                    parentFlowPanel.PerformLayout();
                }
            }
        }



        private async Task MaximizePanelAsync(Panel childPanel, FlowLayoutPanel parentFlowPanel, WebView2 webView, Setting setting)
        {
            // ضبط الحجم ليملأ FlowLayoutPanel
            childPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            childPanel.Size = new System.Drawing.Size(parentFlowPanel.ClientSize.Width-20, parentFlowPanel.ClientSize.Height-10);
            childPanel.Dock = DockStyle.Top; // اجعل العنصر يأخذ العرض بالكامل

            // ضبط حجم WebView ليتناسب مع الحجم الجديد
            webView.Size = new System.Drawing.Size(childPanel.Width, childPanel.Height - 34);

            // ضبط موضعه ليكون في البداية
            childPanel.Location = new System.Drawing.Point(0, 0);

            Panel panel2 = await AddCustomControlsAsync(childPanel);
            Panel panel_main_new = childPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "panel_main_new");
            if (panel_main_new != null && panel2 != null)
            {
                panel_main_new.Controls.Add(panel2);
                panel2.BringToFront();
            }

            // جعل العنصر في أول القائمة
            parentFlowPanel.Controls.SetChildIndex(childPanel, 0);

            // إجبار التحديث بعد التغيير
            parentFlowPanel.Invalidate();
            parentFlowPanel.PerformLayout();
        }

        private async Task RestorePanelsAsync(Panel childPanel, FlowLayoutPanel parentFlowPanel, WebView2 webView, Setting setting)
        {
            foreach (Panel panel in parentFlowPanel.Controls.OfType<Panel>())
            {
                panel.Visible = true;
            }

            childPanel.Size = new System.Drawing.Size(setting.WidthWeb + 10, setting.HeightWeb + 2);
            webView.Size = new System.Drawing.Size(setting.WidthWeb + 4, setting.HeightWeb - 32);

            RemoveCustomControls(childPanel);
        }

        private async Task<Panel> AddCustomControlsAsync(Panel parentPanel)
        {
            var panel2 = parentPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "panel2") ?? new Panel
            {
                Name = "panel2",
                BackColor = System.Drawing.Color.Transparent,
                Size = new System.Drawing.Size(930, 30),
                Location = new System.Drawing.Point(50, 0),
            };

            var txt_url = new Bunifu.UI.WinForms.BunifuTextBox
            {
                Name = "txt_url",
                BorderRadius = 20,
                BorderThickness = 1,
                FillColor = System.Drawing.Color.Gray,
                Location = new System.Drawing.Point(100, -2),
                TextAlign = HorizontalAlignment.Right,
                Font = new System.Drawing.Font("Arial", 8),
                Size = new System.Drawing.Size(700, 20),
                PlaceholderText = "https://www.example.com",
                Style = Bunifu.UI.WinForms.BunifuTextBox._Style.Bunifu
            };

            txt_url.KeyDown += async (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await HandleUrlEnteredAsync(txt_url.Text.Trim(), parentPanel);
                }
            };

            var translate = CreateButton("translate", 830, 1, Translate_Click);
            var btn_back = CreateButton("btn_back", 10, 1, Btn_back_Click);
            var btn_forward = CreateButton("btn_forward", 50, 1, Btn_forward_Click);

            panel2.Controls.AddRange(new Control[] { btn_forward, btn_back, translate, txt_url });
            parentPanel.Controls.Add(panel2);
            panel2.BringToFront();

            return panel2;
        }

        private async Task HandleUrlEnteredAsync(string url, Panel parentPanel)
        {
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("يرجى إدخال رابط!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri validUri) ||
                (validUri.Scheme != Uri.UriSchemeHttp && validUri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show("الرابط المدخل غير صالح! الرجاء إدخال رابط صحيح يبدأ بـ http أو https.",
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            WebView2 webView = parentPanel.Controls.OfType<WebView2>().FirstOrDefault();
            if (webView != null)
            {
                await webView.EnsureCoreWebView2Async();
                webView.Source = validUri;
            }
            else
            {
                MessageBox.Show("لم يتم العثور على المتصفح! تأكد من وجود WebView2 داخل اللوحة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DevExpress.XtraEditors.SimpleButton CreateButton(string name, int x, int y, EventHandler clickHandler)
        {
            var button = new DevExpress.XtraEditors.SimpleButton
            {
                Name = name,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ImageOptions = { Image = (System.Drawing.Image)resources.GetObject($"{name}.ImageOptions.Image") },
                Location = new System.Drawing.Point(x, y),
                PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light,
                Size = new System.Drawing.Size(37, 33),
                TabIndex = 2,
            };

            button.Click += clickHandler;
            return button;
        }

        private void RemoveCustomControls(Panel parentPanel)
        {
            var panel2 = parentPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "panel2");
            if (panel2 != null)
            {
                parentPanel.Controls.Remove(panel2);
                panel2.Dispose();
            }
        }

        private void Btn_back_Click(object sender, EventArgs e)
        {
            HandleNavigation(sender, webView => webView.GoBack());
        }

        private void Btn_forward_Click(object sender, EventArgs e)
        {
            HandleNavigation(sender, webView => webView.GoForward());
        }

        private void Translate_Click(object sender, EventArgs e)
        {
            HandleNavigation(sender, webView =>
            {
                string originalUrl = webView.Source.ToString();
                string translatedUrl = $"https://translate.google.com/translate?hl=ar&sl=auto&tl=ar&u={Uri.EscapeDataString(originalUrl)}";
                webView.Source = new Uri(translatedUrl);
            });
        }

        private void HandleNavigation(object sender, Action<WebView2> navigationAction)
        {
            if (sender is SimpleButton button)
            {
                Panel parentPanel = button.Parent?.Parent as Panel;
                WebView2 webView = parentPanel?.Controls.OfType<WebView2>().FirstOrDefault();

                if (webView != null)
                {
                    navigationAction(webView);
                }
            }
        }
    }

}



