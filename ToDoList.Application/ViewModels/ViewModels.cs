using ToDoList.Domain.Enums;

namespace ToDoList.Application.ViewModels;

public sealed record CreateTodoListVm(string Name, string? Description);

public sealed record UpdateTodoListVm(string Name, string? Description);

public sealed record CreateTodoItemVm(
    string Title,
    Guid TodoListId,
    string? Description = null,
    Priority Priority = Priority.None,
    Guid? CategoryId = null,
    DateOnly? DueDate = null,
    RecurrencePattern Recurrence = RecurrencePattern.None);

public sealed record UpdateTodoItemVm(
    string Title,
    string? Description = null,
    Priority Priority = Priority.None,
    Guid? CategoryId = null,
    DateOnly? DueDate = null,
    RecurrencePattern Recurrence = RecurrencePattern.None);

public sealed record CreateCategoryVm(string Name, string? Description, string? Color);

public sealed record UpdateCategoryVm(string Name, string? Description, string? Color);

public sealed record CreateTagVm(string Name);

public sealed record UpdateTagVm(string Name);
