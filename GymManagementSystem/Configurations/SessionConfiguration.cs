using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.ToTable(T =>

            {
                T.HasCheckConstraint("CHK_Session_Capacity", "Capacity between 1 and 25");
                T.HasCheckConstraint("CHK_Session_StartEndDate", "EndDate > StartDate");
            }
            );
            builder.HasOne(S => S.trainer)
                .WithMany(T => T.Sessions)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
