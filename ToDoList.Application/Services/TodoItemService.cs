using Microsoft.EntityFrameworkCore;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Mapping;
using ToDoList.Application.ViewModels;
using ToDoList.Data;
using ToDoList.Domain.Entities;
using ToDoList.Domain.ValueObjects;

namespace ToDoList.Application.Services;

internal sealed class TodoItemService(AppDbContext context)
    : CrudService<TodoItem, TodoItemDto, CreateTodoItemVm, UpdateTodoItemVm>(context), ITodoItemService
{
    protected override IQueryable<TodoItem> ReadQuery()
        => Context.TodoItems.AsNoTracking().Include(ti => ti.Tags).Include(ti => ti.ChecklistEntries);

    protected override IQueryable<TodoItem> WritableQuery()
        => Context.TodoItems.Include(ti => ti.Tags).Include(ti => ti.ChecklistEntries);

    protected override TodoItemDto MapToDto(TodoItem entity) => entity.ToDto();

    protected override TodoItem CreateEntity(CreateTodoItemVm model)
    {
        // Use the internal constructor via TodoList.AddItem, but here we create standalone for the service
        // We need to go through the TodoList to respect the aggregate boundary,
        // but for simplicity we use the reconstitution constructor approach
        var item = new TodoItem(
            Guid.NewGuid(),
            model.Title,
            model.Description,
            Domain.Enums.TodoItemStatus.NotStarted,
            model.Priority,
            model.DueDate.HasValue ? new DueDate(model.DueDate.Value) : null,
            model.Recurrence,
            DateTime.UtcNow,
            null,
            model.TodoListId,
            model.CategoryId);

        return item;
    }

    protected override void ApplyUpdate(TodoItem entity, UpdateTodoItemVm model)
    {
        entity.SetTitle(model.Title);
        entity.SetDescription(model.Description);
        entity.SetPriority(model.Priority);
        entity.SetCategory(model.CategoryId);
        entity.SetDueDate(model.DueDate.HasValue ? new DueDate(model.DueDate.Value) : null);
        entity.SetRecurrence(model.Recurrence);
    }

    public async Task<IReadOnlyList<TodoItemDto>> GetByListIdAsync(Guid listId, CancellationToken cancellationToken = default)
    {
        var items = await ReadQuery()
            .Where(ti => ti.TodoListId == listId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return items.Select(MapToDto).ToList();
    }

    public async Task<TodoItemDto> StartAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(id, tracked: true, cancellationToken).ConfigureAwait(false);
        item.Start();
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(id, tracked: true, cancellationToken).ConfigureAwait(false);
        item.Complete();
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(id, tracked: true, cancellationToken).ConfigureAwait(false);
        item.Cancel();
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> ReopenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(id, tracked: true, cancellationToken).ConfigureAwait(false);
        item.Reopen();
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> AddTagAsync(Guid itemId, Guid tagId, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(itemId, tracked: true, cancellationToken).ConfigureAwait(false);
        var tag = await Context.Tags.FirstOrDefaultAsync(t => t.Id == tagId, cancellationToken).ConfigureAwait(false)
            ?? throw new KeyNotFoundException($"Tag with id '{tagId}' was not found.");

        item.AddTag(tag);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> RemoveTagAsync(Guid itemId, Guid tagId, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(itemId, tracked: true, cancellationToken).ConfigureAwait(false);
        item.RemoveTag(tagId);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> AddChecklistEntryAsync(Guid itemId, string title, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(itemId, tracked: true, cancellationToken).ConfigureAwait(false);
        item.AddChecklistEntry(title);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }

    public async Task<TodoItemDto> RemoveChecklistEntryAsync(Guid itemId, Guid entryId, CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredAsync(itemId, tracked: true, cancellationToken).ConfigureAwait(false);
        item.RemoveChecklistEntry(entryId);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MapToDto(item);
    }
}
