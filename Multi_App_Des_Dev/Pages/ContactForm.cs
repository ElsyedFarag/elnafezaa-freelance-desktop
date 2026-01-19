

using DevExpress.Mvvm.POCO;
using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class ContactForm : Form
    {
        private string attachedFilePath = ""; // لتخزين مسار الملف المرفق

        public ContactForm()
        {
            InitializeComponent();
        }

        private async void send_Click(object sender, EventArgs e)
        {
            try
            {
                using var appDbContext = new AppDbContext();

                var user = await appDbContext.Users.FirstOrDefaultAsync(x => x.UserState == true);
                var settings = await appDbContext.Settings.FirstOrDefaultAsync();

                if (user == null)
                {
                    MessageBox.Show("❌ لم يتم العثور على مستخدم نشط!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (settings == null)
                {
                    MessageBox.Show("⚠️ لم يتم العثور على إعدادات البريد الإلكتروني!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string emailSender = settings.EmailMain;
                string emailPassword = settings.PasswordEmail;
                string messageText = txt_massege.Text.Trim();

                if (string.IsNullOrWhiteSpace(messageText))
                {
                    MessageBox.Show("⚠️ لا يمكن إرسال رسالة فارغة!", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string smtpServer = "smtp.gmail.com";
                int smtpPort = 587;

                string htmlMessage = $@"
                                        <html>
                                        <head>
                                            <style>
                                                body {{
                                                    font-family: Arial, sans-serif;
                                                    background-color: #f4f4f4;
                                                    padding: 20px;
                                                }}
                                                .container {{
                                                    background: #ffffff;
                                                    padding: 20px;
                                                    border-radius: 8px;
                                                    box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
                                                    text-align: center;
                                                }}
                                                h2 {{
                                                    color: #4CAF50;
                                                }}
                                                p {{
                                                    font-size: 16px;
                                                    color: #333;
                                                }}
                                            </style>
                                        </head>
                                        <body>
                                            <div class='container'>
                                                <h2>📩 رسالة جديدة</h2>
                                                <p>{messageText}</p>
                                                <hr>
                                                <p><b>مرسلة من:</b> {user.UserName}</p>
                                            </div>
                                        </body>
                                        </html>
                                    ";

                using var mail = new System.Net.Mail.MailMessage
                {
                    From = new System.Net.Mail.MailAddress(emailSender),
                    Subject = "📩 رسالة جديدة",
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mail.To.Add(emailSender);

                // **📌 إرفاق الملف إذا تم تحديده**
                if (!string.IsNullOrEmpty(attachedFilePath))
                {
                    mail.Attachments.Add(new System.Net.Mail.Attachment(attachedFilePath));
                }

                using var smtpClient = new System.Net.Mail.SmtpClient(smtpServer, smtpPort)
                {
                    Credentials = new System.Net.NetworkCredential(emailSender, emailPassword),
                    EnableSsl = true
                };

                lbl_send.Visible = true;

                await smtpClient.SendMailAsync(mail);

                lbl_send.Visible = false;
                MessageBox.Show("✅ تم الإرسال بنجاح 🎉", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // **📌 إعادة تعيين المسار بعد الإرسال**
                attachedFilePath = null;
                lbl_file.Text = "إرفق ملف";
                simpleButton2.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ حدث خطأ أثناء إرسال البريد الإلكتروني: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void simpleButton1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "All Files|*.*";
                openFileDialog.Title = "اختر ملفًا لإرفاقه";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
                    long fileSizeInMB = fileInfo.Length / (1024 * 1024); // تحويل الحجم إلى ميغابايت

                    if (fileSizeInMB > 5) // الحد الأقصى 5MB
                    {
                        MessageBox.Show("⚠️ الملف الذي اخترته كبير جدًا! يرجى تحديد ملف أصغر من 5 ميجابايت.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    attachedFilePath = openFileDialog.FileName;
                    simpleButton2.Visible = true;
                    lbl_file.Text = Path.GetFileName(attachedFilePath); // عرض اسم الملف
                }
            }

        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            attachedFilePath = "";
            lbl_file.Text = "إرفق ملف";
            simpleButton2.Visible= false;
        }
    }
}
