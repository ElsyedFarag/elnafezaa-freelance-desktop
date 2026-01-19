using System.ComponentModel.DataAnnotations;

namespace Multi_App_Des_Dev.Model
{
    public class PasswordModel
    {
        public int Id { get; set; }

        // قيد لا يسمح بالقيم الفارغة على الـ Username
        [MaxLength(50)] // تحديد الحد الأقصى للطول
        public string Username { get; set; }

        // قيد لا يسمح بالقيم الفارغة على الـ Password
        [MaxLength(100)] // تحديد الحد الأقصى للطول
        public string Password { get; set; }

        // قيد لا يسمح بالقيم الفارغة على الـ Account
        [MaxLength(100)] // تحديد الحد الأقصى للطول
        public string Account { get; set; }

        // يمكن أن يكون الرابط فارغًا
        [MaxLength(200)] // تحديد الحد الأقصى للطول
        public string WebSite { get; set; }

        // فرض علاقة مع جدول آخر (مثال: جدول المستخدمين)
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
