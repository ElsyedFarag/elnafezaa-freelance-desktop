using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bunifu.UI.WinForms;
using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;

namespace Multi_App_Des_Dev.Pages
{
    public partial class UserForm : Form
    {
        private readonly AddUser addUser = new AddUser();
        private EventHandler currentUpdateEventHandler;
        private EventHandler currentDeleteEventHandler;

        public UserForm()
        {
            InitializeComponent();
            LoadPasswordDataAsync();
        }

        private async Task LoadPasswordDataAsync()
        {
            try
            {
                List<User> passwords;
                using (var dbContext = new AppDbContext())
                {
                    var currentUser = await dbContext.Users.FirstOrDefaultAsync(x => x.UserState == true);
                    if (currentUser == null)
                    {
                        MessageBox.Show("لم يتم العثور على المستخدم الحالي.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    passwords = await dbContext.Users
                        .AsNoTracking()
                        .ToListAsync();
                }

                if (passwords == null || passwords.Count == 0)
                {
                    return;
                }

                if (dataGUser.InvokeRequired)
                {
                    dataGUser.Invoke(new Action(() =>
                    {
                        BindDataToGrid(passwords);
                    }));
                }
                else
                {
                    BindDataToGrid(passwords);
                }
            }
            catch (DbUpdateException dbEx)
            {
                LogError(dbEx, "خطأ في قاعدة البيانات.");
                MessageBox.Show("حدث خطأ أثناء تحديث قاعدة البيانات. يرجى المحاولة لاحقًا.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء تحميل البيانات.");
                MessageBox.Show($"خطأ أثناء تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataToGrid(List<User> users)
        {
            dataGUser.DataSource = users;
        }


        private void OpenPasswordDialog(User passMode)
        {
            try
            {
                ConfigurePasswordDialog(passMode);
                addUser.txt_user.ReadOnly = true;
                if (passMode.Id == 1) { addUser.btn_del.Enabled = false; addUser.txt_user.ReadOnly = false; }


                addUser.ShowDialog();
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء فتح نافذة الحوار.");
                MessageBox.Show($"خطأ أثناء فتح نافذة الحوار: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurePasswordDialog(User passMode)
        {
            addUser.group.Text = "العمليات على المستخدمين";
            addUser.btn_del.Enabled = true;
            addUser.btn_edit.Enabled = true;
            addUser.btn_add.Enabled = false;
            if (passMode.UserActive)
            {
                addUser.active.Checked = true;
            }
            else { addUser.active.Checked = false; }
            PopulateFields(passMode);

            ManageEventHandlers(passMode);
        }

        private void PopulateFields(User passMode)
        {
            addUser.txt_pass.Text = passMode?.Password ?? string.Empty;
            addUser.txt_name.Text = passMode?.FullName ?? string.Empty;
            addUser.txt_role.Text = passMode?.Role == Model.Role.Admin ? "مدير" : "مستخدم" ?? string.Empty;
            addUser.txt_user.Text = passMode?.UserName ?? string.Empty;
        }

        private void ManageEventHandlers(User passMode)
        {
            UnsubscribeEventHandlers();

            currentUpdateEventHandler = async (sender, e) => await UpdatePasswordAsync(passMode);
            currentDeleteEventHandler = async (sender, e) => await DeletePasswordAsync(passMode);

            addUser.btn_edit.Click += currentUpdateEventHandler;
            addUser.btn_del.Click += currentDeleteEventHandler;
        }

        private void UnsubscribeEventHandlers()
        {
            if (currentUpdateEventHandler != null)
                addUser.btn_edit.Click -= currentUpdateEventHandler;

            if (currentDeleteEventHandler != null)
                addUser.btn_del.Click -= currentDeleteEventHandler;
        }

        private async Task UpdatePasswordAsync(User passMode)
        {
            try
            {
                var validationMessage = ValidationFields(addUser);
                if (!string.IsNullOrEmpty(validationMessage))
                {
                    MessageBox.Show(validationMessage, "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                passMode.Password = addUser.txt_pass.Text;
                passMode.UserName = addUser.txt_user.Text;
                passMode.Role = addUser.txt_role.Text == "مدير" ? Model.Role.Admin : Model.Role.User;
                passMode.FullName = addUser.txt_name.Text;
                if (addUser.active.Checked == true)
                {
                    passMode.UserActive = true;
                }
                else
                {
                    passMode.UserActive = false;

                }

                using (var dbContext = new AppDbContext())
                {
                    dbContext.Users.Update(passMode);
                    await dbContext.SaveChangesAsync();

                    addUser.Close();

                    RefreshData();
                    // MessageBox.Show("تم تحديث الحساب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء تعديل الحساب.");
                MessageBox.Show($"خطأ أثناء تعديل الحساب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DeletePasswordAsync(User passMode)
        {
            try
            {
                var confirmation = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الحساب؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmation == DialogResult.Yes)
                {
                    using (var dbContext = new AppDbContext())
                    {
                        dbContext.Users.Remove(passMode);
                        await dbContext.SaveChangesAsync();

                        addUser.Close();

                        RefreshData();
                        // MessageBox.Show("تم حذف الحساب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء حذف الحساب.");
                MessageBox.Show($"خطأ أثناء حذف الحساب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            AddUser addNew = new();
            addNew.btn_del.Enabled = false;
            addNew.btn_edit.Enabled = false;

            addNew.btn_add.Click += async (s, ev) =>
            {
                try
                {
                    var validationMessage = ValidationFields(addNew);
                    if (!string.IsNullOrEmpty(validationMessage))
                    {
                        MessageBox.Show(validationMessage, "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                    var newAccount = new User
                    {
                        FullName = addNew.txt_name.Text.Trim(),
                        UserName = addNew.txt_user.Text.Trim(),
                        Role = addNew.txt_role.Text == "مدير" ? Model.Role.Admin : Model.Role.User,
                        Password = addNew.txt_pass.Text.Trim(),
                        UserActive = addNew.active.Checked ? true : false,
                    };

                    using (var dbContext = new AppDbContext())
                    {
                        var existingUser = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserName == newAccount.UserName);
                        if (existingUser != null)
                        {
                            MessageBox.Show($"حدث خطأ أثناء إضافة الحساب. اسم المستخدم '{newAccount.UserName}' مسجل بالفعل.",
                                             "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        dbContext.Users.Add(newAccount);
                        await dbContext.SaveChangesAsync();

                        foreach (var txt in addNew.Controls.OfType<System.Windows.Controls.TextBox>())
                        {
                            txt.Clear();
                        }

                        addNew.Close();

                        RefreshData();

                        MessageBox.Show("تم إضافة الحساب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    LogError(ex, "خطأ أثناء إضافة الحساب.");
                    MessageBox.Show($"خطأ أثناء إضافة الحساب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            addNew.ShowDialog();
        }

        private void RefreshData()
        {
            dataGUser.DataSource = null;
            LoadPasswordDataAsync();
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

        private void LogError(Exception ex, string message)
        {
            // إضافة تسجيل الأخطاء في ملف أو قاعدة بيانات.
            File.AppendAllText("errors.log", $"{DateTime.Now}: {message}\n{ex}\n\n");
        }

        private async void dataGUser_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    var userSign = await dbContext.Users.FirstOrDefaultAsync(x => x.UserState == true);
                    if (userSign != null)
                    {
                        var hitTest = dataGUser.HitTest(e.X, e.Y);
                        if (hitTest.RowIndex >= 0 && hitTest.ColumnIndex >= 0)
                        {
                            // جلب القيمة من عمود "Id" في الصف المحدد
                            var idValue = dataGUser.Rows[hitTest.RowIndex].Cells["Id"].Value as int?;
                            if (idValue.HasValue)
                            {
                                var account = await dbContext.Users
                                    .FirstOrDefaultAsync(x => x.Id == idValue.Value);
                                if (account != null)
                                {
                                    OpenPasswordDialog(account);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء معالجة حدث الفأرة.");
                MessageBox.Show($"خطأ أثناء معالجة حدث الفأرة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
