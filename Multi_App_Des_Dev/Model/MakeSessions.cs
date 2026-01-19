
namespace Multi_App_Des_Dev.Model;

public class MakeSessions
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SessionId { get; set; }

    public User User { get; set; }
    public Session Session { get; set; }

}
