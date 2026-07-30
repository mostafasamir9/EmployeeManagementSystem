using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmployeeLeaveManagementSystem.Domain.Entities;

namespace EmployeeLeaveManagementSystem.Infrastructure.Data.Configurations
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.ToTable("LeaveRequests");

            builder.HasKey(lr => lr.Id);

            builder.Property(lr => lr.EmployeeId)
                .IsRequired();

            builder.Property(lr => lr.LeaveTypeId)
                .IsRequired();

            builder.Property(lr => lr.StartDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(lr => lr.EndDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(lr => lr.Reason)
                .IsRequired()
                .HasMaxLength(500);

            // Fix: Use HasConversion with sentinel value
            builder.Property(lr => lr.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(Domain.Enums.LeaveStatus.Pending)
                .HasSentinel(Domain.Enums.LeaveStatus.Pending); // Add sentinel value

            builder.Property(lr => lr.RequestDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(lr => lr.ManagerComments)
                .HasMaxLength(500);

            builder.Property(lr => lr.CreatedDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(lr => lr.IsDeleted)
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(lr => lr.Employee)
                .WithMany(e => e.LeaveRequests)
                .HasForeignKey(lr => lr.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LeaveRequests_Employees");

            builder.HasOne(lr => lr.LeaveType)
                .WithMany(lt => lt.LeaveRequests)
                .HasForeignKey(lr => lr.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LeaveRequests_LeaveTypes");

            builder.HasOne(lr => lr.ActionBy)
                .WithMany(e => e.ApprovedLeaveRequests)
                .HasForeignKey(lr => lr.ActionById)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LeaveRequests_ActionBy");

            // Indexes
            builder.HasIndex(lr => lr.EmployeeId)
                .HasDatabaseName("IX_LeaveRequests_EmployeeId");

            builder.HasIndex(lr => lr.LeaveTypeId)
                .HasDatabaseName("IX_LeaveRequests_LeaveTypeId");

            builder.HasIndex(lr => lr.Status)
                .HasDatabaseName("IX_LeaveRequests_Status");

            builder.HasIndex(lr => lr.RequestDate)
                .HasDatabaseName("IX_LeaveRequests_RequestDate");

            builder.HasIndex(lr => new { lr.EmployeeId, lr.StartDate, lr.EndDate })
                .HasDatabaseName("IX_LeaveRequests_EmployeeId_StartDate_EndDate");

            // Global query filter for soft delete
            builder.HasQueryFilter(lr => !lr.IsDeleted);
        }
    }
}