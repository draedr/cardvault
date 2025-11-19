using Microsoft.EntityFrameworkCore;

namespace CardVaultApp.Server.Models
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Character> Categories { get; set; }
    }
}
