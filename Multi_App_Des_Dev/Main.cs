using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using Multi_App_Des_Dev.Pages;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit.Net.Pop3;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.InteropServices;

namespace Multi_App_Des_Dev;

public partial class Main : DevExpress.XtraEditors.XtraForm
{
    private MainForm mainForm;
    private UserForm userForm;
    private PasswordForm passwordForm;
    private InfoPersonal infoPersonal;
    private SettingForm settingForm = new SettingForm();


    // استيراد مكتبات Windows API لتحريك الفورم
    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    [DllImport("User32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("User32.dll")]
    private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    private ToolTip toolTip = new ToolTip();
    private Timer timer;
    private readonly CultureInfo arabicCulture = new CultureInfo("ar-EG");

    private int originalPanelHeight;
    private Size originalFormSize;

    public Main()
    {
        InitializeComponent();
        
        InitializeSettings();
        InitializeToolTips();

        ConfigureForm();
    }



      

      


    private void ConfigureForm()
    {
        this.FormBorderStyle = FormBorderStyle.None; // إزالة شريط العنوان
        this.MouseDown +=Main_MouseDown; ; ; // ربط الحدث لتحريك الفورم
    }

    private void Main_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture(); // تحرير التحكم بالماوس
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0); // تحريك النافذة
        }
    }


    private void InitializeSettings()
    {
        using var dbContext = new AppDbContext();
        var setting = dbContext.Settings.FirstOrDefault();

        if (setting != null)
        {
            this.Height = setting.HeightWebMain;
            this.Width = setting.WidthWebMain;
            int newHeightPanel = this.Height - 621;
            this.pnl_test.Height += newHeightPanel;
        }
    }

    

    
    private void Main_Load(object sender, EventArgs e)
    {
        originalPanelHeight = pnl_test.Height;
        originalFormSize = this.Size;
    }

    private void btn_max_Click(object sender, EventArgs e)
    {
        int oldHeight = this.Height;
        WindowState = WindowState == FormWindowState.Normal ? FormWindowState.Maximized : FormWindowState.Normal;
        int heightDifference = this.Height - oldHeight;

        if (WindowState == FormWindowState.Maximized)
        {
            pnl_test.Height = originalPanelHeight + heightDifference;
        }
        else if (WindowState == FormWindowState.Normal)
        {
            pnl_test.Height = originalPanelHeight;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer?.Dispose();
        base.OnFormClosed(e);
    }

    private void InitializeToolTips()
    {
        toolTip.SetToolTip(btn_main, "Home");
        toolTip.SetToolTip(btn_users, "Users");
        toolTip.SetToolTip(btn_close, "Close");
        toolTip.SetToolTip(btn_pass, "Passwords");
    }

    private async void btn_setting_Click(object sender, EventArgs e)
    {
        using var dbContext = new AppDbContext();
        var setting = await dbContext.Settings.AsNoTracking().FirstOrDefaultAsync();
        var activation = await dbContext.Activations.AsNoTracking().FirstOrDefaultAsync();
        var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserState);

        if (setting == null || user == null || activation == null) return;

        // تحسين البحث عن عناصر التحكم داخل الفورم
        foreach (var groupBox in settingForm.Controls.OfType<Panel>()
                                                   .SelectMany(panel => panel.Controls.OfType<GroupBox>()))
        {
            if (groupBox.Text == "اعدادات شاشة البرنامج")
            {
                var heightMinNumeric = groupBox.Controls.Find("height_min", true).FirstOrDefault() as NumericUpDown;
             
                var widthMinNumeric = groupBox.Controls.Find("width_min", true).FirstOrDefault() as NumericUpDown;
                var heightMaxNumeric = groupBox.Controls.Find("height_max", true).FirstOrDefault() as NumericUpDown;
                var widthMaxNumeric = groupBox.Controls.Find("width_max", true).FirstOrDefault() as NumericUpDown;

                if (heightMinNumeric != null && widthMinNumeric != null &&
                    heightMaxNumeric != null && widthMaxNumeric != null)
                {
                    int screenWidth = Screen.PrimaryScreen.Bounds.Width;
                    int screenHeight = Screen.PrimaryScreen.Bounds.Height;
                }
            }

            // تحسين البحث عن LinkLabel وإضافة الأحداث مباشرة
            foreach (var linkLabel in groupBox.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<LinkLabel>()))
            {
                linkLabel.LinkClicked += LinkLabel_LinkClicked;
            }

            // تحسين البحث عن SimpleButton وإضافة الأحداث مباشرة
            foreach (var button in groupBox.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<SimpleButton>()))
            {
                button.Click += Button_Click;
            }
        }

        settingForm.height_min.Value = setting.HeightWeb;
        settingForm.width_min.Value = setting.WidthWeb;
        settingForm.height_max.Value = setting.HeightWebZoom;
        settingForm.width_max.Value = setting.WidthWebZoom;
        settingForm.height_main.Value = setting.HeightWebMain;
        settingForm.widht_main.Value = setting.WidthWebMain;
        settingForm.txt_serial.Text = activation.SerialNumber;
        settingForm.txt_licence.Text = activation.ActiveSystem ? activation.ActiveCode.ToString() : null;

        // تعطيل بعض الحقول إذا لم يكن المستخدم مسؤولاً
        if (user.Role != Role.Admin)
        {
            foreach (var control in new Control[]
            {
                   settingForm.txt_serial, settingForm.lbl_license, settingForm.txt_licence,
                   settingForm.btn_backUp, settingForm.btn_Restor
            })
            {
                control.Enabled = false;
            }
        }

        // توسيط العناصر عند تغيير حجم GroupBox
        void CenterControl(Control parent, Control child)
        {
            parent.Resize += (s, ev) =>
            {
                int centerX = parent.Width / 2;
                child.Location = new Point(centerX - (child.Width / 2), child.Location.Y);
            };
        }

        CenterControl(settingForm.grop_email, settingForm.panel1);
        CenterControl(settingForm.grop_watch, settingForm.panel2);
        CenterControl(settingForm.grop_data, settingForm.flowLayoutPanel1);

        LoadContent(settingForm.pnl_contanier, "الاعدادات");
    }


    private void LinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        if (sender is LinkLabel linkLabel)
        {
            try
            {
                using var dbContext = new AppDbContext();
                var setting = dbContext.Settings.FirstOrDefault();
                var activeData = dbContext.Activations.FirstOrDefault();
                var activationCode = dbContext.ActivationsCode.FirstOrDefault(x => x.Code == settingForm.txt_licence.Text.Trim());

                if (setting == null || activeData == null)
                {
                    ShowMessage("تعذر العثور على إعدادات. يرجى التأكد من وجود الإعدادات في قاعدة البيانات.", "خطأ", MessageBoxIcon.Error);
                    return;
                }

                switch (linkLabel.Name)
                {
                    

                    case "lbl_license":
                        CheckActiveSystemCode(dbContext, activeData, activationCode);
                        break;

                    case "lbl_Size":
                        UpdateDimensionSettingsMulti(setting, dbContext);
                        break;

                    case "lbl_main":
                        UpdateDimensionSettingsMain(setting, dbContext);
                        break;

                    default:
                        ShowMessage($"تم النقر على {linkLabel.Name}", "معلومة", MessageBoxIcon.Information);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"حدث خطأ أثناء تنفيذ العملية: {ex.Message}", "خطأ", MessageBoxIcon.Error);
            }
        }
    }

    private void CheckActiveSystemCode(AppDbContext dbContext, Activation activation, ActiveCode activationCode)
    {
        try
        {
            if (activation == null)
            {
                ShowMessage("تعذر العثور على الإعدادات. يُرجى التأكد من إعداد النظام.", "خطأ", MessageBoxIcon.Error);
                return;
            }

          

            if (activation.ActiveSystem)
            {
                ShowMessage("النظام مفعل بالفعل.", "معلومات", MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(activation.SerialNumber))
            {
                ShowMessage("الرقم التسلسلي غير موجود. يُرجى التحقق من النظام.", "خطأ", MessageBoxIcon.Error);
                return;
            }

            string inputCode = settingForm.txt_licence.Text.Trim();
            if (string.IsNullOrWhiteSpace(inputCode))
            {
                ShowMessage("يرجى إدخال كود التفعيل.", "تحذير", MessageBoxIcon.Warning);
                return;
            }

            if (activationCode != null && inputCode == activationCode.Code)
            {
                activation.ActiveSystem = true;
                activation.ActiveCode = activationCode.Code;
                activation.BuyStatus = "مُشترى";
                activationCode.SerialNumber = activation.SerialNumber;
                activationCode.IsUsed = true;
                dbContext.Activations.Update(activation);
                dbContext.ActivationsCode.Update(activationCode);
                SaveChangesAndRestart(dbContext, "تم التفعيل بنجاح.");
            }
            else
            {
                ShowMessage("كود التفعيل غير صحيح. يُرجى التأكد من الكود المدخل.", "خطأ", MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"حدث خطأ أثناء التحقق من كود التفعيل: {ex.Message}", "خطأ", MessageBoxIcon.Error);
        }
    }

    // دالة لإظهار رسائل موحدة
    private void ShowMessage(string message, string title, MessageBoxIcon icon)
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
    }




    
    private void UpdateDimensionSettingsMulti(Setting setting, AppDbContext dbContext)
    {
        if (settingForm.width_min.Value <= 0 || settingForm.height_min.Value <= 0)
        {
            MessageBox.Show("يجب أن تكون قيم الأبعاد أكبر من صفر.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        setting.WidthWeb = (int)settingForm.width_min.Value;
        setting.HeightWeb = (int)settingForm.height_min.Value;

        setting.WidthWebZoom = (int)settingForm.width_max.Value;
        setting.HeightWebZoom = (int)settingForm.height_max.Value;

        dbContext.SaveChanges();
        MessageBox.Show("تم تحديث إعدادات الأبعاد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

    }

    private void UpdateDimensionSettingsMain(Setting setting, AppDbContext dbContext)
    {
        if (settingForm.width_min.Value <= 0 || settingForm.height_min.Value <= 0)
        {
            MessageBox.Show("يجب أن تكون قيم الأبعاد أكبر من صفر.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        setting.WidthWebMain = (int)settingForm.widht_main.Value;
        setting.HeightWebMain = (int)settingForm.height_main.Value;

        SaveChangesAndRestart(dbContext, "تم تحديث إعدادات الأبعاد بنجاح.");
    }

    private void SaveChangesAndRestart(AppDbContext dbContext, string successMessage)
    {
        try
        {
            dbContext.SaveChanges();

            var result = MessageBox.Show($"{successMessage}\n\nسيتم إعادة تشغيل التطبيق لتطبيق التغييرات. هل ترغب في الاستمرار؟",
                                         "إعادة تشغيل التطبيق",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"حدث خطأ أثناء حفظ الإعدادات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadContent(Control content, string title)
    {
        pnl_cont.SuspendLayout(); // تحسين الأداء بتعطيل التحديث المؤقت
        pnl_cont.Controls.Clear();
        lbl_title.Text = title;

        // تحسين استعلام قاعدة البيانات
        bool isAdmin;
        using (var appDbContext = new AppDbContext())
        {
            isAdmin = appDbContext.Users.AsNoTracking()
                       .Any(x => x.UserState == true && x.Role == Role.Admin);
        }

        // إذا لم يكن المستخدم Admin، قم بتعطيل زر الحذف
        if (!isAdmin)
        {
            var footerPanel = content.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "pnl_footer");

            // البحث عن pnl_footer مباشرةً بدلاً من التكرار العشوائي
            if (footerPanel != null)
            {
                var btnDelete = footerPanel.Controls.OfType<SimpleButton>().FirstOrDefault(b => b.Name == "btn_Delete");
                if (btnDelete != null)
                {
                    btnDelete.Enabled = true;
                }
            }
        }

        // إضافة `content` إلى `pnl_cont`
        pnl_cont.Controls.Add(content);
        pnl_cont.ResumeLayout(); // استئناف التحديث بعد الإضافة
    }

    private void btn_close_Click(object sender, EventArgs e)
    {
        Environment.Exit(0);
    }

    private void btn_min_Click(object sender, EventArgs e)
    {
        WindowState = FormWindowState.Minimized;
    }

    private void btn_manu_Click(object sender, EventArgs e)
    {
        bool isExpanded = pnl_nav.Width == 199;
        pnl_nav.Width = isExpanded ? 50 : 199;
        pnl_title.Visible = !isExpanded;
    }

    private async void btn_main_Click(object sender, EventArgs e)
    {
        mainForm = new MainForm();

        LoadContent(mainForm.panel_cat, "الرئيسية");
    }

  

    private void btn_users_Click(object sender, EventArgs e)
    {
        userForm = new UserForm();
        LoadContent(userForm.panel_container, "المستخدمون");
    }

    private void btn_pass_Click(object sender, EventArgs e)
    {
        passwordForm = new PasswordForm();
        passwordForm.btn_save.Click+=Btn_save_Click;
        LoadContent(passwordForm.panel_cat, "كلمات المرور");
    }


    private async void Button_Click(object sender, EventArgs e)
    {
        if (sender is SimpleButton button)
        {
            try
            {
                ShowLoading(button.Name == "btn_backUp" ? "جارٍ عمل النسخة الاحتياطية..." : "جارٍ استعادة قاعدة البيانات...");

                if (button.Name == "btn_backUp")
                {
                    await HandleDatabaseBackupAsync();
                }
                else if (button.Name == "btn_Restor")
                {
                    await HandleDatabaseRestoreAsync();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"حدث خطأ: {ex.Message}");
            }
            finally
            {
                HideLoading();
            }
        }
    }

    private async Task HandleDatabaseBackupAsync()
    {
        using (SaveFileDialog saveFileDialog = new SaveFileDialog())
        {
            saveFileDialog.Filter = "Backup Files (*.bak)|*.bak";
            saveFileDialog.Title = "اختر مكان حفظ النسخة الاحتياطية";
            saveFileDialog.FileName = $"MyDatabaseBackup_{DateTime.Now:yyyyMMddHHmmss}.bak";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string backupFilePath = saveFileDialog.FileName;
                await BackupDatabaseAsync(backupFilePath);
                await SaveBackupPathToDatabaseAsync(backupFilePath);
                bool isSent = await SendBackupEmailAsync(backupFilePath);

                if (!isSent)
                    ShowErrorMessage("فشل إرسال النسخة الاحتياطية بالبريد الإلكتروني.");
                else
                    MessageBox.Show("تم إنشاء النسخة الاحتياطية وإرسالها بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                ShowInfoMessage("تم إلغاء عملية النسخ الاحتياطي.");
            }
        }
    }

    private async Task HandleDatabaseRestoreAsync()
    {
        try
        {
            string backupFilePath = await GetLastBackupPathFromDatabaseAsync();

            if (!string.IsNullOrEmpty(backupFilePath) && File.Exists(backupFilePath))
            {
                await RestoreDatabaseAsync(backupFilePath);
                ShowInfoMessage("تم استعادة قاعدة البيانات بنجاح من النسخة المحلية!");
            
                return;
            }

            backupFilePath = await DownloadLatestDatabaseBackupAsync();

            if (!string.IsNullOrEmpty(backupFilePath) && File.Exists(backupFilePath))
            {
                await RestoreDatabaseAsync(backupFilePath);
                ShowInfoMessage("تم استعادة قاعدة البيانات بنجاح من البريد الإلكتروني!");
            }
            else
            {
                ShowErrorMessage("لم يتم العثور على النسخة الاحتياطية محليًا أو عبر البريد الإلكتروني.");
            }
        }
        catch (Exception ex)
        {
            ShowErrorMessage($"حدث خطأ أثناء استعادة قاعدة البيانات: {ex.Message}");
        }
    }

    private async Task<string> GetLastBackupPathFromDatabaseAsync()
    {
        try
        {
            using var dbContext = new AppDbContext();
            var setting = await dbContext.Settings.FirstOrDefaultAsync();
            return setting?.FileDatabasePath;
        }
        catch (Exception ex)
        {
            ShowErrorMessage($"خطأ أثناء جلب مسار النسخة الاحتياطية: {ex.Message}");
            return null;
        }
    }

    private async Task SaveBackupPathToDatabaseAsync(string backupFilePath)
    {
        try
        {
            using var dbContext = new AppDbContext();
            var setting = await dbContext.Settings.FirstOrDefaultAsync();

            if (setting != null)
            {
                setting.FileDatabasePath = backupFilePath;
                dbContext.Settings.Update(setting);
            }
            else
            {
                setting = new Setting { FileDatabasePath = backupFilePath };
                await dbContext.Settings.AddAsync(setting);
            }

            await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            ShowErrorMessage($"خطأ أثناء حفظ مسار النسخة الاحتياطية: {ex.Message}");
        }
    }

    private async Task<string> DownloadLatestDatabaseBackupAsync()
    {
        try
        {
            using var dbContext = new AppDbContext();
            var setting = await dbContext.Settings.FirstOrDefaultAsync();
            if (setting == null) return null;

            string email = setting.EmailMain;
            string password = setting.PasswordEmail;
            string saveDirectory = "C:\\BackupFiles\\";

            if (!Directory.Exists(saveDirectory))
                Directory.CreateDirectory(saveDirectory);

            using var pop3Client = new Pop3Client();
            await pop3Client.ConnectAsync("pop.gmail.com", 995, true);
            await pop3Client.AuthenticateAsync(email, password);

            for (int i = pop3Client.Count - 1; i >= 0; i--)
            {
                var message = await pop3Client.GetMessageAsync(i);
                var attachment = message.Attachments.OfType<MimePart>()
                    .FirstOrDefault(att => att.FileName.EndsWith(".bak"));

                if (attachment != null)
                {
                    string backupFilePath = Path.Combine(saveDirectory, attachment.FileName);
                    using var fileStream = File.Create(backupFilePath);
                    await attachment.Content.DecodeToAsync(fileStream);
                    await pop3Client.DisconnectAsync(true);
                    return backupFilePath;
                }
            }

            await pop3Client.DisconnectAsync(true);
            return null;
        }
        catch (Exception ex)
        {
            ShowErrorMessage($"خطأ أثناء تنزيل النسخة الاحتياطية: {ex.Message}");
            return null;
        }
    }

    private async Task<bool> SendBackupEmailAsync(string backupFilePath)
    {
        try
        {
            using var dbContext = new AppDbContext();
            var setting = await dbContext.Settings.FirstOrDefaultAsync();
            if (setting == null || !File.Exists(backupFilePath)) return false;

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(setting.EmailMain, setting.PasswordEmail),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(setting.EmailMain),
                Subject = "Backup Database",
                Body = "إليك النسخة الاحتياطية لقاعدة البيانات.",
                IsBodyHtml = false
            };

            mailMessage.To.Add(setting.EmailMain);
            mailMessage.Attachments.Add(new Attachment(backupFilePath));

            await smtpClient.SendMailAsync(mailMessage);
            return true;
        }
        catch (Exception ex)
        {
            ShowErrorMessage($"خطأ أثناء إرسال النسخة الاحتياطية: {ex.Message}");
            return false;
        }
    }

    private async Task BackupDatabaseAsync(string backupFilePath)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;

        string backupQuery = $@"
                                   BACKUP DATABASE [{databaseName}]
                                   TO DISK = N'{backupFilePath}'
                                   WITH FORMAT, MEDIANAME = 'DatabaseBackup', NAME = 'Full Backup';";

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        using var command = new SqlCommand(backupQuery, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task RestoreDatabaseAsync(string backupFilePath)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
        string mdfPath = @$"C:\MyDataApp\Data\{databaseName}.mdf";
        string ldfPath = @$"C:\MyDataApp\Data\{databaseName}_log.ldf";

        string restoreQuery = $@"
                                    USE master;
                                    ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                                    DROP DATABASE [{databaseName}];
                                    RESTORE DATABASE [{databaseName}]
                                    FROM DISK = N'{backupFilePath}'
                                    WITH REPLACE,
                                    MOVE '{databaseName}' TO '{mdfPath}',
                                    MOVE '{databaseName}_log' TO '{ldfPath}';
                                    ALTER DATABASE [{databaseName}] SET MULTI_USER;";

        using var connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;");
        await connection.OpenAsync();
        using var command = new SqlCommand(restoreQuery, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async void Btn_save_Click(object sender, EventArgs e)
    {
        try
        {
            // عرض رسالة التحميل
            ShowLoading("جاري حفظ البيانات وإرسال البريد الإلكتروني...");
           

            using (var dbContext = new AppDbContext())
            {
                var setting = dbContext.Settings.FirstOrDefault();
                var accounts = dbContext.PasswordModels.Where(i => i.UserId == GetCurrentUser(dbContext).Id).ToList();

                if (setting == null || string.IsNullOrEmpty(setting.EmailMain) || string.IsNullOrEmpty(setting.PasswordEmail))
                {
                    MessageBox.Show("تفاصيل البريد الإلكتروني غير مكتملة في الإعدادات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    HideLoading(); // إخفاء رسالة التحميل
                    return;
                }

                if (accounts == null || !accounts.Any())
                {
                    MessageBox.Show("⚠️ لا يوجد بيانات لإرسالها في النسخة الاحتياطية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HideLoading(); // إخفاء رسالة التحميل
                    return;
                }

                var currentUser = GetCurrentUser(dbContext);
                if (currentUser == null || string.IsNullOrEmpty(currentUser.UserName))
                {
                    MessageBox.Show("المستخدم الحالي غير موجود أو بياناته غير مكتملة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    HideLoading(); // إخفاء رسالة التحميل
                    return;
                }

                var usersToEmail = new List<string> { setting.EmailMain, currentUser.UserName };

                await SendEmailsInParallelAsync(dbContext, usersToEmail, setting.EmailMain, setting.PasswordEmail);

            }
        }
        catch (Exception ex)
        {
            LogError(ex, "حدث خطأ أثناء حفظ البيانات وإرسال البريد.");
            MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // إخفاء رسالة التحميل بعد الانتهاء
            HideLoading();
        }
    }
    private async Task SendEmailsInParallelAsync(AppDbContext dbContext, List<string> recipientEmails, string senderEmail, string senderPassword)
    {
        try
        {
            var emailTasks = recipientEmails
                .Select(email => SendEmailWithBackupAsync(dbContext, email, senderEmail, senderPassword))
                .ToList();

            await Task.WhenAll(emailTasks);

            MessageBox.Show("تم إرسال البريد الإلكتروني بنجاح لجميع المستلمين.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            LogError(ex, "خطأ أثناء إرسال البريد الإلكتروني بشكل متوازي.");
            MessageBox.Show($"حدث خطأ أثناء إرسال البريد الإلكتروني: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private  User GetCurrentUser(AppDbContext dbContext)
    {
        try
        {
            return dbContext.Users.AsNoTracking().FirstOrDefault(x => x.UserState == true);
        }
        catch (Exception ex)
        {
            LogError(ex, "خطأ أثناء الحصول على المستخدم النشط.");
            MessageBox.Show($"حدث خطأ أثناء الحصول على المستخدم النشط: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
    }

    private async Task SendEmailWithBackupAsync(AppDbContext dbContext, string recipientEmail, string senderEmail, string senderPassword)
    {
        try
        {
            const string smtpServer = "smtp.gmail.com";
            const int smtpPort = 587;

            var currentUser = GetCurrentUser(dbContext);
            if (currentUser == null)
            {
                MessageBox.Show("المستخدم الحالي غير متوفر.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = dbContext.Users.AsNoTracking().FirstOrDefault(x => x.Id == currentUser.Id);
            string senderName = user?.FullName ?? "المستخدم";

            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(senderEmail, senderName);
                mail.To.Add(recipientEmail);
                mail.Subject = $"📁 نسخة احتياطية من بيانات حساباتك - {senderName}";

                string emailBody = $@"
                                           <html>
                                           <head>
                                               <style>
                                                   body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px; }}
                                                   .container {{ background: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1); text-align: center; max-width: 600px; margin: auto; }}
                                                   h2 {{ color: #4CAF50; font-size: 22px; }}
                                                   .info-box {{ background: #f9f9f9; padding: 15px; border-left: 5px solid #4CAF50; margin: 20px 0; text-align: left; }}
                                                   p {{ font-size: 16px; color: #333; line-height: 1.6; }}
                                                   .footer {{ font-size: 14px; color: #777; margin-top: 20px; }}
                                                   .alert {{ color: #D32F2F; font-weight: bold; text-align: center; }}
                                               </style>
                                           </head>
                                           <body>
                                               <div class='container'>
                                                   <h2>🔒 نسخة احتياطية لحساباتك</h2>
                                                   <p>مرحبًا <strong>{senderName}</strong>،</p>
                                                   <p>تم إنشاء نسخة احتياطية جديدة من بيانات حساباتك بنجاح. يُمكنك العثور على التفاصيل المرفقة في الملف.</p>
                                                   <div class='info-box'>
                                                       <p><strong>📌 المُرسل:</strong> {senderName}</p>
                                                       <p><strong>📧 بريد الراسل:</strong> {user?.UserName}</p>
                                                   </div>
                                                   <hr>
                                                   <p class='alert'>⚠️ يُرجى الاحتفاظ بهذا الملف في مكان آمن وعدم مشاركته مع أي شخص.</p>
                                                   <p class='footer'>مع أطيب التحيات،<br><strong>{senderName}</strong><br> فريق الدعم الفني</p>
                                               </div>
                                           </body>
                                           </html>";

                mail.Body = emailBody;
                mail.IsBodyHtml = true;

                var accounts = dbContext.PasswordModels.Where(i => i.UserId == currentUser.Id).ToList();
                if (!accounts.Any())
                {
                    MessageBox.Show("⚠️ لا يوجد بيانات لإرسالها في النسخة الاحتياطية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var stream = new MemoryStream())
                using (var writer = new StreamWriter(stream))
                {
                    writer.WriteLine("Account,Username,Password,Website,UserId,Name,Email");
                    foreach (var account in accounts)
                    {
                        writer.WriteLine($"{account.Account},{account.Username},{account.Password},{account.WebSite},{account.UserId},{user?.FullName},{user?.UserName}");
                    }
                    writer.Flush();
                    stream.Position = 0;

                    var attachment = new Attachment(stream, "PasswordAccountsBackup.csv", "text/csv");
                    mail.Attachments.Add(attachment);

                    using (var smtpClient = new SmtpClient(smtpServer, smtpPort))
                    {
                        smtpClient.Credentials = new NetworkCredential(senderEmail, senderPassword);
                        smtpClient.EnableSsl = true;
                        await smtpClient.SendMailAsync(mail).ConfigureAwait(false);
                    }
                }
            }

        }
        catch (Exception ex)
        {
            LogError(ex, $"خطأ أثناء إرسال البريد الإلكتروني إلى: {recipientEmail}.");
            MessageBox.Show($"حدث خطأ أثناء إرسال البريد الإلكتروني إلى: {recipientEmail}.\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    private void LogError(Exception ex, string customMessage)
    {
        string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ErrorLog.txt");
        using (var writer = new StreamWriter(logFilePath, true))
        {
            writer.WriteLine($"[{DateTime.Now}] {customMessage}");
            writer.WriteLine(ex.ToString());
            writer.WriteLine();
        }
    }

    private void ShowLoading(string message)
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => ShowLoading(message)));
            return;
        }
        this.loading.Visible = true;
        this.lbl_loading.Text = message;
    }

    private void HideLoading()
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(HideLoading));
            return;
        }
        this.loading.Visible = false;
        this.lbl_loading.Text = string.Empty;
    }

    private void ShowInfoMessage(string message)
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => ShowInfoMessage(message)));
            return;
        }
        var result = MessageBox.Show($"{message}\n\nسيتم إعادة تشغيل التطبيق لتطبيق التغييرات. هل ترغب في الاستمرار؟",
                                               "إعادة تشغيل التطبيق",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Information);

        if (result == DialogResult.Yes)
        {
            Application.Restart();
        }
    }

    private void ShowErrorMessage(string message)
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => ShowErrorMessage(message)));
            return;
        }
        MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private async void btn_logout_Click(object sender, EventArgs e)
    {
        try
        {
            using var appDbContext = new AppDbContext();
            var user = await appDbContext.Users.FirstOrDefaultAsync(x => x.UserState == true);

            if (user != null)
            {
                user.UserState = false;
                appDbContext.Entry(user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await appDbContext.SaveChangesAsync();
            }

            var setting = await appDbContext.Activations.FirstOrDefaultAsync();
            if (setting != null && !setting.ActiveSystem)
            {
                MessageBox.Show("النظام غير مفعل حاليًا. بعض المزايا قد تكون معطلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            var loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"حدث خطأ أثناء تسجيل الخروج: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }





    private void simpleButton1_Click(object sender, EventArgs e)
    {
        ContactForm contactForm = new ContactForm();
        contactForm.txt_massege.PlaceholderText = "..ادخل رسالتك";

        contactForm.ShowDialog();
    }




    private void pictureBox4_Click_1(object sender, EventArgs e)
    {
        var about = new About();
        about.Show();
    }



    private bool isInfoPersonalOpen = false; // تتبع حالة الصفحة الحالية

    private void pictureBox1_Click(object sender, EventArgs e)
    {
        if (isInfoPersonalOpen)
        {
            CloseContent();
            LoadContent(this.pnl_person, "");
            isInfoPersonalOpen = false;
            return;
        }

        using var dbContext = new AppDbContext();
        var userActive = dbContext.Users
            .AsNoTracking()
            .Where(x => x.UserState)
            .Select(x => new
            {
                x.UserName,
                x.FullName,
                x.Password,
                x.Image
            })
            .SingleOrDefault();

        if (userActive == null)
            return;

        infoPersonal = new InfoPersonal
        {
            txt_email = { Text = userActive.UserName },
            txt_name = { Text = userActive.FullName },
            txt_pass = { Text = userActive.Password },
            upload_image = { Text = userActive.UserName }
        };

        if (userActive.Image?.Length > 0)
        {
            using var ms = new MemoryStream(userActive.Image);
            var userImage = Image.FromStream(ms);

            // تحديث الصورة فقط إذا كانت مختلفة عن الحالية
            if (pictureBox1.Image == null || !pictureBox1.Image.Equals(userImage))
            {
                infoPersonal.upload_image.Image = userImage;
                pictureBox1.Image = userImage;
            }
        }

        LoadContent(infoPersonal.pnl_info, "الصفحة الشخصية");
        isInfoPersonalOpen = true;
    }

    // دالة لإغلاق الصفحة الحالية
    private void CloseContent()
    {
        infoPersonal?.pnl_info.Hide();
    }

}