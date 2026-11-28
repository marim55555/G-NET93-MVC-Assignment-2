using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            /*
             *
             Name For Member and Trainer : Varchar With Max Length 50
  Email For Member and Trainer : Varchar With Max Length 100 With Valid Format Of Email And Unique
  Phone For Member and Trainer : Varchar With Max Length 11 With Valid Format Of Egyptian Phone Number And Unique


             */

            builder.Property(x => x.Name)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
             .HasColumnType("nvarchar")
             .HasMaxLength(100);
            builder.HasIndex(x => x.Email)
                .IsUnique();


            builder.Property(x => x.Phone)
            .HasColumnType("nvarchar")
            .HasMaxLength(11);
             builder.HasIndex(x => x.Phone)
            .IsUnique();


            builder.ToTable(T =>
            {
                T.HasCheckConstraint("CHK_GymUser_Email", "Email like '_%@_%._%' ");
                T.HasCheckConstraint("CHK_GymUser_Phone", " len(Phone) = 11 and (Phone like '010_%' or Phone like '011_%' or Phone like '012_%' or Phone like '015_%') ");
            }
            );

            builder.ComplexProperty(X => X.Address);

        }
    }
}
