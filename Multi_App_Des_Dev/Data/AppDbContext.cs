using DevExpress.Xpo;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using Multi_App_Des_Dev.Model;
using System.Configuration;

namespace Multi_App_Des_Dev.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(connectionString);
        }


        public DbSet<Activation> Activations { get; set; }
        public DbSet<ActiveCode> ActivationsCode { get; set; }
        public DbSet<Multi_App_Des_Dev.Model.User> Users { get; set; }
        public DbSet<Multi_App_Des_Dev.Model.Session> Sessions { get; set; }
        public DbSet<MakeSessions> MakeSessions { get; set; }
        public DbSet<PasswordModel> PasswordModels { get; set; }
        public DbSet<Setting> Settings { get; set; }
    }
}
