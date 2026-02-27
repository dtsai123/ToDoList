namespace ToDoList.Domain.ValueObjects;

public sealed record DueDate
{
    public DateOnly Value { get; }

    public DueDate(DateOnly value)
    {
        Value = value;
    }

    public bool IsOverdue => Value < DateOnly.FromDateTime(DateTime.UtcNow);

    public bool IsDueToday => Value == DateOnly.FromDateTime(DateTime.UtcNow);

    public static DueDate CreateFuture(DateOnly value)
    {
        if (value < DateOnly.FromDateTime(DateTime.UtcNow))
            throw new DomainException("Due date cannot be in the past.");

        return new DueDate(value);
    }
}
