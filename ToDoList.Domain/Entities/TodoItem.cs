using ToDoList.Domain.Enums;
using ToDoList.Domain.ValueObjects;

namespace ToDoList.Domain.Entities;

public class TodoItem : Entity
{
    private readonly List<Tag> _tags = [];
    private readonly List<ChecklistEntry> _checklistEntries = [];

    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public TodoItemStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public DueDate? DueDate { get; private set; }
    public RecurrencePattern Recurrence { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public Guid TodoListId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<ChecklistEntry> ChecklistEntries => _checklistEntries.AsReadOnly();

    public bool IsOverdue => Status is not TodoItemStatus.Completed and not TodoItemStatus.Cancelled
                             && DueDate is not null
                             && DueDate.IsOverdue;

    private TodoItem() { }

    internal TodoItem(string title, Guid todoListId, Priority priority = Priority.None) : base()
    {
        SetTitle(title);
        TodoListId = todoListId;
        Priority = priority;
        Status = TodoItemStatus.NotStarted;
        Recurrence = RecurrencePattern.None;
        CreatedAtUtc = DateTime.UtcNow;
    }

    // Reconstitution constructor for persistence
    public TodoItem(Guid id, string title, string? description, TodoItemStatus status, Priority priority,
        DueDate? dueDate, RecurrencePattern recurrence, DateTime createdAtUtc, DateTime? completedAtUtc,
        Guid todoListId, Guid? categoryId) : base(id)
    {
        Title = title;
        Description = description;
        Status = status;
        Priority = priority;
        DueDate = dueDate;
        Recurrence = recurrence;
        CreatedAtUtc = createdAtUtc;
        CompletedAtUtc = completedAtUtc;
        TodoListId = todoListId;
        CategoryId = categoryId;
    }

    // Lifecycle methods
    public void Start()
    {
        if (Status != TodoItemStatus.NotStarted)
            throw new DomainException("Only items with status 'NotStarted' can be started.");

        Status = TodoItemStatus.InProgress;
    }

    public void Complete()
    {
        if (Status is TodoItemStatus.Completed or TodoItemStatus.Cancelled)
            throw new DomainException("Cannot complete an item that is already completed or cancelled.");

        Status = TodoItemStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status is TodoItemStatus.Completed or TodoItemStatus.Cancelled)
            throw new DomainException("Cannot cancel an item that is already completed or cancelled.");

        Status = TodoItemStatus.Cancelled;
    }

    public void Reopen()
    {
        if (Status is not TodoItemStatus.Completed and not TodoItemStatus.Cancelled)
            throw new DomainException("Only completed or cancelled items can be reopened.");

        Status = TodoItemStatus.NotStarted;
        CompletedAtUtc = null;
    }

    // Mutation methods
    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Todo item title is required.");

        if (title.Length > DomainConstants.TodoItem.TitleMaxLength)
            throw new DomainException($"Todo item title cannot exceed {DomainConstants.TodoItem.TitleMaxLength} characters.");

        Title = title;
    }

    public void SetDescription(string? description)
    {
        if (description is not null && description.Length > DomainConstants.TodoItem.DescriptionMaxLength)
            throw new DomainException($"Todo item description cannot exceed {DomainConstants.TodoItem.DescriptionMaxLength} characters.");

        Description = description;
    }

    public void SetDueDate(DueDate? dueDate)
    {
        DueDate = dueDate;
    }

    public void SetPriority(Priority priority)
    {
        Priority = priority;
    }

    public void SetCategory(Guid? categoryId)
    {
        CategoryId = categoryId;
    }

    public void SetRecurrence(RecurrencePattern recurrence)
    {
        Recurrence = recurrence;
    }

    // Tag methods
    public void AddTag(Tag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);

        if (_tags.Any(t => t.Id == tag.Id))
            throw new DomainException($"Tag '{tag.Name}' is already assigned to this item.");

        _tags.Add(tag);
    }

    public void RemoveTag(Guid tagId)
    {
        var tag = _tags.FirstOrDefault(t => t.Id == tagId)
            ?? throw new DomainException($"Tag with id '{tagId}' is not assigned to this item.");

        _tags.Remove(tag);
    }

    // Checklist methods
    public ChecklistEntry AddChecklistEntry(string title)
    {
        var sortOrder = _checklistEntries.Count;
        var entry = new ChecklistEntry(title, Id, sortOrder);
        _checklistEntries.Add(entry);
        return entry;
    }

    public void RemoveChecklistEntry(Guid entryId)
    {
        var entry = _checklistEntries.FirstOrDefault(e => e.Id == entryId)
            ?? throw new DomainException($"Checklist entry with id '{entryId}' not found.");

        _checklistEntries.Remove(entry);
    }
}
