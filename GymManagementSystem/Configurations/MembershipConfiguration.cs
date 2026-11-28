using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
           builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasKey(x => x.Id);

            builder.Ignore(x=>x.Status);

            builder.HasOne(ms => ms.member)
                .WithMany(m => m.MemberSubscriptions)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.plan)
              .WithMany(p => p.PlanSubscriptions)
              .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
