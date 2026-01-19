using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Multi_App_Des_Dev.Model;

public class Session
{
    public int SessionId { get; set; }

    [MaxLength(50)]
    [Required]
    public string SiteTitle { get; set; }

    [MaxLength(200, ErrorMessage = "الرابط لا يمكن أن يتجاوز 200 حرف")]
    [Required(ErrorMessage = "الرابط مطلوب")]
    [RegularExpression(@"^https?:\/\/[\w\-]+(\.[\w\-]+)+[/#?]?.*$",
   ErrorMessage = "صيغة الرابط غير صحيحة")]
    public string SiteLink { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime LastUpdatedAt { get; set;} = DateTime.Now;
}
