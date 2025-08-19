
using Microsoft.EntityFrameworkCore;
using UserManagementSystem.Entity;

namespace UserManagementSystem.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext>options) :base(options) 
        {
            
        }

        DbSet<UserInfoEntity>UserInfo { get; set; }
    }

}
