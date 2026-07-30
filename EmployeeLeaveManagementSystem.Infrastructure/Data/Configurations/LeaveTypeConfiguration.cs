using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmployeeLeaveManagementSystem.Domain.Entities;

namespace EmployeeLeaveManagementSystem.Infrastructure.Data.Configurations
{
    public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
    {
        public void Configure(EntityTypeBuilder<LeaveType> builder)
        {
            builder.ToTable("LeaveTypes");

            builder.HasKey(lt => lt.Id);

            builder.Property(lt => lt.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(lt => lt.MaximumDaysAllowed)
                .IsRequired();

            builder.Property(lt => lt.Description)
                .HasMaxLength(200);

            builder.Property(lt => lt.IsActive)
                .HasDefaultValue(true);

            builder.Property(lt => lt.CreatedDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(lt => lt.IsDeleted)
                .HasDefaultValue(false);

            // Indexes
            builder.HasIndex(lt => lt.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            // Global query filter for soft delete
            builder.HasQueryFilter(lt => !lt.IsDeleted);
        }
    }
}