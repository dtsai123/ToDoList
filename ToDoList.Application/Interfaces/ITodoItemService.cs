using ToDoList.Application.DTOs;
using ToDoList.Application.ViewModels;

namespace ToDoList.Application.Interfaces;

public interface ITodoItemService : ICrudService<TodoItemDto, CreateTodoItemVm, UpdateTodoItemVm>
{
    Task<IReadOnlyList<TodoItemDto>> GetByListIdAsync(Guid listId, CancellationToken cancellationToken = default);
    Task<TodoItemDto> StartAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoItemDto> CompleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoItemDto> CancelAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoItemDto> ReopenAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoItemDto> AddTagAsync(Guid itemId, Guid tagId, CancellationToken cancellationToken = default);
    Task<TodoItemDto> RemoveTagAsync(Guid itemId, Guid tagId, CancellationToken cancellationToken = default);
    Task<TodoItemDto> AddChecklistEntryAsync(Guid itemId, string title, CancellationToken cancellationToken = default);
    Task<TodoItemDto> RemoveChecklistEntryAsync(Guid itemId, Guid entryId, CancellationToken cancellationToken = default);
}
