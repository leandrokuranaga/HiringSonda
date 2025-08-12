using HiringSonda.Domain.UserAggregate;
using HiringSonda.Domain.UserAggregate.Entity;
using Microsoft.EntityFrameworkCore;

namespace HiringSonda.Infra.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions op) : base(op)
        {
            Database.Migrate();
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);
        }
    }
}
