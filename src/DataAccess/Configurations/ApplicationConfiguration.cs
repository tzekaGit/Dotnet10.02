using Dotnet10.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dotnet10.DataAccess.Configurations;

public class ConfigurationConfiguration : IEntityTypeConfiguration<Configuration>
{
    public void Configure(EntityTypeBuilder<Configuration> builder)
    {
        builder.Property(t => t.Code)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(t => t.Value)
               .HasMaxLength(200);

        builder.Property(t => t.Name)
               .HasMaxLength(200)
               .IsRequired();
    }
}
