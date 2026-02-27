using System.Text.RegularExpressions;

namespace ToDoList.Domain.ValueObjects;

public sealed partial record ColorHex
{
    public string Value { get; }

    public ColorHex(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Color hex value cannot be empty.");

        if (!HexPattern().IsMatch(value))
            throw new DomainException($"'{value}' is not a valid #RRGGBB color hex.");

        Value = value.ToUpperInvariant();
    }

    public static ColorHex Default() => new("#3B82F6");

    public override string ToString() => Value;

    [GeneratedRegex(@"^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexPattern();
}
