namespace ToDoList.Domain;

public static class DomainConstants
{
    public static class TodoList
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
    }

    public static class TodoItem
    {
        public const int TitleMaxLength = 200;
        public const int DescriptionMaxLength = 2000;
    }

    public static class Category
    {
        public const int NameMaxLength = 50;
        public const int DescriptionMaxLength = 200;
    }

    public static class Tag
    {
        public const int NameMaxLength = 30;
    }

    public static class ChecklistEntry
    {
        public const int TitleMaxLength = 200;
    }

    public static class ColorHexConstants
    {
        public const int MaxLength = 7;
    }

    public static class Enum
    {
        public const int MaxLength = 20;
    }
}
