using ToDoList.Domain.Enums;
using ToDoList.Domain.ValueObjects;

namespace ToDoList.Domain.Entities;

public class TodoList : Entity
{
    private readonly List<TodoItem> _items = [];

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<TodoItem> Items => _items.AsReadOnly();

    private TodoList() { }

    public TodoList(string name, string? description = null) : base()
    {
        SetName(name);
        SetDescription(description);
        CreatedAtUtc = DateTime.UtcNow;
    }

    // Reconstitution constructor for persistence
    public TodoList(Guid id, string name, string? description, DateTime createdAtUtc) : base(id)
    {
        Name = name;
        Description = description;
        CreatedAtUtc = createdAtUtc;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Todo list name is required.");

        if (name.Length > DomainConstants.TodoList.NameMaxLength)
            throw new DomainException($"Todo list name cannot exceed {DomainConstants.TodoList.NameMaxLength} characters.");

        Name = name;
    }

    public void SetDescription(string? description)
    {
        if (description is not null && description.Length > DomainConstants.TodoList.DescriptionMaxLength)
            throw new DomainException($"Todo list description cannot exceed {DomainConstants.TodoList.DescriptionMaxLength} characters.");

        Description = description;
    }

    public TodoItem AddItem(string title, Priority priority = Priority.None)
    {
        var item = new TodoItem(title, Id, priority);
        _items.Add(item);
        return item;
    }

    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException($"Item with id '{itemId}' not found in list.");

        _items.Remove(item);
    }

    public TodoItem GetItem(Guid itemId)
    {
        return _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException($"Item with id '{itemId}' not found in list.");
    }

    public IReadOnlyCollection<TodoItem> GetItemsByStatus(TodoItemStatus status)
    {
        return _items.Where(i => i.Status == status).ToList().AsReadOnly();
    }

    public IReadOnlyCollection<TodoItem> GetItemsByMinPriority(Priority minPriority)
    {
        return _items.Where(i => i.Priority >= minPriority).ToList().AsReadOnly();
    }

    public IReadOnlyCollection<TodoItem> GetOverdueItems()
    {
        return _items.Where(i => i.IsOverdue).ToList().AsReadOnly();
    }
}
