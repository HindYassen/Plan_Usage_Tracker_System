using Microsoft.EntityFrameworkCore;
using usage_based_plans.Domain.Entities;

namespace usage_based_plans.Infrastructure.Presistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<CustomerPlan> CustomerPlans => Set<CustomerPlan>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerPlan>(entity =>
            {
                entity.HasKey(cp => cp.Id);

                entity.HasOne(cp => cp.Customer)
                      .WithOne()
                      .HasForeignKey<CustomerPlan>(cp => cp.CustomerId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cp => cp.Plan)
                      .WithMany()
                      .HasForeignKey(cp => cp.PlanId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Plan>().HasData(
                new Plan { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000001"), Name = "PlanA", Limit = 50 },
                new Plan { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000002"), Name = "PlanB", Limit = 200 },
                new Plan { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000003"), Name = "PlanC", Limit = 1000 }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000001"), Name = "Ahmed", Email = "ahmed@example.com", MobileNumber = "1234567890" },
                new Customer { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000002"), Name = "Adel", Email = "adel@example.com", MobileNumber = "0987654321" },
                new Customer { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000003"), Name = "Samer", Email = "Samer@example.com", MobileNumber = "0987654321" }

                );

            modelBuilder.Entity<CustomerPlan>().HasData(
                new CustomerPlan
                {
                    Id = Guid.Parse("c3c3c3c3-0000-0000-0000-000000000001"),
                    CustomerId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000001"),
                    PlanId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000001"),
                    UsedCount = 0,
                    GraceCount = 10,
                    GraceUsed = 0,
                    StartDate = new DateOnly(2026, 4, 1),
                    ExpirationDate = new DateOnly(2026, 4, 9)
                },
                new CustomerPlan
                {
                    Id = Guid.Parse("c3c3c3c3-0000-0000-0000-000000000002"),
                    CustomerId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000002"),
                    PlanId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000002"),
                    UsedCount = 0,
                    GraceCount = 50,
                    GraceUsed = 0,
                    StartDate = new DateOnly(2026, 4, 1),
                    ExpirationDate = new DateOnly(2026, 5, 1)
                },
                 new CustomerPlan
                 {
                     Id = Guid.Parse("c3c3c3c3-0000-0000-0000-000000000003"),
                     CustomerId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000003"),
                     PlanId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000003"),
                     UsedCount = 0,
                     GraceCount = 50,
                     GraceUsed = 0,
                     StartDate = new DateOnly(2026, 4, 1),
                     ExpirationDate = new DateOnly(2026, 5, 1)
                 }
            );


        }
    }
}
