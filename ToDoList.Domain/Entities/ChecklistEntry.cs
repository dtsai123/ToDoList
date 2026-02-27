namespace ToDoList.Domain.Entities;

public class ChecklistEntry : Entity
{
    public string Title { get; private set; } = null!;
    public bool IsCompleted { get; private set; }
    public int SortOrder { get; private set; }
    public Guid TodoItemId { get; private set; }

    private ChecklistEntry() { }

    internal ChecklistEntry(string title, Guid todoItemId, int sortOrder) : base()
    {
        SetTitle(title);
        TodoItemId = todoItemId;
        SetSortOrder(sortOrder);
        IsCompleted = false;
    }

    /// <summary>Reconstitution constructor for persistence.</summary>
    public ChecklistEntry(Guid id, string title, bool isCompleted, int sortOrder, Guid todoItemId) : base(id)
    {
        Title = title;
        IsCompleted = isCompleted;
        SortOrder = sortOrder;
        TodoItemId = todoItemId;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Checklist entry title is required.");

        if (title.Length > DomainConstants.ChecklistEntry.TitleMaxLength)
            throw new DomainException($"Checklist entry title cannot exceed {DomainConstants.ChecklistEntry.TitleMaxLength} characters.");

        Title = title;
    }

    public void Complete()
    {
        IsCompleted = true;
    }

    public void Reopen()
    {
        IsCompleted = false;
    }

    public void SetSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
            throw new DomainException("Sort order cannot be negative.");

        SortOrder = sortOrder;
    }
}
