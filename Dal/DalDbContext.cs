using Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;

namespace Dal
{
    public class DalDbContext(DbContextOptions<DalDbContext> options) : DbContext(options)
    {
        public DbSet<ConcreteApproving> Approvings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<Approving.Approving>();

            modelBuilder.Ignore<Approving.ApprovingStage>();
        }
    }
}
