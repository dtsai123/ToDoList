using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Domain;
using ToDoList.Domain.Entities;

namespace ToDoList.Data.Configurations;

internal sealed class TodoListConfiguration : IEntityTypeConfiguration<TodoList>
{
    public void Configure(EntityTypeBuilder<TodoList> builder)
    {
        builder.HasKey(tl => tl.Id);
        builder.Property(tl => tl.Id).ValueGeneratedNever();

        builder.Property(tl => tl.Name)
            .IsRequired()
            .HasMaxLength(DomainConstants.TodoList.NameMaxLength);

        builder.Property(tl => tl.Description)
            .HasMaxLength(DomainConstants.TodoList.DescriptionMaxLength);

        builder.Property(tl => tl.CreatedAtUtc);

        builder.HasMany(tl => tl.Items)
            .WithOne()
            .HasForeignKey(ti => ti.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(tl => tl.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
