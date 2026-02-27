using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Domain;
using ToDoList.Domain.Entities;
using ToDoList.Domain.ValueObjects;

namespace ToDoList.Data.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(DomainConstants.Category.NameMaxLength);

        builder.Property(c => c.Description)
            .HasMaxLength(DomainConstants.Category.DescriptionMaxLength);

        builder.Property(c => c.Color)
            .HasConversion(
                c => c.Value,
                v => new ColorHex(v))
            .HasMaxLength(DomainConstants.ColorHexConstants.MaxLength);

        builder.HasIndex(c => c.Name).IsUnique();
    }
}
