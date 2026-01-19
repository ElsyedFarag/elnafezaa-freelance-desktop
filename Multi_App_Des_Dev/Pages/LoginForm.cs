using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using Multi_App_Des_Dev.Properties;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class LoginForm : Form
    {
        // استيراد مكتبات Windows API لتحريك الفورم
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("User32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private Main _mainForm;

        public LoginForm()
        {
            InitializeComponent();
            ConfigureForm();
        }
        private void ConfigureForm()
        {
            this.FormBorderStyle = FormBorderStyle.None; // إزالة شريط العنوان
            this.MouseDown +=LoginForm_MouseDown; ; // ربط الحدث لتحريك الفورم
        }

        private void LoginForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture(); // تحرير التحكم بالماوس
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0); // تحريك النافذة
            }
        }

        private async void btn_login_Click(object sender, EventArgs e)
        {
            try
            {
                // الحصول على البيانات المدخلة من المستخدم
                string username = txt_username.Text.Trim();
                string password = txt_password.Text.Trim();

                // التحقق من إدخال اسم المستخدم وكلمة المرور
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("اسم المستخدم وكلمة المرور مطلوبة.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var _dbContext = new AppDbContext())
                {
                    // البحث عن المستخدم بناءً على اسم المستخدم وكلمة المرور
                    var user = await _dbContext.Users.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.UserName == username && x.Password == password);

                    // التحقق من وجود الإعدادات
                    var setting = await _dbContext.Activations.AsNoTracking().FirstOrDefaultAsync();


                    // التحقق من صحة بيانات تسجيل الدخول
                    if (user != null && setting != null)
                    {
                        // التحقق من حالة الحساب
                        if (!user.UserActive)
                        {
                            MessageBox.Show(
                                "تم إيقاف حسابك.\nالرجاء التواصل مع المسؤول لإعادة تفعيله.",
                                "خطأ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            return;
                        }


                        // تحديث حالة المستخدم إلى "نشط"
                        user.UserState = true;
                        _dbContext.Entry(user).State = EntityState.Modified;
                        await _dbContext.SaveChangesAsync();

                        // إعداد الشاشة الرئيسية
                        LoadMainForm(user, setting);

                        // إغلاق نافذة تسجيل الدخول
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // عرض رسالة خطأ احترافية
                MessageBox.Show($"حدث خطأ أثناء عملية تسجيل الدخول: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMainForm(User user, Activation setting)
        {
            // إنشاء الشاشة الرئيسية
            _mainForm = new Main
            {
                Enabled = true
            };

            // تعيين بيانات المستخدم
            SetUserDetails(user);

            if (!setting.ActiveSystem)
            {
                var timeRemaining = setting.TrialEndDate - DateTime.Now;

                if (timeRemaining?.TotalMinutes > 0)
                {
                    _mainForm.lbl_status.Text = $"باقي {timeRemaining.Value.Days} يوم {timeRemaining.Value.Hours} ساعة {timeRemaining.Value.Minutes} دقيقة";
                    _mainForm.btn_users.Enabled = (user.Role == Role.Admin);

                }
                else
                {
                    _mainForm.lbl_status.Text = "انتهت الفترة التجريبية. الرجاء تفعيل النظام.";
                    _mainForm.btn_users.Enabled = false;
                    _mainForm.btn_main.Enabled = false;
                    _mainForm.btn_pass.Enabled = false;
                }
            }
            else
            {
                _mainForm.btn_users.Enabled = (user.Role == Role.Admin);
                _mainForm.btn_main.Enabled = true;
                _mainForm.btn_pass.Enabled = true;
            }

            // عرض الشاشة الرئيسية
            _mainForm.Show();
        }

        /// <summary>
        /// تعيين بيانات المستخدم في الشاشة الرئيسية.
        /// </summary>
        private void SetUserDetails(User user)
        {
            if (user.Image != null && user.Image.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(user.Image))
                {
                    _mainForm.pictureBox1.Image = Image.FromStream(ms);
                }
            }

            _mainForm.lbl_name.Text = user.FullName;
            _mainForm.lbl_role.Text = user.Role == 0 ? "مدير" : "مستخدم";
            _mainForm.lbl_hello.Text = user.FullName;
        }






        private void btn_close_Click(object sender, EventArgs e)
        {
            // إنهاء التطبيق
            Application.Exit();
        }

        private async void LoginForm_Load(object sender, EventArgs e)
        {
            await LoadUsernamesAsync();
        }
        private async Task LoadUsernamesAsync()
        {
            try
            {
                using var dbContext = new AppDbContext();
                var usernames = await dbContext.Users.Select(u => u.UserName).ToListAsync();

                txt_username.Properties.Items.Clear(); // مسح البيانات القديمة
                txt_username.Properties.Items.AddRange(usernames); // إضافة البيانات الجديدة

                // تعيين أول عنصر بشكل افتراضي إذا كانت القائمة تحتوي على عناصر
                if (txt_username.Properties.Items.Count > 0)
                {
                    txt_username.SelectedIndex = 0;
                }
                // ✅ تمكين التنبؤ عند الكتابة
                txt_username.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
                txt_username.Properties.AutoComplete = true;
                txt_username.Properties.ImmediatePopup = true;

             

                // ✅ تنسيق النص وجعله في المنتصف
                txt_username.Properties.Appearance.Font = new Font("Tahoma", 18, FontStyle.Regular);

                txt_username.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                // ✅ تخصيص القائمة المنسدلة
                txt_username.Properties.AppearanceDropDown.Font = new Font("Arial", 12, FontStyle.Bold);
                txt_username.Properties.AppearanceDropDown.ForeColor = Color.Black;
                txt_username.Properties.AppearanceDropDown.BackColor = Color.WhiteSmoke;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"حدث خطأ أثناء تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
