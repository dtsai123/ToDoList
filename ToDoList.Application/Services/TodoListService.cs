using Microsoft.EntityFrameworkCore;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Mapping;
using ToDoList.Application.ViewModels;
using ToDoList.Data;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;

namespace ToDoList.Application.Services;

internal sealed class TodoListService(AppDbContext context)
    : CrudService<TodoList, TodoListDto, CreateTodoListVm, UpdateTodoListVm>(context), ITodoListService
{
    protected override IQueryable<TodoList> ReadQuery()
        => Context.TodoLists.AsNoTracking().Include(tl => tl.Items);

    protected override IQueryable<TodoList> WritableQuery()
        => Context.TodoLists.Include(tl => tl.Items);

    protected override TodoListDto MapToDto(TodoList entity) => entity.ToDto();

    protected override TodoList CreateEntity(CreateTodoListVm model)
        => new(model.Name, model.Description);

    protected override void ApplyUpdate(TodoList entity, UpdateTodoListVm model)
    {
        entity.SetName(model.Name);
        entity.SetDescription(model.Description);
    }

    public async Task<IReadOnlyList<TodoListSummaryDto>> GetAllSummariesAsync(CancellationToken cancellationToken = default)
    {
        var lists = await ReadQuery()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return lists.Select(l => l.ToSummaryDto()).ToList();
    }

    public async Task<TodoItemDto> AddItemAsync(Guid listId, string title, Priority priority, CancellationToken cancellationToken = default)
    {
        var list = await GetRequiredAsync(listId, tracked: true, cancellationToken).ConfigureAwait(false);
        var item = list.AddItem(title, priority);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return item.ToDto();
    }

    public async Task RemoveItemAsync(Guid listId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var list = await GetRequiredAsync(listId, tracked: true, cancellationToken).ConfigureAwait(false);
        list.RemoveItem(itemId);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
