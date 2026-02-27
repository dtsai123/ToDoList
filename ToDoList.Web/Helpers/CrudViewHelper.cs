using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;

namespace ToDoList.Web.Helpers;

public static partial class CrudViewHelper
{
    public static string ToDisplayName(string pascalCase)
        => PascalCasePattern().Replace(pascalCase, " $1").Trim();

    public static string GetInputType(Type type)
    {
        var unwrapped = UnwrapType(type);

        if (unwrapped == typeof(bool)) return "checkbox";
        if (unwrapped == typeof(int) || unwrapped == typeof(long) || unwrapped == typeof(decimal)
            || unwrapped == typeof(double) || unwrapped == typeof(float)) return "number";
        if (unwrapped == typeof(DateTime)) return "datetime-local";
        if (unwrapped == typeof(DateOnly)) return "date";
        if (unwrapped == typeof(Guid)) return "text";
        return "text";
    }

    public static Type UnwrapType(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        return underlying ?? type;
    }

    public static bool ShouldHide(PropertyInfo property)
        => string.Equals(property.Name, "Id", StringComparison.OrdinalIgnoreCase);

    public static bool IsCollection(PropertyInfo property)
        => property.PropertyType != typeof(string)
           && typeof(IEnumerable).IsAssignableFrom(property.PropertyType);

    public static PropertyInfo[] GetColumnProperties(Type type)
        => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !IsCollection(p))
            .ToArray();

    public static string FormatValue(object? value)
    {
        return value switch
        {
            null => "—",
            Guid g => g.ToString()[..8] + "…",
            DateTime dt => dt.ToString("yyyy-MM-dd HH:mm"),
            DateOnly d => d.ToString("yyyy-MM-dd"),
            bool b => b ? "Yes" : "No",
            _ => value.ToString() ?? "—"
        };
    }

    [GeneratedRegex(@"(?<=[a-z])([A-Z])")]
    private static partial Regex PascalCasePattern();
}
