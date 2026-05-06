using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Nip).IsRequired().HasMaxLength(18);
        builder.HasIndex(e => e.Nip).IsUnique();
        builder.Property(e => e.Nama).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(200);
        builder.HasIndex(e => e.Email).IsUnique();
        builder.Property(e => e.UnitKerja).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Jabatan).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Golongan).IsRequired().HasMaxLength(10);

        builder.HasOne(e => e.AtasanLangsung)
            .WithMany()
            .HasForeignKey(e => e.AtasanLangsungId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("employees");
    }
}
