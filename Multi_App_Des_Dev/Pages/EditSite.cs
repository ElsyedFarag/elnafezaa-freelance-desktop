using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class EditSite : Form
    {
        // استيراد مكتبات Windows API لتحريك الفورم
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("User32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        Multi_App_Des_Dev.Data.AppDbContext dbContext;
        public EditSite()
        {
            InitializeComponent();
            ConfigureForm();
        }
        private void ConfigureForm()
        {
            this.FormBorderStyle = FormBorderStyle.None; // إزالة شريط العنوان
            this.MouseDown +=EditSite_MouseDown; ; // ربط الحدث لتحريك الفورم
        }

        private void EditSite_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture(); // تحرير التحكم بالماوس
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0); // تحريك النافذة
            }
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
