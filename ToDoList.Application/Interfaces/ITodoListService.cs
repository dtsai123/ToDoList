using ToDoList.Application.DTOs;
using ToDoList.Application.ViewModels;
using ToDoList.Domain.Enums;

namespace ToDoList.Application.Interfaces;

public interface ITodoListService : ICrudService<TodoListDto, CreateTodoListVm, UpdateTodoListVm>
{
    Task<IReadOnlyList<TodoListSummaryDto>> GetAllSummariesAsync(CancellationToken cancellationToken = default);
    Task<TodoItemDto> AddItemAsync(Guid listId, string title, Priority priority, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(Guid listId, Guid itemId, CancellationToken cancellationToken = default);
}
