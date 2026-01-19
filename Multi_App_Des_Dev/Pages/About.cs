using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
            this.labelCopyright.Text = $"Copyright © 1998-{DateTime.Now.Year}";

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            string url = "https://www.linkedin.com/in/elsyedfarag/"; // ضع رابطك هنا
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // يضمن الفتح بالمتصفح الافتراضي
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فتح الرابط: " + ex.Message);
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            string url = "https://github.com/ElsyedFarag"; // ضع رابطك هنا
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // يضمن الفتح بالمتصفح الافتراضي
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فتح الرابط: " + ex.Message);
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            string url = "https://www.facebook.com/elsayed.farag.14203"; // ضع رابطك هنا
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // يضمن الفتح بالمتصفح الافتراضي
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فتح الرابط: " + ex.Message);
            }
        }
    }
}
