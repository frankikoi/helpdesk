using EPICS.Server.Domain.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EPICS.Server.Data
{
    public class EPicsDbContext : IdentityDbContext<User>
    {
        public EPicsDbContext(DbContextOptions<EPicsDbContext> options) : base(options)
        {
        }

        public DbSet<UserType> tbl_UserTypes { get; set; }

        public DbSet<Department> tbl_Departments { get;set; }

        public DbSet<CBDGroup> tbl_CBDGroups { get; set; }

        public DbSet<Currency> tbl_Currencys { get; set; }

        public DbSet<UserAccessible> tbl_UserAccessibles { get; set; }

        public DbSet<GeneralSetting> tbl_GeneralSettings { get; set;}

        public DbSet<Customer> tbl_Customers{ get; set; }

        public DbSet<RefreshToken> tbl_RefreshTokens { get; set; }
    }
}
