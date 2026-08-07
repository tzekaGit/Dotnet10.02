using Dotnet10.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dotnet10.DataAccess.Configurations;

public class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.Property(t => t.Title)
               .HasMaxLength(200)
               .IsRequired();
    }
}
