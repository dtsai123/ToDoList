namespace ToDoList.Domain;

public sealed class DomainException(string message) : InvalidOperationException(message);
