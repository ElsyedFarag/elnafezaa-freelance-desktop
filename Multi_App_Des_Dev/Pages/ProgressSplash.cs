using DevExpress.XtraSplashScreen;
using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class ProgressSplash : SplashScreen
    {
        private Main main;
        private LoginForm loginForm;
        private AddUser addUser;
        private DatabaseInitializer _databaseInitializer;
        public ProgressSplash()
        {
            InitializeComponent();
            this.labelCopyright.Text = $"Copyright © 1998-{DateTime.Now.Year}";
            // Initialize DatabaseInitializer
            _databaseInitializer = new DatabaseInitializer();

            _ = InitializeDatabaseAsync();


            timer1.Interval = 4000;
            timer1.Start();
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                // Call DatabaseInitializer to handle the database initialization
                await _databaseInitializer.InitializeDatabaseAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء إعداد قاعدة البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit(); // إغلاق البرنامج عند حدوث الخطأ
            }
        }
        private async void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            await PerformDatabaseInitializationAsync();
            await ShowMainFormOrLoginForm();
        }

        private async Task PerformDatabaseInitializationAsync()
        {
            try
            {
                await InitializeDatabaseAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit(); // إغلاق البرنامج عند حدوث الخطأ
            }
        }

        private async Task ShowMainFormOrLoginForm()
        {
            try
            {
                main = new Main();
                loginForm = new LoginForm();

                using (var dbContext = new AppDbContext())
                {
                    // 🔹 التحقق مما إذا كانت قاعدة البيانات تحتوي على مستخدمين
                    bool hasUsers = await dbContext.Users.AnyAsync();

                    if (!hasUsers)
                    {
                        this.Hide();
                        addUser = new AddUser
                        {
                            btn_del = { Visible = false },
                            btn_edit = { Visible = false },
                            active = { Visible = false },
                            bunifuLabel5 = { Visible = false },
                            bunifuLabel6 = { Visible = false },
                            bunifuLabel7 = { Visible = false },
                            group = { Height = 380 },
                            Height = 445,
                            btn_add = { Width = 345, Location = new System.Drawing.Point(15, 309) }
                        };
                        addUser.btn_exit.Click +=(e, send) =>
                        {
                            Application.Exit();
                        };
                        addUser.btn_add.Click += Btn_add_Click;

                        // 🔹 فتح نافذة إضافة مستخدم جديد
                        var result = addUser.ShowDialog();

                        // ✅ بعد إغلاق نافذة الإضافة، عرض صفحة تسجيل الدخول
                        loginForm.Show();
                        return;
                    }

                    // 🔹 جلب بيانات المستخدم النشط وحالة النظام
                    var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserState && x.UserActive);
                    var setting = await dbContext.Activations.AsNoTracking().FirstOrDefaultAsync();

                    if (user != null && setting != null)
                    {
                        if (user.Image != null && user.Image.Length > 0)
                        {
                            using (MemoryStream ms = new MemoryStream(user.Image))
                            {
                                main.pictureBox1.Image = Image.FromStream(ms);
                            }
                        }
                        // ✅ تم العثور على مستخدم نشط، الانتقال إلى الواجهة الرئيسية
                        main.lbl_name.Text = user.FullName;
                        main.lbl_role.Text = user.Role == Role.Admin ? "مدير" : "مستخدم";
                        main.lbl_hello.Text = user.FullName;
                        main.btn_users.Enabled = user.Role == Role.Admin;

                        if (!setting.ActiveSystem)
                        {
                            // 🔹 حساب الوقت المتبقي في الفترة التجريبية
                            var timeRemaining = setting.TrialEndDate - DateTime.Now;
                            bool isTrialActive = timeRemaining?.TotalMinutes > 0;

                            main.lbl_status.Text = isTrialActive
                                ? $"باقي {timeRemaining.Value.Days} يوم {timeRemaining.Value.Hours} ساعة {timeRemaining.Value.Minutes} دقيقة"
                                : "انتهت الفترة التجريبية. الرجاء تفعيل النظام.";

                            main.btn_users.Enabled = isTrialActive && (user.Role == Role.Admin);
                            main.btn_main.Enabled = isTrialActive;
                            main.btn_pass.Enabled = isTrialActive;
                        }
                        else
                        {
                            main.btn_users.Enabled = user.Role == Role.Admin;
                            main.btn_main.Enabled = true;
                            main.btn_pass.Enabled = true;
                        }

                        main.Show();
                    }
                    else
                    {
                        // ❌ لم يتم العثور على مستخدم نشط، فتح شاشة تسجيل الدخول
                        loginForm.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }

            Hide();
        }

        private async void Btn_add_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    // 🔹 التحقق من صحة البيانات المدخلة
                    if (!string.IsNullOrEmpty(ValidationFields(addUser)))
                    {
                        MessageBox.Show(ValidationFields(addUser), "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 🔹 التحقق مما إذا كان البريد الإلكتروني مستخدمًا مسبقًا
                    bool emailExists = await dbContext.Users.AnyAsync(u => u.UserName == addUser.txt_user.Text);
                    if (emailExists)
                    {
                        MessageBox.Show("البريد الإلكتروني مسجل مسبقًا. الرجاء استخدام بريد آخر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 🔹 إنشاء مستخدم جديد
                    var newUser = new User
                    {
                        FullName = addUser.txt_name.Text,
                        UserName = addUser.txt_user.Text,
                        Password = addUser.txt_pass.Text,  // من الأفضل تشفير كلمة المرور
                        Role = addUser.txt_role.Text == "مدير" ? Role.Admin : Role.Admin, // تصحيح الخطأ هنا
                        UserActive = true
                    };

                    dbContext.Users.Add(newUser);
                    await dbContext.SaveChangesAsync();

                    MessageBox.Show("تمت الاضافة  بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ إغلاق النافذة مع إرجاع DialogResult.OK
                    addUser.DialogResult = DialogResult.OK;
                    addUser.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"⚠️ حدث خطأ أثناء إضافة المستخدم:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private string ValidationFields(AddUser addUser)
        {
            if (string.IsNullOrWhiteSpace(addUser.txt_name.Text))
                return "الرجاء إدخال اسم المستخدم.";
            if (string.IsNullOrWhiteSpace(addUser.txt_user.Text))
                return "الرجاء إدخال البريد الالكترونى.";
            // تحقق من صحة البريد الإلكتروني
            if (!Regex.IsMatch(addUser.txt_user.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "الرجاء إدخال بريد إلكتروني صحيح.";
            if (string.IsNullOrWhiteSpace(addUser.txt_pass.Text))
                return "الرجاء إدخال كلمة المرور.";
            if (string.IsNullOrWhiteSpace(addUser.txt_name.Text))
                return "الرجاء إدخال الاسم الكامل.";
            return string.Empty;
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var about = new About();
            about.Show();
        }
    }
}
