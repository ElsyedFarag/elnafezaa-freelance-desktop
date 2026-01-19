using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Multi_App_Des_Dev.Model;

public class User
{
    [Key] // تحديد أن الخاصية Id هي المفتاح الأساسي
    public int Id { get; set; }

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    [MaxLength(255, ErrorMessage = "لا يمكن أن يتجاوز البريد الإلكتروني 255 حرفًا")]
    [Display(Name = "البريد الإلكتروني")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [MinLength(8, ErrorMessage = "يجب أن تحتوي كلمة المرور على 8 أحرف على الأقل")]
    [MaxLength(100, ErrorMessage = "لا يمكن أن تتجاوز كلمة المرور 100 حرف")]
    [Display(Name = "كلمة المرور")]
    public string Password { get; set; }

    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون الاسم بين 3 و100 حرف")]
    [Display(Name = "الاسم الكامل")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "الصلاحية مطلوبة")]
    [Display(Name = "الصلاحية")]
    public Role Role { get; set; }

    [Display(Name = "حالة المستخدم")]
    public bool UserState { get; set; } = false; // القيمة الافتراضية

    [Display(Name = "نشاط المستخدم")]
    public bool UserActive { get; set; } = true; // القيمة الافتراضية

    public byte[]? Image { get; set; }
}

public enum Role
{
    [Display(Name = "مدير")]
    Admin,
    [Display(Name = "مستخدم")]
    User
}
