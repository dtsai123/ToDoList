using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Domain;
using ToDoList.Domain.Entities;

namespace ToDoList.Data.Configurations;

internal sealed class ChecklistEntryConfiguration : IEntityTypeConfiguration<ChecklistEntry>
{
    public void Configure(EntityTypeBuilder<ChecklistEntry> builder)
    {
        builder.HasKey(ce => ce.Id);
        builder.Property(ce => ce.Id).ValueGeneratedNever();

        builder.Property(ce => ce.Title)
            .IsRequired()
            .HasMaxLength(DomainConstants.ChecklistEntry.TitleMaxLength);

        builder.Property(ce => ce.IsCompleted);
        builder.Property(ce => ce.SortOrder);
        builder.Property(ce => ce.TodoItemId);
    }
}
