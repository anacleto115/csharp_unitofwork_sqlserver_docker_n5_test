using LIBDomainEntities;
using System.Data.Entity;

namespace LIBDataContext.Core
{
    public class DBUsersModel : DbContext
    {
        public DBUsersModel(string connection) : base(connection) { }

        public DbSet<Employees> Employees { get; set; }
        public DbSet<PermissionPerEmployees> PermissionPerEmployees { get; set; }
        public DbSet<Permissions> Permissions { get; set; }
        public DbSet<PermissionTypes> PermissionTypes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //throw new UnintentionalCodeFirstException();
        }
    }
}
