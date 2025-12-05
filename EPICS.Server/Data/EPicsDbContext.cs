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

        public DbSet<Department> tbl_Department { get;set; }

        public DbSet<CBDGroup> tbl_CBDGroup { get; set; }
    }
}
