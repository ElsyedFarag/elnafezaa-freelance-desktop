using Multi_App_Des_Dev.Data;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class InfoPersonal : Form
    {
        bool _isRemoveImage = false;
        public InfoPersonal()
        {
            InitializeComponent();
        }



        private string ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txt_email.Text))
                return "الرجاء إدخال البريد الإلكتروني.";
            if (string.IsNullOrWhiteSpace(txt_name.Text))
                return "الرجاء إدخال الاسم الكامل.";
            if (string.IsNullOrWhiteSpace(txt_pass.Text))
                return "الرجاء إدخال كلمة المرور.";
            return string.Empty;
        }

  

  


        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            var about = new About();
            about.Show();
        }

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            var validationMessage = ValidateFields();
            if (!string.IsNullOrEmpty(validationMessage))
            {
                MessageBox.Show(validationMessage, "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var appDbContext = new AppDbContext();
                var userOld = appDbContext.Users.SingleOrDefault(x => x.UserState);

                if (userOld == null)
                {
                    MessageBox.Show("لم يتم العثور على المستخدم النشط.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                bool isUpdated = false;

                // ✅ حل مشكلة GDI+ عند حفظ الصورة
                if (upload_image.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (Bitmap bmp = new Bitmap(upload_image.Image)) // إنشاء نسخة جديدة للصورة
                        {
                            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // حفظ كـ PNG
                        }
                        var imageBytes = ms.ToArray();

                        if (userOld.Image == null || !userOld.Image.SequenceEqual(imageBytes))
                        {
                            userOld.Image = imageBytes;
                            isUpdated = true;
                        }
                    }
                }

                if (userOld.FullName != txt_name.Text)
                {
                    userOld.FullName = txt_name.Text;
                    isUpdated = true;
                }

                if (userOld.UserName != txt_email.Text)
                {
                    userOld.UserName = txt_email.Text;
                    isUpdated = true;
                }

                if (userOld.Password != txt_pass.Text)
                {
                    userOld.Password = txt_pass.Text;
                    isUpdated = true;
                }


                if (_isRemoveImage)
                {
                    userOld.Image = null;
                }

                userOld.UserState = true;
                appDbContext.Users.Update(userOld);
                appDbContext.SaveChanges();

                MessageBox.Show("تم تغيير المعلومات الشخصية. سيتم إعادة تشغيل التطبيق لتطبيق التغييرات.",
                                "إعادة تشغيل التطبيق",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                Application.Restart();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء حفظ البيانات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_upload_Click_1(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "ملفات الصور|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "اختر صورة"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ✅ حل مشكلة احتجاز ملف الصورة باستخدام MemoryStream
                    using (var stream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read))
                    {
                        upload_image.Image?.Dispose(); // تحرير الصورة السابقة إن وجدت
                        upload_image.Image = Image.FromStream(stream);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء تحميل الصورة:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_del_Click_1(object sender, EventArgs e)
        {

            upload_image.Image?.Dispose(); // تحرير الذاكرة قبل إزالتها
            upload_image.Image = null;
            _isRemoveImage = true;
        }
    }
}
