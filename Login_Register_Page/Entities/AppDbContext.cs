using Microsoft.EntityFrameworkCore;

namespace Login_Register_Page.Entities
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)// ctor yaz + taba basınca daha hızlı oluyor 
        {
                
        }

        public DbSet<UserAccount> UserAccounts{ get; set; }// modeli veri tabanıyla eşitledik 

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
