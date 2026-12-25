using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", "dbo");

        builder.HasKey(e => e.UserID);

        builder.Property(e => e.UserID)
            .HasColumnName("UserID")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.FullName).IsRequired().HasMaxLength(100).HasColumnName("FullName");
        builder.Property(e => e.Email).IsRequired().HasMaxLength(150).HasColumnName("Email");
        builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255).HasColumnName("PasswordHash");
        builder.Property(e => e.UserType).IsRequired().HasMaxLength(40).HasColumnName("UserType");
        builder.Property(e => e.ProfilePhoto).HasColumnName("ProfilePhoto");
        builder.Property(e => e.PhoneNumber).HasMaxLength(30).HasColumnName("PhoneNumber");
        builder.Property(e => e.Specialization).HasMaxLength(150).HasColumnName("Specialization");
        builder.Property(e => e.Bio).HasMaxLength(1000).HasColumnName("Bio");
        builder.Property(e => e.YearsOfExperience).HasColumnName("YearsOfExperience");
        builder.Property(e => e.LicenseNumber).HasMaxLength(100).HasColumnName("LicenseNumber");
        builder.Property(e => e.DegreeDocument).HasMaxLength(255).HasColumnName("DegreeDocument");
        builder.Property(e => e.LicenseDocument).HasMaxLength(255).HasColumnName("LicenseDocument");
        builder.Property(e => e.ApprovalStatus).IsRequired().HasMaxLength(20).HasColumnName("ApprovalStatus").HasDefaultValue("Approved");
        builder.Property(e => e.RejectionReason).HasMaxLength(500).HasColumnName("RejectionReason");
        builder.Property(e => e.HasClinic).IsRequired().HasColumnName("HasClinic").HasDefaultValue(false);
        builder.Property(e => e.ClinicName).HasMaxLength(150).HasColumnName("ClinicName");
        builder.Property(e => e.ClinicAddress).HasMaxLength(300).HasColumnName("ClinicAddress");
        builder.Property(e => e.IsBanned).IsRequired().HasColumnName("IsBanned").HasDefaultValue(false);
        builder.Property(e => e.BanReason).HasMaxLength(500).HasColumnName("BanReason");
        builder.Property(e => e.CreatedAt).IsRequired().HasColumnName("CreatedAt").HasDefaultValueSql("GETDATE()");
        builder.Property(e => e.UpdatedAt).IsRequired().HasColumnName("UpdatedAt").HasDefaultValueSql("GETDATE()");
        builder.Property(e => e.LastLoginAt).HasColumnName("LastLoginAt");
        builder.Property(e => e.IsActive).IsRequired().HasColumnName("IsActive").HasDefaultValue(true);
        builder.Property(e => e.DisplayName).HasMaxLength(80).HasColumnName("DisplayName");
        builder.Property(e => e.IsAnonymous).IsRequired().HasColumnName("IsAnonymous").HasDefaultValue(false);
        builder.Property(e => e.Languages).HasMaxLength(200).HasColumnName("Languages");
        builder.Property(e => e.Gender).HasMaxLength(30).HasColumnName("Gender");
        builder.Property(e => e.SessionPrice).HasColumnName("SessionPrice").HasColumnType("decimal(10,2)");
        builder.Property(e => e.SlidingScaleMin).HasColumnName("SlidingScaleMin").HasColumnType("decimal(10,2)");
        builder.Property(e => e.ReminderChannel).HasMaxLength(20).HasColumnName("ReminderChannel").HasDefaultValue("email");

        builder.HasMany(e => e.UserSessions)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
