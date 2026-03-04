
using System.Reflection.Metadata;
using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using SigortaSon.Domain.Entities;
using SigortaSon.Persistence.Common;

namespace SigortaSon.Persistence.Contexts
{
    public class AppDbContext:IdentityDbContext<AppUser,Role, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<InsurancePolicy> InsurancePolicies { get; set; }
        public DbSet<Commission> Commissions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<NotificationRule> NotificationRules { get; set; }
        public DbSet<SystemParametr> SystemParameters { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyQueryFilters();
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<InsurancePolicy>()
            .HasOne(p => p.Commission)
            .WithOne(c => c.InsurancePolicy)
            .HasForeignKey<Commission>(c => c.InsurancePolicyId);
            base.OnModelCreating(modelBuilder);
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            var data = ChangeTracker.Entries<BaseEntity>();
            foreach (var item in data)
            {
                switch (item.State)
                {
                    case EntityState.Modified:
                        item.Entity.ModifiedAt = DateTime.Now;
                        break;
                    case EntityState.Added:
                        item.Entity.CreatedAt = DateTime.Now;
                        item.Entity.CreatedBy = "admin";
                        item.Entity.ModifiedAt = DateTime.Now;
                        break;


                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
