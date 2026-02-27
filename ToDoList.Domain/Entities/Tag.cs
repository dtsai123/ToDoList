namespace ToDoList.Domain.Entities;

public class Tag : Entity
{
    public string Name { get; private set; } = null!;

    private Tag() { }

    public Tag(string name) : base()
    {
        SetName(name);
    }

    /// <summary>Reconstitution constructor for persistence.</summary>
    public Tag(Guid id, string name) : base(id)
    {
        Name = name;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tag name is required.");

        if (name.Length > DomainConstants.Tag.NameMaxLength)
            throw new DomainException($"Tag name cannot exceed {DomainConstants.Tag.NameMaxLength} characters.");

        Name = name;
    }
}
