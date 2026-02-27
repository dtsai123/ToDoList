namespace ToDoList.Application.DTOs;

public sealed record TodoListDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAtUtc,
    IReadOnlyList<TodoItemSummaryDto> Items);

public sealed record TodoListSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAtUtc,
    int ItemCount);

public sealed record TodoItemDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateOnly? DueDate,
    string Recurrence,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc,
    Guid TodoListId,
    Guid? CategoryId,
    bool IsOverdue,
    IReadOnlyList<TagDto> Tags,
    IReadOnlyList<ChecklistEntryDto> ChecklistEntries);

public sealed record TodoItemSummaryDto(
    Guid Id,
    string Title,
    string Status,
    string Priority,
    DateOnly? DueDate,
    bool IsOverdue);

public sealed record CategoryDto(
    Guid Id,
    string Name,
    string? Description,
    string Color);

public sealed record TagDto(
    Guid Id,
    string Name);

public sealed record ChecklistEntryDto(
    Guid Id,
    string Title,
    bool IsCompleted,
    int SortOrder);
