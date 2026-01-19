using System.Windows.Forms;

public class CustomPanel : Panel
{
    public CustomPanel()
    {
        // تفعيل Double Buffering لمنع الاهتزاز والوميض
        this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                      ControlStyles.UserPaint |
                      ControlStyles.DoubleBuffer, true);
        this.UpdateStyles();
    }
}
