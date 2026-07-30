using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmployeeLeaveManagementSystem.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeLeaveManagementSystem.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                .IsRequired();

            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Employee");

            builder.Property(u => u.IsActive)
                .HasDefaultValue(true);

            builder.Property(u => u.CreatedDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.IsDeleted)
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(u => u.Employee)
                .WithMany()
                .HasForeignKey(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            builder.HasIndex(u => u.Username)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(u => u.Email)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            // Global query filter
            builder.HasQueryFilter(u => !u.IsDeleted);

            // Generate correct hash for "admin123"
            var passwordHash = GenerateHash("admin123");

            // Seed admin user with correct hash
            builder.HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@company.com",
                    PasswordHash = passwordHash,
                    FullName = "System Administrator",
                    Role = "Admin",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1),
                    CreatedBy = "System",
                    IsDeleted = false
                }
            );
        }

        private static string GenerateHash(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}