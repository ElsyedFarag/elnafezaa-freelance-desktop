using System;
using System.Windows.Forms;

namespace Multi_App_Des_Dev.Pages
{
    public partial class AddSite : Form
    {
        public string SiteName { get; private set; }
        public string SiteUrl { get; private set; }

        public AddSite()
        {
            InitializeComponent();
            InitializeToolTips();
        }

        private void InitializeToolTips()
        {
            toolTip1.SetToolTip(txt_link, "يجب أن يبدأ الرابط بـ http:// أو https://");
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            // حفظ المدخلات
            SiteName = txt_name.Text;
            SiteUrl = txt_link.Text;

            // إغلاق النافذة
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txt_name.Text))
            {
                MessageBox.Show("من فضلك تأكد من إدخال اسم الموقع", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txt_link.Text))
            {
                MessageBox.Show("من فضلك تأكد من إدخال رابط الموقع (يجب أن يبدأ بـ http:// أو https://)", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsValidUrl(txt_link.Text))
            {
                MessageBox.Show("الرابط المدخل غير صالح!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}