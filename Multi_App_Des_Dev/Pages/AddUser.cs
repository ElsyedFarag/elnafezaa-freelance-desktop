using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class AddUser : Form
    {
        // استيراد مكتبات Windows API لتحريك الفورم
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("User32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public AddUser()
        {
            InitializeComponent();

            // ضبط الخصائص
            ConfigureForm();
        }

        private void ConfigureForm()
        {
            this.FormBorderStyle = FormBorderStyle.None; // إزالة شريط العنوان
            this.MouseDown += AddUser_MouseDown; // ربط الحدث لتحريك الفورم
        }

        private void AddUser_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture(); // تحرير التحكم بالماوس
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0); // تحريك النافذة
            }
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            // تنظيف وإغلاق الفورم
            this.MouseDown -= AddUser_MouseDown; // إزالة الاشتراك من الحدث
            this.Close();
        }
    }
}
