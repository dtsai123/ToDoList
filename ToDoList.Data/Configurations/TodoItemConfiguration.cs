using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Domain;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;
using ToDoList.Domain.ValueObjects;

namespace ToDoList.Data.Configurations;

internal sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.HasKey(ti => ti.Id);
        builder.Property(ti => ti.Id).ValueGeneratedNever();

        builder.Property(ti => ti.Title)
            .IsRequired()
            .HasMaxLength(DomainConstants.TodoItem.TitleMaxLength);

        builder.Property(ti => ti.Description)
            .HasMaxLength(DomainConstants.TodoItem.DescriptionMaxLength);

        builder.Property(ti => ti.Status)
            .HasConversion<string>()
            .HasMaxLength(DomainConstants.Enum.MaxLength);

        builder.Property(ti => ti.Priority)
            .HasConversion<string>()
            .HasMaxLength(DomainConstants.Enum.MaxLength);

        builder.Property(ti => ti.DueDate)
            .HasConversion(
                d => d == null ? (DateOnly?)null : d.Value,
                v => v == null ? null : new DueDate(v.Value));

        builder.Property(ti => ti.Recurrence)
            .HasConversion<string>()
            .HasMaxLength(DomainConstants.Enum.MaxLength);

        builder.Property(ti => ti.CreatedAtUtc);
        builder.Property(ti => ti.CompletedAtUtc);
        builder.Property(ti => ti.TodoListId);
        builder.Property(ti => ti.CategoryId);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(ti => ti.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(ti => ti.ChecklistEntries)
            .WithOne()
            .HasForeignKey(ce => ce.TodoItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(ti => ti.ChecklistEntries)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(ti => ti.Tags)
            .WithMany()
            .UsingEntity("TodoItemTag",
                r => r.HasOne(typeof(Tag)).WithMany().HasForeignKey("TagId").OnDelete(DeleteBehavior.Cascade),
                l => l.HasOne(typeof(TodoItem)).WithMany().HasForeignKey("TodoItemId").OnDelete(DeleteBehavior.Cascade),
                j => j.HasKey("TodoItemId", "TagId"));

        builder.Navigation(ti => ti.Tags)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(ti => ti.TodoListId);
        builder.HasIndex(ti => ti.Status);
    }
}
