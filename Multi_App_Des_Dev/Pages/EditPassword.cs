using Microsoft.EntityFrameworkCore;
using Multi_App_Des_Dev.Data;
using Multi_App_Des_Dev.Model;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class EditPassword : Form
    {
        // استيراد مكتبات Windows API لتحريك الفورم
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        [DllImport("User32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private readonly AppDbContext _context;

        public EditPassword()
        {
            InitializeComponent();
            _context = new();

            // ضبط الخصائص
            this.FormBorderStyle = FormBorderStyle.None; // إزالة شريط العنوان
            this.MouseDown += EditPassword_MouseDown; // ربط الحدث
        }

        private void EditPassword_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) // إذا تم النقر بزر الماوس الأيسر
            {
                ReleaseCapture(); // تحرير التحكم بالماوس
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0); // تحريك النافذة
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
