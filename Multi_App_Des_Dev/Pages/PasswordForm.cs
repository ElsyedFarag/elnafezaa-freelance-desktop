using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using System.Text.RegularExpressions;
using Bunifu.UI.WinForms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class PasswordForm : Form
    {
        private readonly EditPassword editPassword = new EditPassword();
        private EventHandler currentUpdateEventHandler;
        private EventHandler currentDeleteEventHandler;

        public PasswordForm()
        {
            InitializeComponent();
            LoadPasswordDataAsync();
        }

        // تحميل البيانات بشكل غير متزامن
        private async Task LoadPasswordDataAsync()
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    var currentUser = await dbContext.Users
                        .FirstOrDefaultAsync(x => x.UserState == true)
                        .ConfigureAwait(false);

                    if (currentUser == null)
                    {
                        MessageBox.Show("لم يتم العثور على المستخدم الحالي.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    List<PasswordModel> passwords;

                    if (currentUser.Role == Role.Admin)
                    {
                        passwords = await dbContext.PasswordModels
                            .AsNoTracking()
                            .ToListAsync()
                            .ConfigureAwait(false);
                    }
                    else
                    {
                        passwords = await dbContext.PasswordModels
                            .AsNoTracking()
                            .Where(x => x.UserId == currentUser.Id)
                            .ToListAsync()
                            .ConfigureAwait(false);
                    }

                    if (passwords == null || passwords.Count == 0)
                    {
                        return;
                    }

                    // تحديث DataGrid على الـ UI Thread
                    if (dataGrid.InvokeRequired && dataGrid != null)
                    {
                        dataGrid.Invoke(new Action(() => dataGrid.DataSource = passwords));
                    }
                    else
                    {
                        dataGrid.DataSource = passwords;
                    }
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




        private void OpenPasswordDialog(PasswordModel passMode)
        {
            try
            {
                ConfigurePasswordDialog(passMode);
                editPassword.ShowDialog();
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء فتح نافذة الحوار.");
                MessageBox.Show($"خطأ أثناء فتح نافذة الحوار: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurePasswordDialog(PasswordModel passMode)
        {
            editPassword.lbl_title.Text = "العمليات على الحسابات";
            editPassword.btn_delete.Enabled = true;
            editPassword.btn_edit.Enabled = true;
            editPassword.btn_add.Enabled = false;

            PopulateFields(passMode);
            ManageEventHandlers(passMode);
        }

        private void PopulateFields(PasswordModel passMode)
        {
            editPassword.txt_account.Text = passMode?.Account ?? string.Empty;
            editPassword.txt_password.Text = passMode?.Password ?? string.Empty;
            editPassword.txt_website.Text = passMode?.WebSite ?? string.Empty;
            editPassword.txt_username.Text = passMode?.Username ?? string.Empty;
        }

        private void ManageEventHandlers(PasswordModel passMode)
        {
            UnsubscribeEventHandlers();

            currentUpdateEventHandler = async (sender, e) => await UpdatePasswordAsync(passMode);
            currentDeleteEventHandler = async (sender, e) => await DeletePasswordAsync(passMode);

            editPassword.btn_edit.Click += currentUpdateEventHandler;
            editPassword.btn_delete.Click += currentDeleteEventHandler;
        }

        private void UnsubscribeEventHandlers()
        {
            if (currentUpdateEventHandler != null)
                editPassword.btn_edit.Click -= currentUpdateEventHandler;

            if (currentDeleteEventHandler != null)
                editPassword.btn_delete.Click -= currentDeleteEventHandler;
        }

        private async Task UpdatePasswordAsync(PasswordModel passMode)
        {
            try
            {
                if (!string.IsNullOrEmpty(ValidationFields(editPassword)))
                {
                    MessageBox.Show(ValidationFields(editPassword), "تحقق من الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                passMode.Account = editPassword.txt_account.Text;
                passMode.Password = editPassword.txt_password.Text;
                passMode.WebSite = editPassword.txt_website.Text;
                passMode.Username = editPassword.txt_username.Text;

                using (var dbContext = new AppDbContext())
                {
                    dbContext.PasswordModels.Update(passMode);
                    await dbContext.SaveChangesAsync();
                    editPassword.Close();
                    RefreshData();
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء تعديل الحساب.");
                MessageBox.Show($"خطأ أثناء تعديل الحساب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DeletePasswordAsync(PasswordModel passMode)
        {
            try
            {
                var confirmation = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الحساب؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmation == DialogResult.Yes)
                {
                    using (var dbContext = new AppDbContext())
                    {
                        dbContext.PasswordModels.Remove(passMode);
                        await dbContext.SaveChangesAsync();
                        editPassword.Close();
                        RefreshData();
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
            EditPassword addNew = new EditPassword();

            addNew.btn_add.Click += async (s, ev) =>
            {
                try
                {
                    if (!string.IsNullOrEmpty(ValidationFields(addNew)))
                    {
                        MessageBox.Show(ValidationFields(addNew), "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newAccount = new PasswordModel
                    {
                        Account = addNew.txt_account.Text.Trim(),
                        WebSite = addNew.txt_website.Text.Trim(),
                        Username = addNew.txt_username.Text.Trim(),
                        Password = addNew.txt_password.Text.Trim(),
                        UserId = GetCurrentUser().Id
                    };

                    using (var dbContext = new AppDbContext())
                    {
                        dbContext.PasswordModels.Add(newAccount);
                        await dbContext.SaveChangesAsync();

                        foreach (var txt in addNew.Controls.OfType<TextBox>())
                        {
                            txt.Clear();
                        }

                        addNew.Close();
                        RefreshData();
                        //  MessageBox.Show("تم إضافة الحساب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    LogError(ex, "خطأ أثناء إضافة الحساب.");
                    MessageBox.Show($"حدث خطأ أثناء إضافة الحساب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            addNew.ShowDialog();
        }

        private string ValidationFields(EditPassword editPassword)
        {
            if (string.IsNullOrWhiteSpace(editPassword.txt_username.Text))
            {
                return "يرجى إدخال اسم المستخدم.";
            }
            if (string.IsNullOrWhiteSpace(editPassword.txt_account.Text))
            {
                return "يرجى إدخال الحساب.";
            }
            if (string.IsNullOrWhiteSpace(editPassword.txt_password.Text))
            {
                return "يرجى إدخال كلمة المرور.";
            }
            if (string.IsNullOrWhiteSpace(editPassword.txt_website.Text))
            {
                return "يرجى إدخال الموقع الإلكتروني.";
            }

            // تحقق مما إذا كان الإدخال رابط موقع صالح
            if (!IsValidUrl(editPassword.txt_website.Text))
            {
                return "يرجى إدخال رابط موقع إلكتروني صالح.";
            }

            return null;
        }

        // دالة للتحقق من صحة الرابط
        private bool IsValidUrl(string url)
        {
            string pattern = @"^(https?:\/\/)?(www\.)?([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}(\S*)?$";
            return Regex.IsMatch(url, pattern);
        }

        private User GetCurrentUser()
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    var userActive = dbContext.Users.FirstOrDefault(x => x.UserState == true);
                    return userActive;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء الحصول على المستخدم النشط.");
                MessageBox.Show($"حدث خطأ أثناء الحصول على المستخدم النشط: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void RefreshData()
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    dataGrid.DataSource = null;
                    var userActive = dbContext.Users.AsNoTracking().FirstOrDefault(x => x.UserState == true);
                    var passwords = dbContext.PasswordModels.Where(x => x.UserId == userActive.Id).AsNoTracking().ToList();
                    dataGrid.DataSource = passwords;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء تحديث البيانات.");
                MessageBox.Show($"حدث خطأ أثناء تحديث البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btn_reload_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadPasswordDataAsync();
            }
            catch (Exception ex)
            {
                LogError(ex, "حدث خطأ أثناء إعادة تحميل البيانات.");
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    if (!dbContext.PasswordModels.Any())
                    {
                        MessageBox.Show("لا توجد أي حسابات لحذفها.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var confirmResult = MessageBox.Show(
                        "هل أنت متأكد أنك تريد حذف جميع الحسابات؟",
                        "تأكيد الحذف",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmResult == DialogResult.Yes)
                    {
                        dbContext.PasswordModels.RemoveRange(dbContext.PasswordModels);
                        dbContext.SaveChanges();
                        RefreshData();
                        MessageBox.Show("تم حذف جميع الحسابات بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "خطأ أثناء حذف الحسابات.");
                MessageBox.Show($"حدث خطأ أثناء حذف الحسابات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private async void dataGrid_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                using (var dbContext = new AppDbContext())
                {
                    var userSign = await dbContext.Users.FirstOrDefaultAsync(x => x.UserState == true);
                    if (userSign != null)
                    {
                        var hitTest = dataGrid.HitTest(e.X, e.Y);
                        if (hitTest.RowIndex >= 0 && hitTest.ColumnIndex >= 0)
                        {
                            // جلب القيمة من عمود "Id" في الصف المحدد
                            var idValue = dataGrid.Rows[hitTest.RowIndex].Cells["Id"].Value as int?;
                            if (idValue.HasValue)
                            {
                                var account = await dbContext.PasswordModels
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