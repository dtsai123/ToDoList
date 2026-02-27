using ToDoList.Application.DTOs;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Mapping;

internal static class MappingExtensions
{
    public static TodoListDto ToDto(this TodoList list) => new(
        list.Id,
        list.Name,
        list.Description,
        list.CreatedAtUtc,
        list.Items.Select(i => i.ToSummaryDto()).ToList());

    public static TodoListSummaryDto ToSummaryDto(this TodoList list) => new(
        list.Id,
        list.Name,
        list.Description,
        list.CreatedAtUtc,
        list.Items.Count);

    public static TodoItemDto ToDto(this TodoItem item) => new(
        item.Id,
        item.Title,
        item.Description,
        item.Status.ToString(),
        item.Priority.ToString(),
        item.DueDate?.Value,
        item.Recurrence.ToString(),
        item.CreatedAtUtc,
        item.CompletedAtUtc,
        item.TodoListId,
        item.CategoryId,
        item.IsOverdue,
        item.Tags.Select(t => t.ToDto()).ToList(),
        item.ChecklistEntries.Select(ce => ce.ToDto()).ToList());

    public static TodoItemSummaryDto ToSummaryDto(this TodoItem item) => new(
        item.Id,
        item.Title,
        item.Status.ToString(),
        item.Priority.ToString(),
        item.DueDate?.Value,
        item.IsOverdue);

    public static CategoryDto ToDto(this Category category) => new(
        category.Id,
        category.Name,
        category.Description,
        category.Color.Value);

    public static TagDto ToDto(this Tag tag) => new(
        tag.Id,
        tag.Name);

    public static ChecklistEntryDto ToDto(this ChecklistEntry entry) => new(
        entry.Id,
        entry.Title,
        entry.IsCompleted,
        entry.SortOrder);
}
