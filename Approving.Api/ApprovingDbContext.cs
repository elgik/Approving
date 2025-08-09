using Concrete;
using Microsoft.EntityFrameworkCore;

namespace Approving.Api
{
    public class ApprovingDbContext(DbContextOptions<ApprovingDbContext> options) : DbContext(options)
    {
        public DbSet<ConcreteApproving> Approvings { get; set; }

        public DbSet<ConcreteApprovingTwo> ApprovingsTwo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Ignore<Approving<T>>();

            //modelBuilder.Ignore<ApprovingStage>();
            //

            modelBuilder.Ignore<AbstractApproving<ConcreteApprover>>();
            modelBuilder.Ignore<AbstractApprovingStage<ConcreteApprover>>();

            modelBuilder.Entity<ConcreteApproving>().ToTable("Approvings");

            modelBuilder.Entity<ConcreteApprovingStage>().OwnsOne(s => s.Approver);

            modelBuilder.Entity<ConcreteApprovingStage>().ToTable("ApprovingStages");

            modelBuilder.Ignore<AbstractApproving<EmployeeTwo>>();
            modelBuilder.Ignore<AbstractApprovingStage<EmployeeTwo>>();

            modelBuilder.Entity<ConcreteApprovingTwo>().ToTable("ApprovingsTwo");

            //modelBuilder.Entity<ConcreteApprovingStageTwo>().OwnsOne(s => s.Approver);

            modelBuilder.Entity<ConcreteApprovingStageTwo>().ToTable("ApprovingStagesTwo");

            //modelBuilder.Entity<ConcreteApprovingStage>().Property(s => s.Approver).Own
        }
    }
}
