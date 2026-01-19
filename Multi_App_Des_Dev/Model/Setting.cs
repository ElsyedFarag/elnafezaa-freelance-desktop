using System;
using System.ComponentModel.DataAnnotations;

public class Setting
{
    // معرّف فريد للإعداد
    [Key]
    public int Id { get; set; }

    // ارتفاع الصفحة (يجب أن يكون بين 100 و 2000)
    public int HeightWeb { get; set; }

    // عرض الصفحة (يجب أن يكون بين 100 و 3000)
    public int WidthWeb { get; set; }

    public int HeightWebZoom { get; set; }

    public int WidthWebZoom { get; set; }
    public int HeightWebMain { get; set; }

    public int WidthWebMain { get; set; }

    public string EmailMain { get; set; }

    public string PasswordEmail { get; set; }

    public string FileDatabasePath { get; set; }
    public string AccesseCode { get; set; }

}
