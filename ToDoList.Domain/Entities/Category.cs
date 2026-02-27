using ToDoList.Domain.ValueObjects;

namespace ToDoList.Domain.Entities;

public class Category : Entity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public ColorHex Color { get; private set; } = ColorHex.Default();

    private Category() { }

    public Category(string name, string? description = null, ColorHex? color = null) : base()
    {
        SetName(name);
        SetDescription(description);
        Color = color ?? ColorHex.Default();
    }

    // Reconstitution constructor for persistence
    public Category(Guid id, string name, string? description, ColorHex color) : base(id)
    {
        Name = name;
        Description = description;
        Color = color;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name is required.");

        if (name.Length > DomainConstants.Category.NameMaxLength)
            throw new DomainException($"Category name cannot exceed {DomainConstants.Category.NameMaxLength} characters.");

        Name = name;
    }

    public void SetDescription(string? description)
    {
        if (description is not null && description.Length > DomainConstants.Category.DescriptionMaxLength)
            throw new DomainException($"Category description cannot exceed {DomainConstants.Category.DescriptionMaxLength} characters.");

        Description = description;
    }

    public void SetColor(ColorHex color)
    {
        ArgumentNullException.ThrowIfNull(color);
        Color = color;
    }
}
